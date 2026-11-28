using UnityEngine;

// 籐籃控制器（掛在 basket 上）
// 1. 點擊 / 觸控九宮格，籐籃移到那一格的正中央（按住拖曳也會跟著換格）
// 2. 籐籃永遠限制在 3x3 舞台範圍內
// 3. 碰到 Apple / Bomb 時通知導演加減分，並播放音效
public class BasketController : MonoBehaviour
{
    [Header("音效（把 wav/mp3 拖進來）")]
    public AudioClip appleSE;   // 接到蘋果
    public AudioClip bombSE;    // 接到炸彈
    [Range(0f, 1f)] public float volume = 1f;

    [Header("舞台（3x3 九宮格，每格 1 公尺，中心在 (0,0,0)）")]
    public float cellSize = 1f;      // 每一格的大小
    public int halfCells = 1;        // 中心往外幾格：1 → 格子座標 -1, 0, 1
    public float stageTopY = 0f;     // 舞台表面的高度（點擊位置用這個高度換算）

    GameDirector director;

    void Start()
    {
        director = FindAnyObjectByType<GameDirector>();
        if (director == null)
            Debug.LogWarning("場景裡找不到 GameDirector，分數不會更新。");
    }

    void Update()
    {
        // 時間到了就不能再移動
        if (director != null && !director.IsPlaying) return;

        if (!PointerInput.IsPressed(out Vector2 screenPos)) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        // 從相機往點擊位置射出一條射線，求它和「舞台表面」這個平面的交點
        Ray ray = cam.ScreenPointToRay(screenPos);
        Plane stage = new Plane(Vector3.up, new Vector3(0f, stageTopY, 0f));
        if (!stage.Raycast(ray, out float distance)) return;
        Vector3 hit = ray.GetPoint(distance);

        // 換算成格子編號（四捨五入到最近的一格），再限制在 -halfCells ~ halfCells
        int gx = Mathf.Clamp(Mathf.RoundToInt(hit.x / cellSize), -halfCells, halfCells);
        int gz = Mathf.Clamp(Mathf.RoundToInt(hit.z / cellSize), -halfCells, halfCells);

        // 移到該格中央（高度保持不變）
        transform.position = new Vector3(gx * cellSize, transform.position.y, gz * cellSize);
    }

    // 物品（Is Trigger）碰到籐籃時，Unity 會自動呼叫
    void OnTriggerEnter(Collider other)
    {
        if (director != null && !director.IsPlaying) return;

        // 用 Tag 分辨接到的是什麼
        if (other.CompareTag("Apple"))
        {
            if (director != null) director.GetApple();
            PlaySE(appleSE);
        }
        else if (other.CompareTag("Bomb"))
        {
            if (director != null) director.GetBomb();
            PlaySE(bombSE);
        }
        else
        {
            return; // 不是蘋果也不是炸彈，不處理
        }

        // 通知物品「被接住了」，物品會刪除自己
        ItemController item = other.GetComponent<ItemController>();
        if (item != null) item.Caught();
        else Destroy(other.gameObject);
    }

    void PlaySE(AudioClip clip)
    {
        if (clip == null) return;
        // 物品馬上會被 Destroy，所以不能用物品身上的 AudioSource。
        // PlayClipAtPoint 會在指定位置臨時產生一個物件來播放，播完自動刪除。
        // 位置用相機（AudioListener 所在處），聲音才不會因為距離變小聲。
        Vector3 pos = Camera.main != null ? Camera.main.transform.position : transform.position;
        AudioSource.PlayClipAtPoint(clip, pos, volume);
    }
}
