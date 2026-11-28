using UnityEngine;
using TMPro;

// 導演（掛在空物件 GameDirector 上）
// 1. 主選單：顯示 Level 1 ~ 3，後面的關卡要前一關過關才解鎖，並顯示每關拿過的最高星數
// 2. 遊戲中：倒數計時、更新時間/分數 UI，接收籐籃通知（蘋果 +100、炸彈分數減半）
// 3. 每一關套用不同的難度參數（產生間隔、掉落速度、炸彈比例）
// 4. 時間到停止遊戲，依分數給 1~3 顆星，拿到 Stars To Pass 顆星就過關並解鎖下一關
//
// 選單與結算畫面用 OnGUI 畫，不需要 EventSystem，新舊 Input System 都能點。
public class GameDirector : MonoBehaviour
{
    [Header("遊戲中的 UI（Text - TextMeshPro）")]
    public TMP_Text timerText;
    public TMP_Text scoreText;
    [Tooltip("顯示 Level 幾（可以不放）")]
    public TMP_Text levelText;

    [Header("參照")]
    public ItemGenerator generator;

    [Header("規則")]
    public int appleScore = 100;
    [Tooltip("拿到幾顆星算過關（解鎖下一關）")]
    [Range(1, 3)] public int starsToPass = 2;

    [Header("三個關卡的難度")]
    public LevelData[] levels =
    {
        new LevelData { name = "Level 1", timeLimit = 30f, interval = 1.0f,  speed = 3.0f, bombRate = 0.15f, star1 = 800,  star2 = 1500, star3 = 2200 },
        new LevelData { name = "Level 2", timeLimit = 30f, interval = 0.7f,  speed = 4.5f, bombRate = 0.25f, star1 = 1000, star2 = 1800, star3 = 2600 },
        new LevelData { name = "Level 3", timeLimit = 30f, interval = 0.45f, speed = 6.0f, bombRate = 0.35f, star1 = 1000, star2 = 2000, star3 = 3000 },
    };

    [System.Serializable]
    public class LevelData
    {
        public string name;
        public float timeLimit;               // 時間限制（秒）
        public float interval;                // 產生間隔（秒）
        public float speed;                   // 掉落速度（公尺/秒）
        [Range(0f, 1f)] public float bombRate; // 炸彈比例
        public int star1, star2, star3;       // 拿到 1/2/3 顆星需要的分數
    }

    enum State { Menu, Playing, Result }
    State state = State.Menu;

    public bool IsPlaying => state == State.Playing;
    public int Score { get; private set; }

    int current;         // 現在玩的是第幾關（0 開始）
    float time;
    int resultStars;
    bool newUnlock;

    Texture2D starTex, whiteTex;

    void Start()
    {
        if (generator == null) generator = FindAnyObjectByType<ItemGenerator>();
        starTex = MakeStarTexture(128);
        whiteTex = Texture2D.whiteTexture;
        ShowMenu();
    }

    void Update()
    {
        if (state != State.Playing) return;

        time -= Time.deltaTime;
        if (time <= 0f)
        {
            time = 0f;
            EndLevel();
        }
        UpdateUI();
    }

    // ---------- 籐籃呼叫 ----------
    public void GetApple()
    {
        if (!IsPlaying) return;
        Score += appleScore;
        UpdateUI();
    }

    public void GetBomb()
    {
        if (!IsPlaying) return;
        Score /= 2;
        UpdateUI();
    }

    // ---------- 流程 ----------
    void ShowMenu()
    {
        state = State.Menu;
        ClearItems();
        SetHudVisible(false);
    }

    void StartLevel(int index)
    {
        current = index;
        LevelData lv = levels[index];
        Score = 0;
        time = lv.timeLimit;
        ClearItems();
        if (generator != null) generator.SetParameter(lv.interval, lv.speed, lv.bombRate);
        state = State.Playing;
        SetHudVisible(true);
        UpdateUI();
    }

    void EndLevel()
    {
        state = State.Result;
        ClearItems();

        LevelData lv = levels[current];
        resultStars = Score >= lv.star3 ? 3 : Score >= lv.star2 ? 2 : Score >= lv.star1 ? 1 : 0;

        // 記錄最高星數（關掉遊戲再開也會記得）
        bool hasNext = current + 1 < levels.Length;
        bool wasUnlocked = hasNext && Passed(current);
        if (resultStars > GetBestStars(current))
            PlayerPrefs.SetInt(StarKey(current), resultStars);
        PlayerPrefs.Save();
        newUnlock = hasNext && !wasUnlocked && Passed(current);
    }

