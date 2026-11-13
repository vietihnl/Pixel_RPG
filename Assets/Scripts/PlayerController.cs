using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    // Singleton pattern giúp các script khác (như Coin, Quái) dễ dàng gọi PlayerController.Instance
    public static PlayerController Instance { get; private set; }

    [Header("MOVEMENT SETTINGS ")]
    public InputAction moveAction;
    [SerializeField] private float speed = 5.0f;

    [Header("DASH SETTINGS")]
    [Tooltip("Phím lướt tùy chọn trong Input System (nếu để trống, tự động nhận phím Space hoặc Shift)")]
    public InputAction dashAction;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.8f;
    [SerializeField] private bool invincibleDuringDash = true;
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private TrailRenderer dashTrail;

    private bool isDashing = false;
    private bool canDash = true;
    private Vector2 dashDirection;

    public bool IsDashing => isDashing;
    public bool CanDash => canDash;

    private Rigidbody2D rb;
    private Vector2 move;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    [Header("HP UI & STATS ")]
    [SerializeField] private float maxHp = 20f;
    private float currentHp;
    [SerializeField] private Image hpBar;

    [Header("DAMAGE COOLDOWN")]
    [SerializeField] private float damageCooldownSeconds = 1f;
    private float nextDamageTime = 0f;

    [Header("MONEY SETTINGS ")]
    [SerializeField] public int totalMoney = 0;
    [SerializeField] private TextMeshProUGUI moneyText; 

    [Header("AUDIO SETTINGS ")]
    [SerializeField] private AudioManager audioManager; 
    [Header("INTERACTION SETTINGS ")]
    public InputAction TalkAction;

    public int TotalMoney => totalMoney; 
    public float CurrentHp => currentHp;
    public float MaxHp => maxHp;

    private void Awake()
    {
        // Thiết lập Singleton Pattern Chống trùng lặp Object Player khi chuyển Scene
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // Cấu hình tối ưu hệ thống vật lý Top-down chống rung, giật hình khi va chạm tường/quái
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
    }

    private void Start()
    {
        // Kích hoạt các Input Action mới
        moveAction.Enable();
        TalkAction.Enable();
        if (dashAction != null && dashAction.bindings.Count > 0)
        {
            dashAction.Enable();
        }

        // Khởi tạo các chỉ số cơ bản
        currentHp = maxHp;
        UpdateHpBar();
        UpdateMoneyUI();

        // Tự động kết nối AudioManager và phát nhạc nền
        if (audioManager == null)
        {
            audioManager = AudioManager.Instance;
        }
        StartGame();
    }

    private void Update()
    {
        // Đọc giá trị di chuyển từ bàn phím/gamepad
        move = moveAction.ReadValue<Vector2>();
        move = Vector2.ClampMagnitude(move, 1f); // Tránh hiện tượng đi chéo nhanh hơn đi thẳng

        HandleFlipAndAnimation();
        HandleDashInput();
    }

    private void FixedUpdate()
    {
        if (rb == null || isDashing) return;

        // Di chuyển nhân vật dựa theo thời gian cố định ổn định của hệ thống vật lý FixedUpdate
        Vector2 position = (Vector2)rb.position + move * speed * Time.fixedDeltaTime;
        rb.MovePosition(position);
    }

    private void HandleFlipAndAnimation()
    {
        if (spriteRenderer == null) return;

        // Xử lý quay mặt (Flip) dựa trên hướng trục X di chuyển
        if (move.x < 0) spriteRenderer.flipX = true;
        else if (move.x > 0) spriteRenderer.flipX = false;

        // Kích hoạt trạng thái chuyển cảnh Animation Run chính xác
        if (animator != null)
        {
            animator.SetBool("isRun", move != Vector2.zero);
        }
    }

    private void HandleDashInput()
    {
        if (!canDash || isDashing) return;

        bool isDashPressed = false;

        // 1. Kiểm tra InputAction nếu có gán
        if (dashAction != null && dashAction.enabled && dashAction.WasPressedThisFrame())
        {
            isDashPressed = true;
        }
        // 2. Tự động hỗ trợ phím Space (Phím cách) hoặc Shift trên bàn phím
        else if (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.leftShiftKey.wasPressedThisFrame))
        {
            isDashPressed = true;
        }

        if (isDashPressed)
        {
            StartCoroutine(DashRoutine());
        }
    }

    private System.Collections.IEnumerator DashRoutine()
    {
        canDash = false;
        isDashing = true;

        // Xác định hướng Dash: nếu đang di chuyển thì lướt theo hướng di chuyển, nếu đứng im thì lướt theo hướng mặt đang nhìn
        if (move != Vector2.zero)
        {
            dashDirection = move.normalized;
        }
        else
        {
            dashDirection = (spriteRenderer != null && spriteRenderer.flipX) ? Vector2.left : Vector2.right;
        }

        // Âm thanh lướt
        if (dashSound != null && audioManager != null)
        {
            audioManager.PlayEffect(dashSound);
        }

        // Bật vệt mờ TrailRenderer nếu có
        if (dashTrail != null) dashTrail.emitting = true;

        // Hiệu ứng bóng ma (mờ nhẹ và hơi ánh xanh khi lướt tốc độ cao)
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0.6f, 0.85f, 1f, 0.5f);
        }

        float timer = 0f;
        while (timer < dashDuration)
        {
            timer += Time.fixedDeltaTime;
            if (rb != null)
            {
                rb.MovePosition((Vector2)rb.position + dashDirection * dashSpeed * Time.fixedDeltaTime);
            }
            yield return new WaitForFixedUpdate();
        }

        // Kết thúc lướt
        isDashing = false;
        if (dashTrail != null) dashTrail.emitting = false;
        if (spriteRenderer != null) spriteRenderer.color = Color.white;

        // Chờ thời gian hồi chiêu Dash
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    // Hàm nhận sát thương trực tiếp từ bên ngoài (Đạn quái, Thân quái, Bẫy...)
    public void TakeDamage(float damage)
    {
        // Bất tử trong khi đang Dash lướt né đòn
        if (isDashing && invincibleDuringDash) return;

        if (Time.time < nextDamageTime) return; // Khung thời gian bất tử nhấp nháy gánh sát thương

        nextDamageTime = Time.time + damageCooldownSeconds;
        currentHp = Mathf.Max(currentHp - damage, 0);
        UpdateHpBar();

        if (currentHp <= 0) Die();
    }

    private void Die()
    {
        Debug.Log("[Player] Đã tử trận!");

        // Khóa điều khiển di chuyển và hành động
        SetControlsEnabled(false);

        // Hiệu ứng đổi màu tử trận
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0.6f, 0.2f, 0.2f, 0.8f);
        }

        // Tắt collider để không nhận thêm va chạm
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Kích hoạt giao diện Game Over
        if (EndGameManager.Instance != null)
        {
            EndGameManager.Instance.TriggerGameOver();
        }
        else
        {
            EndGameManager manager = FindFirstObjectByType<EndGameManager>();
            if (manager == null)
            {
                GameObject obj = new GameObject("EndGameManager");
                manager = obj.AddComponent<EndGameManager>();
            }
            manager.TriggerGameOver();
        }
    }

    protected void UpdateHpBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = currentHp / maxHp;
        }
    }

    // --- HỆ THỐNG TIỀN TỆ (MONEY LOGIC) ---
    public void AddMoney(int amount)
    {
        totalMoney += amount;
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = totalMoney.ToString();
        }
    }

    // --- HỆ THỐNG PHÁT ÂM THANH (AUDIO LOGIC) ---
    public void PlayCoinSound()
    {
        if (audioManager != null)
        {
            audioManager.PlayCoinSound();
        }
    }

    public void StartGame()
    {
        if (audioManager != null)
        {
            audioManager.PlayDefaultAudio();
        }
    }

    public void SetControlsEnabled(bool enabled)
    {
        if (enabled)
        {
            moveAction.Enable();
            TalkAction.Enable();
            if (dashAction != null && dashAction.bindings.Count > 0) dashAction.Enable();
        }
        else
        {
            moveAction.Disable();
            TalkAction.Disable();
            if (dashAction != null) dashAction.Disable();
            move = Vector2.zero;
            isDashing = false;
            if (rb != null) rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetBool("isRun", false);
        }
    }
}