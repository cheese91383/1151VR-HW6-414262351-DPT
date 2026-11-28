# 1151VR-HW6-414262351-DPT

- YouTube : <https://youtu.be/v7s8htoKpPs?si=wrJsMNMeX0Jp5TdL>
- GitHub : <https://github.com/cheese91383/1151VR-HW6-414262351-DPT>

主選單（三個關卡與每關最高星數）

![主選單](images/螢幕擷取畫面%202026-11-28%20203904.png)

遊戲中（Level 1，籐籃、蘋果與地上的影子）

![遊戲中](images/螢幕擷取畫面%202026-11-28%20203947.png)

## 成品功能

- 主選單有 Level 1、Level 2、Level 3 三個關卡，一開始只有 Level 1 可以玩，Level 2、3 上鎖，前一關拿到 2 顆星才會解鎖。
- 3×3 九宮格舞台，用滑鼠點擊某一格，籐籃會移到那一格的正中央，按住拖曳也會跟著換格，而且永遠不會超出舞台。
- 蘋果和炸彈從上方隨機的格子掉下來，Directional Light 從正上方照射，地上的影子會提示物品要掉在哪一格。
- 接到蘋果 +100 分，接到炸彈分數減半，各有不同音效。
- 每關 30 秒倒數，畫面左上顯示分數、上方顯示關卡、右上顯示剩餘時間。
- 時間到停止遊戲，依分數給 1~3 顆星，可以選 Next Level、Retry 或回 Menu；主選單會顯示每關拿過的最高星數，關掉遊戲再開也會記得。
- 三個關卡的掉落速度、產生間隔、炸彈比例都不同，一關比一關難（關卡設計）。

## 操作方式

| 操作 | 功能 |
|---|---|
| 滑鼠左鍵點擊九宮格 | 籐籃移到該格中央 |
| 按住拖曳 | 籐籃跟著換格 |
| 主選單點 Level | 開始該關卡（上鎖的關卡不能點） |
| 結算畫面按鈕 | Next Level 下一關／Retry 重玩／Menu 回主選單 |

## 製作流程

### 1. 遊戲設計

照講義 7-1 的步驟規劃：

| 步驟 | 內容 |
|---|---|
| ① 列出物件 | 九宮格舞台、籐籃、蘋果、炸彈、時間 UI、分數 UI |
| ② 控制器腳本 | 籐籃控制器（BasketController）、物品控制器（ItemController，蘋果和炸彈共用） |
| ③ 產生器腳本 | 物品工廠（ItemGenerator） |
| ④ 導演腳本 | GameDirector：管理時間與分數、更新 UI、主選單與三個關卡 |
| ⑤ 編寫順序 | 物品掉落 → 籐籃移動 → 碰撞偵測 → 產生器 → 導演 → 調整難度 |

### 2. 建立專案與場景

- Unity 6（6000.x）建立 3D 專案，場景存成 `Assets/Scenes/GameScene`。
- Game 視窗畫面尺寸設成 1920×1080（電腦橫式）。
- 舞台：9 個 Cube（Scale 0.95, 0.2, 0.95），放在 X、Z = -1、0、1 的位置，表面高度 Y = 0，用深淺兩種材質排成棋盤格。
- 相機：Position (0, 5, -4.5)，Rotation (50, 0, 0)，從斜上方看整個舞台。
- 燈光：Directional Light Rotation (90, 0, 0)，Soft Shadows，光從正上方往下照，影子會出現在物品正下方。
- 籐籃、蘋果、炸彈：自己用 Blender 製作的 low poly 模型（Basket.fbx、Apple.fbx、Bomb.fbx）。籐籃加上 Box Collider；蘋果和炸彈有 Sphere Collider（Is Trigger）與 Rigidbody（不使用重力、Is Kinematic），Tag 分別是 `Apple`、`Bomb`，做成 Prefab。

### 3. 腳本

放在 `Assets/Scripts`：

| 腳本 | 掛在 | 功能 |
|---|---|---|
| `BasketController.cs` | basket | 滑鼠/觸控移到九宮格中央、限制在舞台內、OnTriggerEnter 依 Tag 通知導演、PlayClipAtPoint 播放音效 |
| `ItemController.cs` | Apple、Bomb Prefab | 從上方往下掉，低於舞台就 Destroy，被接住時刪除 |
| `ItemGenerator.cs` | ItemGenerator（空物件） | 每隔 Interval 秒在隨機格子上方產生物品，BombRate 機率是炸彈，Speed 決定掉落速度 |
| `GameDirector.cs` | GameDirector（空物件） | 主選單、三個關卡的難度參數、倒數與分數 UI、蘋果 +100、炸彈分數減半、時間到結算星星、過關解鎖下一關 |
| `PointerInput.cs` | （不用掛） | 同時支援舊版 Input Manager 與新版 Input System 的滑鼠/觸控 |

