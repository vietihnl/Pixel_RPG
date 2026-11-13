using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class EndGameManager : MonoBehaviour
{
    public static EndGameManager Instance { get; private set; }

    
    [SerializeField] private GameObject endGamePanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI subtitleText;
    [SerializeField] private TextMeshProUGUI statsCoinText;
    [SerializeField] private TextMeshProUGUI statsHpText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button nextFloorButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private AudioClip customVictoryClip;

   
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI gameOverTitleText;
    [SerializeField] private TextMeshProUGUI gameOverSubtitleText;
    [SerializeField] private TextMeshProUGUI gameOverCoinText;
    [SerializeField] private Button gameOverRestartButton;
    [SerializeField] private Button gameOverQuitButton;
    [SerializeField] private AudioClip customGameOverClip;

    private bool isGameOver = false;
    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        
        Time.timeScale = 1f;

        if (endGamePanel != null)
        {
            endGamePanel.SetActive(false);
            BindVictoryButtons();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
            BindGameOverButtons();
        }
    }

    private void BindVictoryButtons()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }

        if (nextFloorButton != null)
        {
            nextFloorButton.onClick.RemoveAllListeners();
            nextFloorButton.onClick.AddListener(() => LoadNextFloor());
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    private void BindGameOverButtons()
    {
        if (gameOverRestartButton != null)
        {
            gameOverRestartButton.onClick.RemoveAllListeners();
            gameOverRestartButton.onClick.AddListener(RestartCurrentScene);
        }

        if (gameOverQuitButton != null)
        {
            gameOverQuitButton.onClick.RemoveAllListeners();
            gameOverQuitButton.onClick.AddListener(QuitGame);
        }
    }

    //Victory

    public void TriggerEndGame(string customMessage = "BẠN ĐÃ CHINH PHỤC THÀNH CÔNG HẦM NGỤC!")
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("[EndGameManager]Chiến thắng màn chơi!");

 
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetControlsEnabled(false);
        }

   
        Time.timeScale = 0f;


        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;


        if (AudioManager.Instance != null)
        {
            if (customVictoryClip != null)
            {
                AudioManager.Instance.PlayBGM(customVictoryClip, false);
            }
            else
            {
                AudioManager.Instance.PlayVictorySound();
            }
        }

        ShowVictoryUI(customMessage);
    }

    private void ShowVictoryUI(string customMessage)
    {
        if (endGamePanel == null)
        {
            BuildRuntimeVictoryUI();
        }

        if (endGamePanel != null)
        {
            endGamePanel.SetActive(true);
        }

        int coins = PlayerController.Instance != null ? PlayerController.Instance.TotalMoney : 0;
        float currentHp = PlayerController.Instance != null ? PlayerController.Instance.CurrentHp : 0;
        float maxHp = PlayerController.Instance != null ? PlayerController.Instance.MaxHp : 20;

        if (titleText != null) titleText.text = "CHIẾN THẮNG!";
        if (subtitleText != null) subtitleText.text = customMessage;
        if (statsCoinText != null) statsCoinText.text = $"Tiền vàng thu thập:  <color=#FFD700>{coins} Xu</color>";
        if (statsHpText != null) statsHpText.text = $"Máu còn lại:  <color=#00FF66>{Mathf.CeilToInt(currentHp)} / {Mathf.CeilToInt(maxHp)} HP</color>";

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        bool hasNextFloor = (currentSceneIndex + 1) < SceneManager.sceneCountInBuildSettings;

        if (nextFloorButton != null)
        {
            nextFloorButton.gameObject.SetActive(hasNextFloor);
        }
    }



    public void TriggerGameOver(string message = "BẠN ĐÃ TỬ TRẬN!")
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("[EndGameManager] Kích hoạt Game Over! ");

        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetControlsEnabled(false);
        }

       
        Time.timeScale = 0f;

   
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

  
        if (AudioManager.Instance != null)
        {
            if (customGameOverClip != null)
            {
                AudioManager.Instance.PlayEffect(customGameOverClip);
                AudioManager.Instance.StopAudioGame();
            }
            else
            {
                AudioManager.Instance.PlayGameOverSound();
            }
        }

 
        ShowGameOverUI(message);
    }

    private void ShowGameOverUI(string message)
    {
        if (gameOverPanel == null)
        {
            BuildRuntimeGameOverUI();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        int coins = PlayerController.Instance != null ? PlayerController.Instance.TotalMoney : 0;

        if (gameOverTitleText != null) gameOverTitleText.text = "GAME OVER";
        if (gameOverSubtitleText != null) gameOverSubtitleText.text = message;
        if (gameOverCoinText != null) gameOverCoinText.text = $"Tiền vàng kiếm được:  <color=#FFD700>{coins} Xu</color>";
    }



 
    public void RestartGame()
    {
        Time.timeScale = 1f;
        isGameOver = false;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDefaultAudio();
        }

        if (Application.CanStreamedLevelBeLoaded("Floor1"))
        {
            SceneManager.LoadScene("Floor1");
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }


    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        isGameOver = false;

        if (Application.CanStreamedLevelBeLoaded("MainScene"))
        {
            SceneManager.LoadScene("MainScene");
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    public void RestartCurrentScene()
    {
        Time.timeScale = 1f;
        isGameOver = false;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDefaultAudio();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

  
    public void LoadNextFloor(string specificSceneName = "")
    {
        Time.timeScale = 1f;
        isGameOver = false;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDefaultAudio();
        }

        if (!string.IsNullOrEmpty(specificSceneName))
        {
            SceneManager.LoadScene(specificSceneName);
            return;
        }

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

  
    public void QuitGame()
    {
        Debug.Log("[EndGameManager] Đã thoát game!");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

 

    private void EnsureEventSystemExists()
    {
        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }

    private Canvas GetOrCreateCanvas()
    {
        EnsureEventSystemExists();

        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            return canvas;
        }

        GameObject canvasObj = new GameObject("EndGameCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private void BuildRuntimeVictoryUI()
    {
        Canvas canvas = GetOrCreateCanvas();

        endGamePanel = new GameObject("VictoryPanel");
        endGamePanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = endGamePanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;

        Image panelImg = endGamePanel.AddComponent<Image>();
        panelImg.color = new Color(0.05f, 0.05f, 0.08f, 0.90f);

        GameObject card = new GameObject("VictoryCard");
        card.transform.SetParent(endGamePanel.transform, false);
        RectTransform cardRect = card.AddComponent<RectTransform>();
        cardRect.sizeDelta = new Vector2(650, 480);
        Image cardImg = card.AddComponent<Image>();
        cardImg.color = new Color(0.12f, 0.13f, 0.18f, 0.95f);

        Outline cardOutline = card.AddComponent<Outline>();
        cardOutline.effectColor = new Color(1f, 0.85f, 0.2f, 0.8f);
        cardOutline.effectDistance = new Vector2(3, 3);

        GameObject titleObj = new GameObject("TitleText");
        titleObj.transform.SetParent(card.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 170);
        titleRect.sizeDelta = new Vector2(600, 70);
        titleText = titleObj.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) titleText.font = TMP_Settings.defaultFontAsset;
        titleText.text = "VICTORY!";
        titleText.fontSize = 52;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = new Color(1f, 0.85f, 0.2f, 1f);

        GameObject subObj = new GameObject("SubtitleText");
        subObj.transform.SetParent(card.transform, false);
        RectTransform subRect = subObj.AddComponent<RectTransform>();
        subRect.anchoredPosition = new Vector2(0, 115);
        subRect.sizeDelta = new Vector2(580, 40);
        subtitleText = subObj.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) subtitleText.font = TMP_Settings.defaultFontAsset;
        subtitleText.text = "Chúc mừng bạn đã vượt qua hầm ngục!";
        subtitleText.fontSize = 20;
        subtitleText.alignment = TextAlignmentOptions.Center;
        subtitleText.color = new Color(0.85f, 0.85f, 0.9f, 1f);

        GameObject coinObj = new GameObject("CoinStatsText");
        coinObj.transform.SetParent(card.transform, false);
        RectTransform coinRect = coinObj.AddComponent<RectTransform>();
        coinRect.anchoredPosition = new Vector2(0, 45);
        coinRect.sizeDelta = new Vector2(500, 40);
        statsCoinText = coinObj.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) statsCoinText.font = TMP_Settings.defaultFontAsset;
        statsCoinText.fontSize = 26;
        statsCoinText.alignment = TextAlignmentOptions.Center;

        GameObject hpObj = new GameObject("HpStatsText");
        hpObj.transform.SetParent(card.transform, false);
        RectTransform hpRect = hpObj.AddComponent<RectTransform>();
        hpRect.anchoredPosition = new Vector2(0, 5);
        hpRect.sizeDelta = new Vector2(500, 40);
        statsHpText = hpObj.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) statsHpText.font = TMP_Settings.defaultFontAsset;
        statsHpText.fontSize = 26;
        statsHpText.alignment = TextAlignmentOptions.Center;

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        bool hasNextFloor = (currentSceneIndex + 1) < SceneManager.sceneCountInBuildSettings;

        restartButton = CreateButton(card.transform, "RestartButton", "Chơi Lại", new Vector2(hasNextFloor ? -190 : -130, -110), new Color(0.2f, 0.65f, 0.3f, 1f));
        restartButton.onClick.AddListener(RestartGame);

        if (hasNextFloor)
        {
            nextFloorButton = CreateButton(card.transform, "NextFloorButton", "Tầng Kế Tiếp", new Vector2(0, -110), new Color(0.18f, 0.52f, 0.88f, 1f));
            nextFloorButton.onClick.AddListener(() => LoadNextFloor());
        }

        quitButton = CreateButton(card.transform, "QuitButton", "Thoát", new Vector2(hasNextFloor ? 190 : 130, -110), new Color(0.85f, 0.25f, 0.25f, 1f));
        quitButton.onClick.AddListener(QuitGame);
    }

    private void BuildRuntimeGameOverUI()
    {
        Canvas canvas = GetOrCreateCanvas();

        gameOverPanel = new GameObject("GameOverPanel");
        gameOverPanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = gameOverPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;

        Image panelImg = gameOverPanel.AddComponent<Image>();
        panelImg.color = new Color(0.12f, 0.02f, 0.02f, 0.92f); // Nền tối pha đỏ thẫm

        GameObject card = new GameObject("GameOverCard");
        card.transform.SetParent(gameOverPanel.transform, false);
        RectTransform cardRect = card.AddComponent<RectTransform>();
        cardRect.sizeDelta = new Vector2(650, 440);
        Image cardImg = card.AddComponent<Image>();
        cardImg.color = new Color(0.18f, 0.08f, 0.08f, 0.96f);

        Outline cardOutline = card.AddComponent<Outline>();
        cardOutline.effectColor = new Color(0.95f, 0.2f, 0.2f, 0.85f);
        cardOutline.effectDistance = new Vector2(3, 3);

        // Tiêu đề GAME OVER
        GameObject titleObj = new GameObject("GameOverTitle");
        titleObj.transform.SetParent(card.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 140);
        titleRect.sizeDelta = new Vector2(600, 70);
        gameOverTitleText = titleObj.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) gameOverTitleText.font = TMP_Settings.defaultFontAsset;
        gameOverTitleText.text = "GAME OVER";
        gameOverTitleText.fontSize = 54;
        gameOverTitleText.fontStyle = FontStyles.Bold;
        gameOverTitleText.alignment = TextAlignmentOptions.Center;
        gameOverTitleText.color = new Color(1f, 0.25f, 0.25f, 1f);

        // Phụ đề
        GameObject subObj = new GameObject("GameOverSubtitle");
        subObj.transform.SetParent(card.transform, false);
        RectTransform subRect = subObj.AddComponent<RectTransform>();
        subRect.anchoredPosition = new Vector2(0, 85);
        subRect.sizeDelta = new Vector2(580, 40);
        gameOverSubtitleText = subObj.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) gameOverSubtitleText.font = TMP_Settings.defaultFontAsset;
        gameOverSubtitleText.text = "Bạn đã bị quái vật hạ gục trong hầm ngục...";
        gameOverSubtitleText.fontSize = 20;
        gameOverSubtitleText.alignment = TextAlignmentOptions.Center;
        gameOverSubtitleText.color = new Color(0.9f, 0.75f, 0.75f, 1f);

        // Thống kê Vàng
        GameObject coinObj = new GameObject("GameOverCoinText");
        coinObj.transform.SetParent(card.transform, false);
        RectTransform coinRect = coinObj.AddComponent<RectTransform>();
        coinRect.anchoredPosition = new Vector2(0, 15);
        coinRect.sizeDelta = new Vector2(500, 40);
        gameOverCoinText = coinObj.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) gameOverCoinText.font = TMP_Settings.defaultFontAsset;
        gameOverCoinText.fontSize = 26;
        gameOverCoinText.alignment = TextAlignmentOptions.Center;

        // Nút Chơi Lại
        gameOverRestartButton = CreateButton(card.transform, "GameOverRestartBtn", "Thử Lại", new Vector2(-130, -90), new Color(0.85f, 0.3f, 0.25f, 1f));
        gameOverRestartButton.onClick.AddListener(RestartCurrentScene);

        // Nút Thoát
        gameOverQuitButton = CreateButton(card.transform, "GameOverQuitBtn", "Thoát", new Vector2(130, -90), new Color(0.35f, 0.35f, 0.4f, 1f));
        gameOverQuitButton.onClick.AddListener(QuitGame);
    }

    private Button CreateButton(Transform parent, string name, string label, Vector2 pos, Color normalColor)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(180, 52);

        Image img = btnObj.AddComponent<Image>();
        img.color = normalColor;

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = normalColor;
        cb.highlightedColor = normalColor * 1.25f;
        cb.pressedColor = normalColor * 0.8f;
        btn.colors = cb;

        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) tmp.font = TMP_Settings.defaultFontAsset;
        tmp.text = label;
        tmp.fontSize = 22;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return btn;
    }
}
