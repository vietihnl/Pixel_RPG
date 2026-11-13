using System.Collections.Generic;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    // Cấu trúc dữ liệu nhỏ để ghép cặp trực quan giữa Điểm Spawn và Prefab Quái tương ứng
    [System.Serializable]
    public struct SpawnConfig
    {
        public Transform spawnPoint;     
        public GameObject enemyPrefab;  
    }

    [Header("--- CẤU HÌNH CỬA / CỌC BẪY ---")]
    [SerializeField] private List<Door> doorsInRoom;      // Kéo Prefab hoặc Object cụm cọc bẫy vào đây

    [Header("--- CẤU HÌNH ĐỘI HÌNH QUÁI TRONG PHÒNG ---")]
    [SerializeField] private List<SpawnConfig> spawnList; // Danh sách ghép cặp Vị trí - Loại Quái ngoài Inspector

    // Danh sách nội bộ tự động lưu trữ các con quái thực tế được sinh ra khi trận đấu bắt đầu
    private List<Enemy> activeEnemies = new List<Enemy>();

    private bool isRoomActivated = false; // Kiểm tra phòng đã sập bẫy chưa
    private bool isRoomCleared = false;    // Kiểm tra phòng đã đánh xong chưa

    private void Start()
    {
        // Vừa vào game, ra lệnh cho tất cả các cụm cửa mở sẵn (thụt cọc xuống) để chờ Player
        foreach (Door door in doorsInRoom)
        {
            if (door != null) door.OpenDoor();
        }
    }

    private void Update()
    {
        // Nếu trận đấu đang diễn ra, liên tục quét xem bầy quái đã bị tiêu diệt hết chưa
        if (isRoomActivated && !isRoomCleared)
        {
            CheckEnemiesAlive();
        }
    }

    // Hàm phát hiện va chạm khi Player bước vào vùng quét (Box Collider 2D tích Is Trigger)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu phòng đang đánh hoặc đã dọn sạch từ trước thì bỏ qua không xử lý lại
        if (isRoomActivated || isRoomCleared) return;

        // Bắt buộc kiểm tra chuẩn xác Tag của Object va chạm có phải là Player không
        if (collision.CompareTag("Player"))
        {
            ActivateRoom();
        }
    }

    private void ActivateRoom()
    {
        isRoomActivated = true;
        Debug.Log("Player đã bước vào phòng! Đóng toàn bộ cửa và gọi quái vật xuất hiện!");

        // 1. Sập đồng loạt toàn bộ các lối ra/vào (Dựng cọc bẫy chặn đường)
        foreach (Door door in doorsInRoom)
        {
            if (door != null) door.CloseDoor();
        }

        // 2. Duyệt qua danh sách cấu hình để sinh chuẩn xác từng loại quái tại vị trí chỉ định
        foreach (SpawnConfig config in spawnList)
        {
            if (config.spawnPoint != null && config.enemyPrefab != null)
            {
                // Thực hiện Instantiate sinh quái vật ra map
                GameObject spawnedEnemyObj = Instantiate(config.enemyPrefab, config.spawnPoint.position, Quaternion.identity);

                // Trích xuất thành phần Script lớp cha Enemy trên con quái vừa sinh ra
                Enemy enemyScript = spawnedEnemyObj.GetComponent<Enemy>();

                if (enemyScript != null)
                {
                    // Đưa vào danh sách nội bộ để theo dõi trạng thái sống/chết
                    activeEnemies.Add(enemyScript);
                }
            }
        }
    }

    private void CheckEnemiesAlive()
    {
        // Duyệt ngược danh sách từ dưới lên để loại bỏ an toàn các con quái đã chết
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            // Nếu quái bị hủy hoàn toàn hoặc thuộc tính IsDead (kế thừa từ Enemy) báo true
            if (activeEnemies[i] == null || activeEnemies[i].IsDead)
            {
                activeEnemies.RemoveAt(i);
            }
        }

        // Khi số lượng quái còn sống trong phòng giảm về bằng 0 -> Phòng sạch bóng quân thù!
        if (activeEnemies.Count == 0)
        {
            ClearRoom();
        }
    }

    private void ClearRoom()
    {
        isRoomCleared = true;
        isRoomActivated = false;
        Debug.Log("Chúc mừng! Đã dọn sạch quái vật trong phòng. Mở cửa!");

        // Mở lại toàn bộ các cụm cửa (Thụt cọc bẫy xuống đất) cho Player đi tiếp
        foreach (Door door in doorsInRoom)
        {
            if (door != null) door.OpenDoor();
        }

        // Tự hủy Object Trigger quản lý căn phòng này đi để tránh gây nặng bộ nhớ game
        Destroy(gameObject, 0.5f);
    }
}