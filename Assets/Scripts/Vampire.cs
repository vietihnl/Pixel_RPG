using System.Collections;
using UnityEngine;

public class Vampire : Enemy
{
    [Header("Dash")]
    [SerializeField] private float dashSpeed = 14f;        // Tốc độ lao tới (Cậu có thể giảm số này xuống nếu thấy quá nhanh)
    [SerializeField] private float dashDuration = 0.2f;    // Thời gian lao (giây) - Đừng để quá dài quái sẽ lao xuyên map
    [SerializeField] private float prepareDelay = 0.35f;   // Thời gian đứng tụ lực gầm lên trước khi lao
    [SerializeField] private float biteRadius = 1.5f;      // Bán kính vùng cạp gây sát thương

    private bool isDashing = false;

    protected override bool IsReadyToAttack()
    {
        if (playerTransform == null) return false;
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        return distanceToPlayer <= stopDistance && !isDashing;
    }

    protected override void FixedUpdate()
    {
        // Khóa chặt Update của lớp cha, không cho phép xen vào khi đang lao chiêu
        if (isDashing) return;
        base.FixedUpdate();
    }

    protected override void AttackTarget()
    {
        StartCoroutine(DashAndBiteRoutine());
    }

    private IEnumerator DashAndBiteRoutine()
    {
        isDashing = true;

        // --- GIAI ĐOẠN 1: ĐỨNG IM TỤ LỰC ---
        rb.linearVelocity = Vector2.zero;

        if (GetAnimator() != null)
        {
            GetAnimator().Play("attack"); // Chạy hoạt ảnh gầm gừ tụ lực ban đầu
        }

        yield return new WaitForSeconds(prepareDelay);

        if (playerTransform == null || IsDead)
        {
            isDashing = false;
            yield break;
        }

        // --- GIAI ĐOẠN 2: LAO TỚI ÁP SÁT (DASH) ---
        // Khóa mục tiêu: Tính toán hướng di chuyển thẳng tới vị trí Player ngay lúc đó
        Vector2 dashDirection = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;

        float timer = 0f;
        while (timer < dashDuration)
        {
            if (IsDead || playerTransform == null) yield break;

            // Bơm vận tốc vật lý liên tục giúp quái lướt mượt mà đi tới mục tiêu thay vì biến hình
            rb.linearVelocity = dashDirection * dashSpeed;

            timer += Time.deltaTime;
            yield return null; // Chờ khung hình tiếp theo (Cập nhật liên tục để mượt hoạt ảnh)
        }

        // --- GIAI ĐOẠN 3: DỪNG LẠI CHUẨN BỊ ĐỚP ---
        rb.linearVelocity = Vector2.zero; // Lao xong thời gian quy định thì phanh khựng lại sát sườn Player

        // Chờ thêm 0.15 giây để cái mồm bổ xuống (Đồng bộ theo tiến trình khung hình hoạt ảnh)
        yield return new WaitForSeconds(0.15f);

        // --- GIAI ĐOẠN 4: ĐÚNG KHÚC NGOÁC MỒM BỔ XUỐNG -> NỔ DAMAGE ---
        if (!IsDead && playerTransform != null)
        {
            Collider2D hitPlayer = Physics2D.OverlapCircle(transform.position, biteRadius, LayerMask.GetMask("Player"));
            bool inBiteDistance = Vector2.Distance(transform.position, playerTransform.position) <= biteRadius;

            if ((hitPlayer != null || inBiteDistance) && playerController != null)
            {
                // MỞ KHÓA dòng này để trừ máu thực tế ngoài game:
                playerController.TakeDamage(attackDamage); 
                Debug.LogWarning("-> Vampire lao tới và CẠP trúng Player!");
            }
        }

        // Chờ nốt phần thu chiêu rút người lại (khoảng 0.3 giây)
        yield return new WaitForSeconds(0.3f);

        isDashing = false; // Mở khóa trả quyền di chuyển bình thường cho lớp cha
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, biteRadius);
    }
}