| 功能 | 做法 |
|---|---|
| 移到格子中央 | `Camera.ScreenPointToRay` 從點擊位置射出射線，和舞台表面的平面求交點，X、Z 用 `Mathf.RoundToInt` 四捨五入到最近的整數格。 |
| 限制在舞台內 | 格子座標用 `Mathf.Clamp` 限制在 -1 ~ 1，點到舞台外面時籐籃停在最邊的那一格。 |
| 掉落 | `transform.Translate(0, -dropSpeed * Time.deltaTime, 0)`，乘上 deltaTime 讓不同電腦速度一樣。 |
| 自動刪除 | 每幀檢查 Y 座標，低於 -1（舞台下方、畫面外）就 `Destroy(gameObject)`。 |
| 碰撞偵測 | 物品的 Collider 勾 Is Trigger 並加上 Rigidbody，籐籃的 `OnTriggerEnter` 用 `CompareTag("Apple")`／`CompareTag("Bomb")` 分辨種類。 |
| 音效 | 物品被接住的瞬間就被刪除，放在物品身上的 AudioSource 來不及播放，所以用 `AudioSource.PlayClipAtPoint()` 在相機位置另外產生暫時物件播放。 |
| 隨機位置 | `Random.Range(-1, 2)` 取得 -1、0、1 三種格子座標（int 版本不包含最大值）。 |
| 炸彈機率 | `Random.value < bombRate` 時產生炸彈，否則產生蘋果。 |
| 亂數種子 | 開始時用 `Random.InitState(System.Environment.TickCount)` 以目前時間當種子，每次掉落順序不同；也可以改用固定種子方便測試。 |
| 通知導演 | 籐籃接到物品時呼叫導演的 `GetApple()`／`GetBomb()`，導演改分數後更新 UI（講義 7-7-3 的流程）。 |
| 時間到 | 導演把 `IsPlaying` 設為 false，產生器停止產生、籐籃不能移動、清掉場上的物品，顯示結算畫面。 |
| 三個關卡 | 導演裡有 `LevelData` 陣列，每關有自己的時間、Interval、Speed、BombRate 和 1~3 星分數。開始某一關時呼叫產生器的 `SetParameter()` 換成該關的難度。 |
| 星星與解鎖 | 時間到依分數判斷 0~3 顆星，用 `PlayerPrefs` 記錄每關最高星數；第 N 關的前一關最高星數 ≥ 2 才解鎖。 |
| 主選單與結算畫面 | 用 `OnGUI` 畫面板、按鈕和星星（星星貼圖用程式畫），以 1920×1080 為基準縮放，不需要 EventSystem，新舊 Input System 都能點。 |

### 4. UI

- Canvas：Scale With Screen Size，Reference Resolution 1920×1080。
- `Score`（左上）：顯示 `xxx point`。
- `Level`（上方中間）：顯示目前關卡。
- `Time`（右上）：顯示剩餘秒數。
- 主選單與結算畫面：由 GameDirector 的 OnGUI 畫出，上鎖的關卡顯示灰色 LOCKED，結算畫面顯示星星與按鈕。

## 關卡設計（難度調整）

### 試玩發現的問題

先只做一關、用固定參數（Interval 1 秒、Speed 3、BombRate 20%）試玩，發現跟講義 7-8-1 一樣的問題：

- 前 10 秒很好玩，但之後一直都是同樣的節奏，動作太單調。
- 物品掉得慢，看到影子後有很多時間反應，幾乎不會失誤，沒有緊張感。
- 玩完一次就沒有目標，不會想再玩。

### 三個關卡的參數

| 關卡 | 時間 | Interval（產生間隔） | Speed（掉落速度） | BombRate（炸彈比例） | 1 星 | 2 星（過關） | 3 星 |
|---|---|---|---|---|---|---|---|
| Level 1 | 30 秒 | 1.0 秒 | 3.0 | 15% | 800 | 1500 | 2200 |
| Level 2 | 30 秒 | 0.7 秒 | 4.5 | 25% | 1000 | 1800 | 2600 |
| Level 3 | 30 秒 | 0.45 秒 | 6.0 | 35% | 1000 | 2000 | 3000 |

### 為什麼這樣設計

- **分成三關、一關比一關難，讓玩家進入 Flow 狀態**：講義提到「玩家的能力符合挑戰的難易度時會進入 Flow 狀態」。Level 1 讓玩家熟悉操作，過關後能力提升了，Level 2、3 的難度也跟著提升，一直保持「比自己的能力難一點」。
- **前一關沒過不能玩下一關**：確保玩家已經有足夠的能力才面對更難的挑戰，避免一開始就玩最難的關卡而想放棄；解鎖新關卡本身也是獎勵。
- **掉落速度（Speed）3 → 4.5 → 6**：物品從 4 公尺高掉到籐籃，Speed 3 時大約有 1.2 秒反應時間，Speed 6 只剩約 0.6 秒，要看到影子就馬上反應。沒有再更快，因為再快就來不及從九宮格一邊移到另一邊，會變成靠運氣。
- **產生間隔（Interval）1.0 → 0.7 → 0.45 秒**：Level 3 空中同時會有 2~3 個物品，玩家要判斷先接哪一個，不只是單純反應，還要做選擇。
- **炸彈比例（BombRate）15% → 25% → 35%**：炸彈會讓分數減半，分數越高損失越大。後面的關卡炸彈變多，玩家要在「多接蘋果衝分數」和「躲炸彈保住分數」之間取捨。沒有超過 50%，避免蘋果太少變成只是在躲炸彈。
- **1~3 顆星，2 顆星過關**：Level 1 每局大約掉 25 個蘋果，正常接住大部分就能拿到 2 顆星（1500 分）；要 3 顆星則幾乎不能漏接，而且最後不能接到炸彈。星星讓已經過關的玩家還有「挑戰 3 星」的目標，會想重玩。後面兩關的物品比較多，所以星星分數也調高，但因為更難接、炸彈更多，實際上更難拿到。
- **每關 30 秒**：講義提到時間限制太緊會有壓迫感、太長又會單調。三關各 30 秒，一關結束馬上有結算和下一個目標，節奏比一局 60 秒更緊湊。

