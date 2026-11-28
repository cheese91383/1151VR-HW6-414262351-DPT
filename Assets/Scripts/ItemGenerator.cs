using UnityEngine;

// 物品產生器 / 工廠（掛在空物件 ItemGenerator 上）
// 每隔 interval 秒，在九宮格隨機一格的上方產生一個物品，
// 有 bombRate 的機率是炸彈，其餘是蘋果。
public class ItemGenerator : MonoBehaviour
{
    [Header("Prefab（從 Project 視窗拖進來）")]
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("難度參數（遊戲中導演會依剩餘時間修改）")]
    [Tooltip("產生間隔（秒），越小越密集")]
    public float interval = 1.0f;
    [Tooltip("掉落速度（公尺/秒），越大越快")]
    public float speed = 3f;
    [Tooltip("炸彈比例 0~1，0.2 = 每個物品有 20% 機率是炸彈")]
    [Range(0f, 1f)] public float bombRate = 0.2f;

    [Header("產生位置")]
    public float spawnHeight = 4f;   // 從多高的地方掉下來
    public float cellSize = 1f;      // 九宮格每格大小
    public int halfCells = 1;        // 1 → 格子座標 -1, 0, 1

    [Header("亂數種子")]
    [Tooltip("勾選：每次開始都用目前時間當種子（每次掉落順序不同）")]
    public bool randomSeedFromTime = true;
    [Tooltip("不勾 randomSeedFromTime 時使用，固定種子 → 每次順序都一樣（方便測試）")]
    public int fixedSeed = 12345;

    float timer = 0f;
    GameDirector director;

    void Start()
    {
        director = FindAnyObjectByType<GameDirector>();
        if (randomSeedFromTime) Random.InitState(System.Environment.TickCount);
        else Random.InitState(fixedSeed);
    }

    // 讓導演一次修改三個參數
    public void SetParameter(float interval, float speed, float bombRate)
    {
        this.interval = Mathf.Max(0.05f, interval);
        this.speed = speed;
        this.bombRate = Mathf.Clamp01(bombRate);
    }

    void Update()
    {
        if (director != null && !director.IsPlaying) return;

        timer += Time.deltaTime;
        if (timer < interval) return;
        timer = 0f;

        // 決定要產生蘋果還是炸彈
        bool isBomb = Random.value < bombRate;
        GameObject prefab = isBomb ? bombPrefab : applePrefab;
        if (prefab == null) return;

        // 隨機挑一格（Random.Range 的 int 版本不包含最大值，所以要 +1）
        int gx = Random.Range(-halfCells, halfCells + 1);
        int gz = Random.Range(-halfCells, halfCells + 1);
        Vector3 pos = new Vector3(gx * cellSize, spawnHeight, gz * cellSize);

        GameObject item = Instantiate(prefab, pos, prefab.transform.rotation);

        // 把目前的掉落速度交給物品
        ItemController ctrl = item.GetComponent<ItemController>();
        if (ctrl != null) ctrl.dropSpeed = speed;
    }
}
