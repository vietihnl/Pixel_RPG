using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

/// <summary>
/// PlayerHUD — 2 lớp image:
///   Lớp dưới: Image nền đen (full width)
///   Lớp trên: Image màu, co chiều rộng theo tỷ lệ HP/MaxHP (hoặc Ammo/MaxAmmo)
///             bằng cách thay anchorMax.x = ratio  →  thu nhỏ từ phải sang trái
/// </summary>
public class PlayerHUD : MonoBehaviour
{
    public static PlayerHUD Instance { get; private set; }

    // ── Tham chiếu RectTransform của lớp MÀU (lớp trên) ───────
    private RectTransform hpFillRT;
    private RectTransform ammoFillRT;

    // ── Tham chiếu Image để đổi màu ────────────────────────────
    private Image           hpFillImg;
    private Image           ammoFillImg;
    private TextMeshProUGUI hpText;
    private TextMeshProUGUI ammoText;

    // ── Lerp mượt ───────────────────────────────────────────────
    private float displayedHpRatio   = 1f;
    private float displayedAmmoRatio = 1f;
    private const float LERP_SPEED   = 5f;

    // ── Màu sắc ─────────────────────────────────────────────────
    private static readonly Color COLOR_BG         = Color.black;
    private static readonly Color COLOR_HP_HIGH    = new Color(0.10f, 0.88f, 0.22f, 1f); // xanh lá
    private static readonly Color COLOR_HP_MED     = new Color(0.98f, 0.78f, 0.08f, 1f); // vàng
    private static readonly Color COLOR_HP_LOW     = new Color(0.95f, 0.14f, 0.14f, 1f); // đỏ
    private static readonly Color COLOR_AMMO       = new Color(0.18f, 0.68f, 1.00f, 1f); // xanh dương
    private static readonly Color COLOR_RELOAD     = new Color(1.00f, 0.45f, 0.00f, 1f); // cam

    // ============================================================
    // Auto-spawn
    // ============================================================
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoSpawn() => SceneManager.sceneLoaded += OnSceneLoaded;

    static void OnSceneLoaded(Scene scene, LoadSceneMode _)
    {
        bool gameplay = scene.name != "MainScene" && scene.name != "MainMenu";
        if (!gameplay || Instance != null) return;
        new GameObject("PlayerHUD").AddComponent<PlayerHUD>();
    }

