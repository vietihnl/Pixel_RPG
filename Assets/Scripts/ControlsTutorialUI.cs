using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ControlsTutorialUI : MonoBehaviour
{
    [Header("=== CẤU HÌNH HIỂN THỊ ===")]
    [Tooltip("Tên scene sẽ hiển thị bảng hướng dẫn (chỉ hiện khi đúng tên scene này)")]
    [SerializeField] private string targetSceneName = "Floor1";

    [Tooltip("Thời gian hiển thị bảng hướng dẫn trước khi bắt đầu mờ dần (giây)")]
    [SerializeField] private float displayDuration = 15f;

    [Tooltip("Thời gian mờ dần khi kết thúc (giây)")]
    [SerializeField] private float fadeDuration = 1.2f;

    [Tooltip("Cho phép hiển thị ở mọi scene thay vì chỉ Floor1")]
    [SerializeField] private bool showOnAllScenes = false;

    private CanvasGroup canvasGroup;
    private TextMeshProUGUI timerFooterText;
    private float remainingTime;

    private void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        // Chỉ hiển thị ở scene mục tiêu (Floor1) hoặc khi được bật showOnAllScenes
        if (!showOnAllScenes && !string.IsNullOrEmpty(targetSceneName) && currentScene != targetSceneName)
        {
            Destroy(gameObject);
            return;
        }

        // Tạo UI runtime nếu chưa có sẵn trong Inspector
        if (canvasGroup == null)
        {
            BuildTutorialUI();
        }

        remainingTime = displayDuration;
        StartCoroutine(DisplayAndFadeRoutine());
    }

    private void Update()
    {
        if (remainingTime > 0 && timerFooterText != null)
        {
            remainingTime -= Time.deltaTime;
            int secondsLeft = Mathf.Max(0, Mathf.CeilToInt(remainingTime));
            timerFooterText.text = $"<color=#888899>Tự đóng sau: {secondsLeft}s</color>";
        }
    }

    private IEnumerator DisplayAndFadeRoutine()
    {
        // 1. Giữ nguyên hiển thị trong displayDuration (15 giây)
        yield return new WaitForSeconds(displayDuration);

        // 2. Mờ dần (Fade out)
        if (canvasGroup != null)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
                yield return null;
            }
        }

        // 3. Tự hủy Object để giải phóng bộ nhớ
        Destroy(gameObject);
    }

    /// <summary>
    /// Tự động dựng giao diện UI Hướng dẫn sắc nét ở góc trên bên phải màn hình
    /// </summary>
    private void BuildTutorialUI()
    {
        // 1. Tạo Canvas
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500; // Nổi trên game, dưới các bảng Pause/Victory

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();
        }

        canvasGroup = gameObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // 2. Panel Hướng Dẫn đặt ở góc trên bên phải (Top-Right)
        GameObject panelObj = new GameObject("TutorialCard");
        panelObj.transform.SetParent(transform, false);

        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 1f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.pivot = new Vector2(1f, 1f);
        panelRect.anchoredPosition = new Vector2(-25f, -25f);
        panelRect.sizeDelta = new Vector2(360f, 240f);

        // Nền tối bán trong suốt
        Image panelImg = panelObj.AddComponent<Image>();
        panelImg.color = new Color(0.08f, 0.09f, 0.14f, 0.88f);

        // Viền trang trí
        Outline outline = panelObj.AddComponent<Outline>();
        outline.effectColor = new Color(0.25f, 0.75f, 1f, 0.65f);
        outline.effectDistance = new Vector2(2f, 2f);

        // 3. Tiêu đề
        GameObject titleObj = new GameObject("TitleText");
        titleObj.transform.SetParent(panelObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -12f);
        titleRect.sizeDelta = new Vector2(330f, 32f);

        TextMeshProUGUI titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
        titleTmp.text = "🎮 HƯỚNG DẪN ĐIỀU KHIỂN";
        titleTmp.fontSize = 20;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.alignment = TextAlignmentOptions.Center;
        titleTmp.color = new Color(1f, 0.85f, 0.2f, 1f); // Vàng kim

        // Đường kẻ phân cách
        GameObject lineObj = new GameObject("SeparatorLine");
        lineObj.transform.SetParent(panelObj.transform, false);
        RectTransform lineRect = lineObj.AddComponent<RectTransform>();
        lineRect.anchorMin = new Vector2(0.05f, 1f);
        lineRect.anchorMax = new Vector2(0.95f, 1f);
        lineRect.pivot = new Vector2(0.5f, 1f);
        lineRect.anchoredPosition = new Vector2(0f, -44f);
        lineRect.sizeDelta = new Vector2(0f, 2f);
        Image lineImg = lineObj.AddComponent<Image>();
        lineImg.color = new Color(0.3f, 0.4f, 0.5f, 0.6f);

        // 4. Nội dung các phím bấm
        GameObject contentObj = new GameObject("ContentText");
        contentObj.transform.SetParent(panelObj.transform, false);
        RectTransform contentRect = contentObj.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 0f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.offsetMin = new Vector2(20f, 30f);
        contentRect.offsetMax = new Vector2(-20f, -50f);

        TextMeshProUGUI contentTmp = contentObj.AddComponent<TextMeshProUGUI>();
        contentTmp.fontSize = 17;
        contentTmp.lineSpacing = 16f;
        contentTmp.alignment = TextAlignmentOptions.Left;
        contentTmp.color = Color.white;
        contentTmp.text =
            "• <color=#00E5FF><b>W, A, S, D</b></color> : Di chuyển\n" +
            "• <color=#FF5252><b>Chuột Trái</b></color> : Bắn súng\n" +
            "• <color=#FFD600><b>Chuột Phải</b></color> : Nạp đạn\n" +
            "• <color=#69F0AE><b>Space / Shift</b></color> : Lướt né đòn (Dash)";

        // 5. Chân trang hiển thị đếm ngược 15s
        GameObject footerObj = new GameObject("FooterText");
        footerObj.transform.SetParent(panelObj.transform, false);
        RectTransform footerRect = footerObj.AddComponent<RectTransform>();
        footerRect.anchorMin = new Vector2(0f, 0f);
        footerRect.anchorMax = new Vector2(1f, 0f);
        footerRect.pivot = new Vector2(0.5f, 0f);
        footerRect.anchoredPosition = new Vector2(0f, 8f);
        footerRect.sizeDelta = new Vector2(330f, 20f);

        timerFooterText = footerObj.AddComponent<TextMeshProUGUI>();
        timerFooterText.fontSize = 13;
        timerFooterText.fontStyle = FontStyles.Italic;
        timerFooterText.alignment = TextAlignmentOptions.Center;
        timerFooterText.color = new Color(0.7f, 0.7f, 0.8f, 0.8f);
        timerFooterText.text = "Tự đóng sau: 15s";
    }

    // Tự động lắng nghe và hiển thị mỗi khi scene Floor1 được tải (kể cả chuyển từ MainScene sang)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitTutorialBootstrap()
    {
        SceneManager.sceneLoaded += (scene, mode) =>
        {
            if (scene.name == "Floor1")
            {
                ControlsTutorialUI existing = Object.FindFirstObjectByType<ControlsTutorialUI>();
                if (existing == null)
                {
                    GameObject tutorialObj = new GameObject("ControlsTutorialUI");
                    tutorialObj.AddComponent<ControlsTutorialUI>();
                    Debug.Log("[ControlsTutorialUI] Đã tự động kích hoạt bảng hướng dẫn 15s cho Floor 1!");
                }
            }
        };
    }
}
