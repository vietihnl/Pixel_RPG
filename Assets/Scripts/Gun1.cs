using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Đảm bảo bạn đã cài đặt TextMeshPro trong Project
using System.Collections;

public class Gun1 : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private Transform firePos;
    [SerializeField] private GameObject bulletPrefabs;
    [SerializeField] private float shotDelay = 0.30f;
    [SerializeField] private int maxAmmo = 20;
    [SerializeField] private float reloadTime = 2f; // Thời gian nạp đạn
    private bool isShooting = false;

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

    void Shoot()
    {
        if (Mouse.current == null || isShooting) return;

        bool isLeftMouseClicked = Mouse.current.leftButton.wasPressedThisFrame;

        if (isLeftMouseClicked && currentAmmo > 0 && Time.time > nextShot)
        {
            // Bắt đầu chuỗi bắn 3 viên
            StartCoroutine(ShootBurst());
        }
    }

    private IEnumerator ShootBurst()
    {
        isShooting = true; // Khóa không cho click thêm trong lúc đang bắn burst
        nextShot = Time.time + shotDelay; // Cập nhật thời gian hồi chiêu

        for (int i = 0; i < 3; i++)
        {
            if (currentAmmo <= 0) break; // Hết đạn thì dừng

            // Tạo viên đạn
            
            Vector3 offset = transform.up * (i - 1) * 0.2f; // Điều chỉnh 0.2f để thay đổi độ hở
            Instantiate(bulletPrefabs, firePos.position + offset, firePos.rotation);

            currentAmmo--;
            UpdateAmmoUI();

            // Khoảng trễ giữa 3 viên đạn (0.1 giây là đủ nhanh để thấy "lần lượt")
            yield return new WaitForSeconds(0.1f);
        }

        isShooting = false; // Mở khóa cho lần bắn tiếp theo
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