    // ---------- 解鎖與星數 ----------
    string StarKey(int i) => "HW6_Stars_" + i;
    int GetBestStars(int i) => PlayerPrefs.GetInt(StarKey(i), 0);
    bool Passed(int i) => GetBestStars(i) >= starsToPass;

    // 第 1 關永遠開放；其他關要前一關過關
    bool IsUnlocked(int i) => i == 0 || Passed(i - 1);

    void ResetProgress()
    {
        for (int i = 0; i < levels.Length; i++) PlayerPrefs.DeleteKey(StarKey(i));
        PlayerPrefs.Save();
    }

    // ---------- UI ----------
    void UpdateUI()
    {
        if (timerText != null) timerText.text = Mathf.CeilToInt(time).ToString();
        if (scoreText != null) scoreText.text = Score + " point";
        if (levelText != null) levelText.text = levels[current].name;
    }

    void SetHudVisible(bool on)
    {
        if (timerText != null) timerText.gameObject.SetActive(on);
        if (scoreText != null) scoreText.gameObject.SetActive(on);
        if (levelText != null) levelText.gameObject.SetActive(on);
    }

    void ClearItems()
    {
        foreach (ItemController item in FindObjectsByType<ItemController>(FindObjectsSortMode.None))
            Destroy(item.gameObject);
    }

    // ---------- OnGUI：選單、結算畫面 ----------
    // 以 1920 x 1080（電腦橫式）為基準畫，再依實際螢幕縮放
    const float W = 1920f, H = 1080f;

    void OnGUI()
    {
        float s = Mathf.Min(Screen.width / W, Screen.height / H);
        float ox = (Screen.width - W * s) / 2f, oy = (Screen.height - H * s) / 2f;
        GUI.matrix = Matrix4x4.TRS(new Vector3(ox, oy, 0f), Quaternion.identity, new Vector3(s, s, 1f));

        if (state == State.Menu) DrawMenu();
        else if (state == State.Result) DrawResult();
        else if (timerText == null || scoreText == null) DrawHudFallback();

        GUI.matrix = Matrix4x4.identity;
    }

    void DrawMenu()
    {
        Panel(new Rect(260, 90, 1400, 900), new Color(0f, 0f, 0f, 0.55f));
        Label(new Rect(260, 130, 1400, 140), "Catch the Apple", 96, Color.white);
        Label(new Rect(260, 270, 1400, 70), $"Get {starsToPass} stars to unlock the next level", 40, new Color(1f, 1f, 1f, 0.8f));

        // 三張關卡卡片橫向排列
        float cardW = 400f, gap = 50f;
        float startX = W / 2f - (levels.Length * cardW + (levels.Length - 1) * gap) / 2f;
        for (int i = 0; i < levels.Length; i++)
        {
            Rect r = new Rect(startX + i * (cardW + gap), 380, cardW, 380);
            bool unlocked = IsUnlocked(i);
            Panel(r, unlocked ? new Color(0.95f, 0.55f, 0.2f, 0.95f) : new Color(0.4f, 0.4f, 0.4f, 0.9f));
            Label(new Rect(r.x, r.y + 50, r.width, 110), levels[i].name, 72, Color.white);

            if (unlocked)
            {
                DrawStars(new Rect(r.x + 40, r.y + 200, r.width - 80, 100), GetBestStars(i));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) StartLevel(i);
            }
            else
            {
                Label(new Rect(r.x, r.y + 210, r.width, 80), "LOCKED", 52, new Color(1f, 1f, 1f, 0.7f));
            }
        }