    // ============================================================
    // Lifecycle
    // ============================================================
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildCanvas();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        UpdateHP();
        UpdateAmmo();
    }

    // ============================================================
    // Xây Canvas
    // ============================================================
    void BuildCanvas()
    {
        var canvasGO = new GameObject("HUD_Canvas");
        canvasGO.transform.SetParent(transform);

        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight  = 0.5f;

        canvasGO.AddComponent<GraphicRaycaster>();

        // ── Kích thước & vị trí ─────────────────────────────────
        // Thanh HP: rộng 360, cao 46, cách mép 20px
        // Thanh Ammo: ngay dưới, cách 12px
        float barW = 360f, barH = 46f, margin = 20f, gap = 12f;

        // Tạo 2 thanh
        BuildBar(canvasGO.transform,
            pos:       new Vector2(margin, -margin),
            barW:      barW, barH: barH,
            icon:      "❤",
            iconColor: new Color(1f, 0.3f, 0.3f),
            fillColor: COLOR_HP_HIGH,
            out hpFillRT, out hpFillImg, out hpText);

        BuildBar(canvasGO.transform,
            pos:       new Vector2(margin, -margin - barH - gap),
            barW:      barW, barH: barH,
            icon:      "🔫",
            iconColor: Color.white,
            fillColor: COLOR_AMMO,
            out ammoFillRT, out ammoFillImg, out ammoText);
    }

    // ============================================================
    // Tạo 1 thanh bar
    // Cấu trúc:
    //   Root (RectTransform, AnchorTopLeft)
    //   ├─ Icon_Label  (TextMeshPro, bên trái)
    //   └─ Bar_Container (chiếm phần còn lại)
    //      ├─ BG_Image    (Image đen, stretch 100%)  ← lớp dưới
    //      ├─ Fill_Image  (Image màu, anchorMax.x = ratio)  ← lớp trên
    //      └─ Label_Text  (TextMeshPro, đè lên giữa)
    // ============================================================
    void BuildBar(Transform canvasParent,
                  Vector2 pos, float barW, float barH,
                  string icon, Color iconColor, Color fillColor,
                  out RectTransform fillRT, out Image fillImg, out TextMeshProUGUI labelTmp)
    {
        float iconW   = 44f;
        float innerPad = 4f;

        // ── Root ────────────────────────────────────────────────
        var rootGO = new GameObject("Bar_Root");
        rootGO.transform.SetParent(canvasParent, false);
        var rootRT = rootGO.AddComponent<RectTransform>();
        rootRT.anchorMin        = new Vector2(0, 1);
        rootRT.anchorMax        = new Vector2(0, 1);
        rootRT.pivot            = new Vector2(0, 1);
        rootRT.anchoredPosition = pos;
        rootRT.sizeDelta        = new Vector2(barW, barH);

        // Nền toàn thanh (cả icon lẫn bar)
        var rootBg = rootGO.AddComponent<Image>();
        rootBg.color = new Color(0.08f, 0.08f, 0.08f, 0.9f);

        // ── Icon ────────────────────────────────────────────────
        var iconGO = new GameObject("Icon");
        iconGO.transform.SetParent(rootGO.transform, false);
        var iconRT = iconGO.AddComponent<RectTransform>();
        iconRT.anchorMin = new Vector2(0, 0);
        iconRT.anchorMax = new Vector2(0, 1);
        iconRT.pivot     = new Vector2(0, 0.5f);
        iconRT.offsetMin = new Vector2(innerPad, innerPad);
        iconRT.offsetMax = new Vector2(iconW,   -innerPad);
        var iconTxt = iconGO.AddComponent<TextMeshProUGUI>();
        iconTxt.text              = icon;
        iconTxt.fontSize          = 24;
        iconTxt.color             = iconColor;
        iconTxt.alignment         = TextAlignmentOptions.Center;
        iconTxt.enableWordWrapping = false;

        // ── Container phần bar ──────────────────────────────────
        var containerGO = new GameObject("Bar_Container");
        containerGO.transform.SetParent(rootGO.transform, false);
        var containerRT = containerGO.AddComponent<RectTransform>();
        containerRT.anchorMin = new Vector2(0, 0);
        containerRT.anchorMax = new Vector2(1, 1);
        containerRT.offsetMin = new Vector2(iconW + 4f, innerPad);
        containerRT.offsetMax = new Vector2(-innerPad, -innerPad);

        // ── Lớp dưới: nền ĐEN ───────────────────────────────────
        var bgGO = new GameObject("BG_Image");
        bgGO.transform.SetParent(containerGO.transform, false);
        var bgRT = bgGO.AddComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero;
        bgRT.anchorMax = Vector2.one;
        bgRT.offsetMin = Vector2.zero;
        bgRT.offsetMax = Vector2.zero;
        var bgImg = bgGO.AddComponent<Image>();
        bgImg.color = COLOR_BG;   // ← đen 100%

        // ── Lớp trên: MÀU (sẽ thay anchorMax.x theo ratio) ─────
        var fillGO = new GameObject("Fill_Image");
        fillGO.transform.SetParent(containerGO.transform, false);
        fillRT = fillGO.AddComponent<RectTransform>();
        // Anchor: trái cố định (0), phải = ratio (ban đầu 1 = full)
        fillRT.anchorMin = new Vector2(0, 0);
        fillRT.anchorMax = new Vector2(1, 1);   // ← sẽ update mỗi frame
        fillRT.offsetMin = new Vector2(1, 1);
        fillRT.offsetMax = new Vector2(-1, -1);
        // Pivot về trái để co từ phải sang trái
        fillRT.pivot = new Vector2(0, 0.5f);

        fillImg = fillGO.AddComponent<Image>();
        fillImg.color = fillColor;

        // ── Text label đè lên ────────────────────────────────────
        var textGO = new GameObject("Label");
        textGO.transform.SetParent(containerGO.transform, false);
        var textRT = textGO.AddComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;
        labelTmp = textGO.AddComponent<TextMeshProUGUI>();
        labelTmp.fontSize           = 15;
        labelTmp.fontStyle          = FontStyles.Bold;
        labelTmp.color              = Color.white;
        labelTmp.alignment          = TextAlignmentOptions.Center;
        labelTmp.enableWordWrapping = false;
        labelTmp.outlineWidth       = 0.2f;
        labelTmp.outlineColor       = Color.black;
    }

    // ============================================================
    // Update HP
    // ============================================================
    void UpdateHP()
    {
        if (PlayerController.Instance == null) return;

        float cur   = PlayerController.Instance.CurrentHp;
        float max   = PlayerController.Instance.MaxHp;
        float ratio = (max > 0) ? Mathf.Clamp01(cur / max) : 0f;

        // Lerp displayedRatio tiến về ratio thực
        displayedHpRatio = Mathf.Lerp(displayedHpRatio, ratio, Time.deltaTime * LERP_SPEED);

        // Co chiều rộng lớp màu: anchorMax.x = tỷ lệ
        var anchor = hpFillRT.anchorMax;
        anchor.x = displayedHpRatio;
        hpFillRT.anchorMax = anchor;

        // Màu theo mức máu (dựa vào ratio THỰC, không phải displayed)
        if      (ratio > 0.6f) hpFillImg.color = COLOR_HP_HIGH;
        else if (ratio > 0.3f) hpFillImg.color = COLOR_HP_MED;
        else                   hpFillImg.color = COLOR_HP_LOW;

        hpText.text = $"HP  {Mathf.CeilToInt(cur)} / {Mathf.CeilToInt(max)}";
    }

    // ============================================================
    // Update Ammo
    // ============================================================
    void UpdateAmmo()
    {
        if (PlayerController.Instance == null) return;

        GunRotation gun0 = FindActiveGun<GunRotation>();
        Gun1        gun1 = FindActiveGun<Gun1>();
        Gun2        gun2 = FindActiveGun<Gun2>();

        int cur = 0, max = 1;
        bool reloading = false;

        if      (gun0 != null) { cur = gun0.CurrentAmmo; max = gun0.MaxAmmo; reloading = gun0.IsReloading; }
        else if (gun1 != null) { cur = gun1.CurrentAmmo; max = gun1.MaxAmmo; reloading = gun1.IsReloading; }
        else if (gun2 != null) { cur = gun2.CurrentAmmo; max = gun2.MaxAmmo; reloading = gun2.IsReloading; }
        else return;

        float ratio = (max > 0) ? Mathf.Clamp01((float)cur / max) : 0f;

        // Lerp displayedRatio về ratio thực
        displayedAmmoRatio = Mathf.Lerp(displayedAmmoRatio, ratio, Time.deltaTime * LERP_SPEED);

        // Co chiều rộng lớp màu
        var anchor = ammoFillRT.anchorMax;
        anchor.x = displayedAmmoRatio;
        ammoFillRT.anchorMax = anchor;

        if (reloading)
        {
            // Nhấp nháy fill màu cam trong khi reloading
            float t = (Mathf.Sin(Time.time * 7f) + 1f) * 0.5f;
            ammoFillImg.color = Color.Lerp(COLOR_AMMO, COLOR_RELOAD, t);

            float blink = Mathf.Sin(Time.time * 6f) > 0 ? 1f : 0.4f;
            ammoText.color = new Color(1f, 0.65f, 0f, blink);
            ammoText.text  = "RELOADING...";
        }
        else
        {
            ammoFillImg.color = COLOR_AMMO;
            ammoText.color    = Color.white;
            ammoText.text     = $"AMMO  {cur} / {max}";
        }
    }

    // ============================================================
    // Helper: tìm gun đang active
    // ============================================================
    T FindActiveGun<T>() where T : MonoBehaviour
    {
        var all = PlayerController.Instance.GetComponentsInChildren<T>(true);
        foreach (var g in all)
            if (g.gameObject.activeInHierarchy) return g;
        return null;
    }
}
