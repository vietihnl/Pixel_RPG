using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Đảm bảo bạn đã cài đặt TextMeshPro trong Project
using System.Collections;

public class Gun2 : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private Transform firePos;
    [SerializeField] private GameObject bulletPrefabs;
    [SerializeField] private float shotDelay = 0.30f;
    [SerializeField] private int maxAmmo = 20;
    [SerializeField] private float reloadTime = 2f; // Thời gian nạp đạn

    [Header("UI Settings")]
    [SerializeField] private TextMeshProUGUI ammoText;

    private int currentAmmo;
    private float nextShot;
    private bool isReloading = false;

    // === Public accessors cho PlayerHUD ===
    public int CurrentAmmo => currentAmmo;
    public int MaxAmmo => maxAmmo;
    public bool IsReloading => isReloading;

    private void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
    }

    void Update()
    {
        if (isReloading) return; // Khóa mọi hành động khi đang nạp đạn

        RotateGun();
        Shoot();
        Reload();
    }

    void RotateGun()
    {
        if (Mouse.current == null) return;

        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = transform.position.z;

        Vector3 displacement = mouseWorldPosition - transform.position;
        float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Lật súng theo hướng chuột
        if (Mathf.Abs(angle) > 90f)
            transform.localScale = new Vector3(1, -1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
    }

    [Header("Shotgun Settings")]
    [SerializeField] private int bulletCount = 5;      // Số lượng đạn (5 viên)
    [SerializeField] private float spreadAngle = 20f;  // Độ rộng góc tỏa (tổng 40 độ)

    void Shoot()
    {
        if (Mouse.current == null) return;

        bool isLeftMouseClicked = Mouse.current.leftButton.wasPressedThisFrame;

        if (isLeftMouseClicked && currentAmmo > 0 && Time.time > nextShot)
        {
            nextShot = Time.time + shotDelay;

            // Tính góc bắt đầu để đạn tỏa đều từ giữa sang hai bên
            float startAngle = -spreadAngle / 2;
            float angleStep = spreadAngle / (bulletCount - 1);

            for (int i = 0; i < bulletCount; i++)
            {
                float currentAngle = startAngle + (i * angleStep);

                // Xoay đạn dựa trên hướng của súng cộng thêm góc tỏa
                Quaternion rotation = firePos.rotation * Quaternion.Euler(0, 0, currentAngle);

                Instantiate(bulletPrefabs, firePos.position, rotation);
            }

            currentAmmo--;
            UpdateAmmoUI();
        }
    }

    void Reload()
    {
        bool isRightMouseClicked = Mouse.current.rightButton.wasPressedThisFrame;
        if (isRightMouseClicked && currentAmmo < maxAmmo && !isReloading)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;
        ammoText.text = "Reloading"; // Thông báo trên UI

        yield return new WaitForSeconds(reloadTime); // Chờ 2 giây

        currentAmmo = maxAmmo;
        isReloading = false;
        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        if (ammoText == null) return;

        if (currentAmmo > 0)
            ammoText.text = currentAmmo.ToString();
        else
            ammoText.text = "Empty";
    }
}