        if (Button(new Rect(W / 2f - 150, 840, 300, 90), "Reset", 40, new Color(0.3f, 0.3f, 0.3f, 0.9f)))
            ResetProgress();
    }

    void DrawResult()
    {
        LevelData lv = levels[current];
        bool passed = resultStars >= starsToPass;
        bool hasNext = current + 1 < levels.Length;

        Panel(new Rect(460, 60, 1000, 960), new Color(0f, 0f, 0f, 0.6f));
        Label(new Rect(460, 90, 1000, 100), lv.name, 72, Color.white);
        Label(new Rect(460, 190, 1000, 120), passed ? (hasNext ? "CLEAR!" : "ALL CLEAR!") : "TRY AGAIN", 96,
              passed ? new Color(1f, 0.85f, 0.2f) : new Color(1f, 0.45f, 0.4f));
        DrawStars(new Rect(660, 320, 600, 170), resultStars);
        Label(new Rect(460, 500, 1000, 90), Score + " point", 68, Color.white);
        Label(new Rect(460, 590, 1000, 60), $"Stars: {lv.star1} / {lv.star2} / {lv.star3}", 38, new Color(1f, 1f, 1f, 0.75f));
        if (newUnlock) Label(new Rect(460, 650, 1000, 60), levels[current + 1].name + " Unlocked!", 46, new Color(0.6f, 1f, 0.6f));

        // 按鈕橫向排列：(Next Level) Retry Menu
        int n = (passed && hasNext) ? 3 : 2;
        float bw = 280f, gap = 30f;
        float x = W / 2f - (n * bw + (n - 1) * gap) / 2f, y = 820f;
        if (passed && hasNext)
        {
            if (Button(new Rect(x, y, bw, 120), "Next Level", 48, new Color(0.95f, 0.55f, 0.2f, 0.95f))) StartLevel(current + 1);
            x += bw + gap;
        }
        if (Button(new Rect(x, y, bw, 120), "Retry", 48, new Color(0.25f, 0.6f, 0.9f, 0.95f))) StartLevel(current);
        x += bw + gap;
        if (Button(new Rect(x, y, bw, 120), "Menu", 48, new Color(0.35f, 0.35f, 0.35f, 0.95f))) ShowMenu();
    }

    void DrawHudFallback()
    {
        Label(new Rect(20, 20, 1880, 90), $"{levels[current].name}   Time {Mathf.CeilToInt(time)}   Score {Score}", 56, Color.black, TextAnchor.UpperLeft);
    }

    // ---------- 小工具 ----------
    void Panel(Rect r, Color c)
    {
        Color old = GUI.color; GUI.color = c;
        GUI.DrawTexture(r, whiteTex);
        GUI.color = old;
    }

    void Label(Rect r, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = size, alignment = anchor, fontStyle = FontStyle.Bold };
        st.normal.textColor = color;
        GUI.Label(r, text, st);
    }

    bool Button(Rect r, string text, int size, Color color)
    {
        Panel(r, color);
        Label(r, text, size, Color.white);
        return GUI.Button(r, GUIContent.none, GUIStyle.none);
    }

    // 畫 3 顆星，前 count 顆是金色，其他是灰色
    void DrawStars(Rect area, int count)
    {
        float size = Mathf.Min(area.height, area.width / 3f);
        float startX = area.x + (area.width - size * 3f) / 2f;
        Color old = GUI.color;
        for (int i = 0; i < 3; i++)
        {
            GUI.color = i < count ? new Color(1f, 0.8f, 0.1f) : new Color(1f, 1f, 1f, 0.25f);
            GUI.DrawTexture(new Rect(startX + i * size, area.y, size, size), starTex);
        }
        GUI.color = old;
    }

    // 用程式畫一張白色五角星貼圖（不用另外準備圖片）
    static Texture2D MakeStarTexture(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        Vector2[] pts = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float a = Mathf.PI / 2f + i * Mathf.PI / 5f;
            float r = (i % 2 == 0) ? 0.48f : 0.2f;
            pts[i] = new Vector2(0.5f + r * Mathf.Cos(a), 0.52f + r * Mathf.Sin(a));
        }
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                // 4x 超取樣讓邊緣平滑
                int hit = 0;
                for (int sy = 0; sy < 2; sy++)
                    for (int sx = 0; sx < 2; sx++)
                        if (Inside(pts, new Vector2((x + 0.25f + sx * 0.5f) / n, (y + 0.25f + sy * 0.5f) / n))) hit++;
                px[y * n + x] = new Color(1f, 1f, 1f, hit / 4f);
            }
        tex.SetPixels(px);
        tex.Apply();
        return tex;
    }

    static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            if ((poly[i].y > p.y) != (poly[j].y > p.y) &&
                p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                inside = !inside;
        return inside;
    }
}
