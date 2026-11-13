using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("=== CẤU HÌNH TÊN SCENE ===")]
    [Tooltip("Tên của scene game muốn chuyển đến khi ấn Play")]
    [SerializeField] private string gameSceneName = "Floor1";

    [Header("=== GÁN NÚT BẤM (TÙY CHỌN) ===")]
    [Tooltip("Kéo nút Play vào đây (hoặc dùng sự kiện OnClick trên Button trong Inspector)")]
    [SerializeField] private Button playButton;

    [Tooltip("Kéo nút Thoát vào đây (nếu có)")]
    [SerializeField] private Button quitButton;

    private void Start()
    {
        // Đảm bảo thời gian game luôn chạy bình thường và hiện chuột khi ở Main Scene
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // Tự động lắng nghe sự kiện nếu đã kéo thả Button vào Inspector
        if (playButton != null)
        {
            playButton.onClick.AddListener(PlayGame);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }
    }


    public void PlayGame()
    {
        Time.timeScale = 1f;
        Debug.Log($"[SceneLoader] Đang chuyển sang scene: {gameSceneName}");
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>
    /// Chuyển sang bất kỳ scene nào theo tên truyền vào
    /// </summary>
    public void LoadSceneByName(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// Chuyển sang scene theo số thứ tự (Build Index) trong Build Settings
    /// </summary>
    public void LoadSceneByIndex(int sceneIndex)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneIndex);
    }

    /// <summary>
    /// Thoát khỏi trò chơi
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("[SceneLoader] Đã bấm thoát game!");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

