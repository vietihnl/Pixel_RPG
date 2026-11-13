using UnityEngine;
using System.Collections;
using TMPro; // Nếu bạn dùng TextMeshPro cho máu

public class BossNecro : Enemy
{
    [Header("--- BOSS SKILLS CONFIG ---")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject energyBallPrefab;
    [SerializeField] private float energyBallSpeed = 7f;
    [SerializeField] private GameObject ringBulletPrefab;
    [SerializeField] private int ringBulletCount = 8;
    [SerializeField] private GameObject minionPrefab;
    [SerializeField] private int minionSpawnCount = 2;
    [SerializeField] private TMP_Text hpText; // Gán text hiển thị máu vào đây
    private Coroutine brainCoroutine;

    private bool isExecutingSkill = false;

    protected override void Start()
    {
        base.Start();
        UpdateHpUI();
        
        // Phát nhạc nền Boss
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBossAudio();
        }

        brainCoroutine = StartCoroutine(BossBrainRoutine());
    }

    protected override void FixedUpdate()
    {
        if (IsDead) return;

        HandleFlip();
        rb.linearVelocity = Vector2.zero; // Ép đứng yên

        if (playerTransform != null && Vector2.Distance(transform.position, playerTransform.position) <= 10f)
        {
            if (IsReadyToAttack())
            {
                if (Time.time >= nextAttackTime) // nextAttackTime phải là protected trong Enemy
                {
                    AttackTarget();
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
        }
    }

    protected override void AttackTarget()
    {
        if (isExecutingSkill) return;
        StartCoroutine(CastSkillRoutine(Random.Range(1, 4)));
    }

    private IEnumerator CastSkillRoutine(int skillNumber)
    {
        isExecutingSkill = true;
        if (GetAnimator() != null) GetAnimator().SetTrigger("Attack");

        yield return new WaitForSeconds(0.4f);

        if (!IsDead)
        {
            switch (skillNumber)
            {
                case 1: CastEnergyBall(); break;
                case 2: CastTrumpetRing(); break;
                case 3: CastSummonMinions(); break;
            }
        }
        yield return new WaitForSeconds(0.4f);
        isExecutingSkill = false;
    }

    // Các hàm kỹ năng
    private void CastEnergyBall()
    {
        if (energyBallPrefab == null || playerTransform == null) return;
        Vector2 dir = ((Vector2)playerTransform.position - (Vector2)firePoint.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        GameObject bullet = Instantiate(energyBallPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        IgnoreBossCollisions(bullet);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = dir * energyBallSpeed;
        Destroy(bullet, 4f);
    }

    private void CastTrumpetRing()
    {
        for (int i = 0; i < ringBulletCount; i++)
        {
            float angle = i * (360f / ringBulletCount);
            GameObject bullet = Instantiate(ringBulletPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
            IgnoreBossCollisions(bullet);
        }
    }

    private void CastSummonMinions()
    {
        for (int i = 0; i < minionSpawnCount; i++)
            Instantiate(minionPrefab, firePoint.position + (Vector3)Random.insideUnitCircle, Quaternion.identity);
    }

    private void IgnoreBossCollisions(GameObject bullet)
    {
        Collider2D bCol = bullet.GetComponent<Collider2D>();
        if (bCol != null && col != null) Physics2D.IgnoreCollision(bCol, col);
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        UpdateHpUI();
        if (!IsDead && GetAnimator() != null) GetAnimator().SetTrigger("Hit");
    }

    protected override void Die()
    {
        isDead = true;
        if (brainCoroutine != null) StopCoroutine(brainCoroutine); // Dừng bộ não khi chết

        // Trả lại nhạc nền bình thường của màn chơi khi Boss bị hạ
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDefaultAudio();
        }

        if (GetAnimator() != null) GetAnimator().SetTrigger("Die");
        if (col != null) col.enabled = false;
        Destroy(gameObject, 1.5f);
    }

    private void HandleFlip()
    {
        if (playerTransform == null) return;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.flipX = playerTransform.position.x < transform.position.x;
    }

    protected override bool IsReadyToAttack()
    {
        if (playerTransform == null) return false;
        // Kiểm tra khoảng cách để quyết định có sẵn sàng tấn công hay không
        return Vector2.Distance(transform.position, playerTransform.position) <= 10f;
    }

    private void UpdateHpUI()
    {
        // SỬA LỖI CS0122: Giờ đây khi currentHp/maxHp là protected, bạn có thể gọi được
        if (hpText != null)
            hpText.text = Mathf.Ceil(currentHp).ToString() + " / " + maxHp.ToString();
    }
   
   
    private IEnumerator BossBrainRoutine()
    {
        while (!IsDead)
        {
            // Khoảng nghỉ giữa các lần ra chiêu (2-3 giây)
            yield return new WaitForSeconds(Random.Range(1f, 3f));

            if (playerTransform != null && Vector2.Distance(transform.position, playerTransform.position) <= 15f)
            {
                if (!isExecutingSkill)
                {
                    // Random chiêu từ 1 đến 3
                    StartCoroutine(CastSkillRoutine(Random.Range(1, 4)));
                }
            }
        }
    }
}