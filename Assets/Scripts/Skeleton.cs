using System.Collections;
using UnityEngine;

public class Skeleton : Enemy
{
    [Header("Attack Timing (Căn thời gian gây damage)")]
    [Tooltip("Thời gian từ lúc bắt đầu vung kiếm đến khi kiếm chém trúng (ở giữa hoạt ảnh chém)")]
    [SerializeField] private float attackDamageDelay = 0.45f;
    [Tooltip("Khoảng cách tối đa để nhát chém trúng Player")]
    [SerializeField] private float hitRange = 2.0f;

    [Header("Loot Settings Extra")]
    [SerializeField] private GameObject potionPrefab; // Kéo bình máu vào đây
    [SerializeField][Range(0f, 1f)] private float dropRate = 0.5f; // 50% tỉ lệ rơi

    private Coroutine attackCoroutine;
    private bool isAttacking = false;

    // 1. Kiểm tra điều kiện áp sát để tấn công
    protected override bool IsReadyToAttack()
    {
        // Nếu đang trong quá trình chém kiếm, giữ nguyên trạng thái tấn công (đứng yên chém)
        if (isAttacking) return true;

        if (col == null || playerCollider == null) return false;

        // Tính khoảng cách rìa Collider giữa quái và Player
        ColliderDistance2D colliderDist = col.Distance(playerCollider);
        return colliderDist.isOverlapped || colliderDist.distance <= 0.25f;
    }

    // 2. Kích hoạt hoạt ảnh chém riêng của Skeleton khi đủ tầm
    protected override void AttackTarget()
    {
        // ĐANG CHÉM THÌ KHÔNG GỌI LẠI (Tránh bị spam mỗi frame làm hủy Coroutine)
        if (isAttacking) return;

        isAttacking = true;

        Animator skeletonAnim = GetAnimator();
        if (skeletonAnim != null)
        {
            skeletonAnim.SetTrigger("Attack");
        }

        attackCoroutine = StartCoroutine(DealDamageAtMidAnimationRoutine());
    }

    private IEnumerator DealDamageAtMidAnimationRoutine()
    {
        // Chờ đến đúng giữa hoạt ảnh vung kiếm chém xuống (0.45s)
        yield return new WaitForSeconds(attackDamageDelay);

        // Kiểm tra điều kiện: Quái còn sống và Player vẫn còn tồn tại
        if (!IsDead && playerController != null && playerTransform != null)
        {
            float distance = Vector2.Distance(transform.position, playerTransform.position);
            if (distance <= hitRange)
            {
                playerController.TakeDamage(attackDamage);
                Debug.Log($"[{gameObject.name}] Đã chém trúng Player! Sát thương: {attackDamage}");
            }
            else
            {
                Debug.Log($"[{gameObject.name}] Player đã né đòn chém thành công!");
            }
        }

        // Chờ nốt phần còn lại của hoạt ảnh chém để hồi chiêu
        yield return new WaitForSeconds(Mathf.Max(0.2f, 0.8f - attackDamageDelay));

        isAttacking = false;
        attackCoroutine = null;
    }

    // 3. ĐẶC BIỆT: Khi Player chạy ra ngoài rìa Collider
    protected override void OnOutofAttackRange()
    {
        // Chỉ reset trigger nếu chưa bước vào đòn chém thực tế
        if (!isAttacking)
        {
            Animator skeletonAnim = GetAnimator();
            if (skeletonAnim != null)
            {
                skeletonAnim.ResetTrigger("Attack");
            }
        }
    }

    protected override void Die()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
        isAttacking = false;

        base.Die();

        if (potionPrefab != null && Random.value <= dropRate)
        {
            Vector3 offset = transform.up * 2 * 0.2f;
            Instantiate(potionPrefab, transform.position + offset, Quaternion.identity);
        }
    }
}
