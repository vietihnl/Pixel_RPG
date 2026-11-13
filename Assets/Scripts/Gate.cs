using UnityEngine;
using UnityEngine.SceneManagement;

public class Gate : MonoBehaviour
{
    public enum GateAction
    {
    
        EndGameVictory,

        
        NextFloorOrEnd,

       
        LoadSpecificScene
    }

    [Header("=== CẤU HÌNH CỔNG (GATE) ===")]
    
    [SerializeField] private GateAction actionOnEnter = GateAction.EndGameVictory;

    
    [SerializeField] private string targetSceneName = "";

    
    [SerializeField] private AudioClip gateSound;

   
    [SerializeField] private string victoryMessage = "Chúc mừng bạn đã hoàn thành hầm ngục và chạm vào Cổng!";

    private Collider2D gateCollider;
    private bool hasTriggered = false;

    private void Awake()
    {
        SetupCollider();
    }

    private void Start()
    {
        SetupCollider();
    }

    private void SetupCollider()
    {
        gateCollider = GetComponent<Collider2D>();
        if (gateCollider == null)
        {
            BoxCollider2D boxCol = gameObject.AddComponent<BoxCollider2D>();
            boxCol.isTrigger = true;
            boxCol.size = new Vector2(2.5f, 3.0f);
            gateCollider = boxCol;
        }
        else
        {
            gateCollider.isTrigger = true;
            if (gateCollider is BoxCollider2D box && box.size.magnitude < 1.0f)
            {
                box.size = new Vector2(2.5f, 3.0f);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;

        if (IsPlayer(collision.gameObject))
        {
            hasTriggered = true;
            OnPlayerEnterGate();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasTriggered) return;

        if (IsPlayer(collision.gameObject))
        {
            hasTriggered = true;
            OnPlayerEnterGate();
        }
    }

    private bool IsPlayer(GameObject obj)
    {
        if (obj == null) return false;
        if (obj.CompareTag("Player")) return true;
        if (obj.GetComponent<PlayerController>() != null) return true;
        if (obj.GetComponentInParent<PlayerController>() != null) return true;
        return false;
    }

    private void OnPlayerEnterGate()
    {
        Debug.Log($"[Gate] Player đã chạm vào cổng {gameObject.name}!");

       
        if (AudioManager.Instance != null)
        {
            if (gateSound != null)
            {
                AudioManager.Instance.PlayEffect(gateSound);
            }
            else
            {
                AudioManager.Instance.PlayGateSound();
            }
        }

       
        string[] victorySceneNames = new string[] { "Victory", "VictoryScene", "Win", "WinScene", "Victory_Scene" };
        foreach (string vScene in victorySceneNames)
        {
            if (Application.CanStreamedLevelBeLoaded(vScene))
            {
                Debug.Log($"[Gate] Tìm thấy Scene chiến thắng '{vScene}'! Đang chuyển Scene...");
                Time.timeScale = 1f;
                SceneManager.LoadScene(vScene);
                return;
            }
        }

        
        if (actionOnEnter == GateAction.LoadSpecificScene && !string.IsNullOrEmpty(targetSceneName))
        {
            if (Application.CanStreamedLevelBeLoaded(targetSceneName))
            {
                Debug.Log($"[Gate] Chuyển đến Scene cụ thể: {targetSceneName}");
                Time.timeScale = 1f;
                SceneManager.LoadScene(targetSceneName);
                return;
            }
        }

        
        EnsureEndGameManagerExists();

        // Xử lý theo chế độ hành động đã cấu hình
        switch (actionOnEnter)
        {
            case GateAction.EndGameVictory:
                EndGameManager.Instance.TriggerEndGame(victoryMessage);
                break;

            case GateAction.NextFloorOrEnd:
                int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
                bool hasNextFloor = (currentSceneIndex + 1) < SceneManager.sceneCountInBuildSettings;

                if (hasNextFloor)
                {
                    Debug.Log("[Gate] Đang chuyển sang tầng tiếp theo...");
                    EndGameManager.Instance.LoadNextFloor();
                }
                else
                {
                    Debug.Log("[Gate] Đây là tầng cuối cùng! Kích hoạt Victory.");
                    EndGameManager.Instance.TriggerEndGame(victoryMessage);
                }
                break;

            default:
                EndGameManager.Instance.TriggerEndGame(victoryMessage);
                break;
        }
    }

    private void EnsureEndGameManagerExists()
    {
        if (EndGameManager.Instance == null)
        {
            EndGameManager existing = Object.FindFirstObjectByType<EndGameManager>();
            if (existing == null)
            {
                GameObject managerObj = new GameObject("EndGameManager");
                managerObj.AddComponent<EndGameManager>();
            }
        }
    }

    
    // TỰ ĐỘNG GẮN GATE VÀO MỌI CỔNG TRONG TẤT CẢ CÁC MÀN CHƠI (FLOOR 1, FLOOR 2...)
   
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InitRuntimeListener()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        AutoSetupGateInScene();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AutoSetupGateInScene();
    }

    public static void AutoSetupGateInScene()
    {
        // Quét toàn bộ GameObjects trong Scene đang mở (kể cả inactive)
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        int countAttached = 0;

        foreach (GameObject obj in allObjects)
        {
            if (obj == null) continue;
            // Bỏ qua asset nằm trong file prefab của Project (chỉ quét đối tượng trong Scene đã load)
            if (!obj.scene.isLoaded) continue;

            string lowerName = obj.name.ToLower();
            if (lowerName.Contains("transfer_gate") || lowerName.Contains("portal") || lowerName == "gate" || lowerName == "endgate")
            {
                Gate gateComp = obj.GetComponent<Gate>();
                if (gateComp == null)
                {
                    gateComp = obj.AddComponent<Gate>();
                    countAttached++;
                    Debug.Log($"[Gate] Đã tự động gắn Gate vào: {obj.name} tại vị trí {obj.transform.position}");
                }

                Collider2D col = obj.GetComponent<Collider2D>();
                if (col == null)
                {
                    BoxCollider2D boxCol = obj.AddComponent<BoxCollider2D>();
                    boxCol.isTrigger = true;
                    boxCol.size = new Vector2(2.5f, 3.0f);
                }
                else
                {
                    col.isTrigger = true;
                }
            }
        }

        if (countAttached > 0)
        {
            Debug.Log($"[Gate] Đã hoàn tất cài đặt cổng tự động cho {countAttached} đối tượng!");
        }
    }
}
