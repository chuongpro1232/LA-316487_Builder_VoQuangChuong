using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// Bảng chơi: đọc màn từ JSON, vẽ lưới và ghi, tạo tàu, nhận cú chạm,
// giữ đồng hồ, thắng thua, hoàn tác. Giao diện chữ và nút nằm ở GameUI.cs.
public class Board : MonoBehaviour
{
    public enum GameState { Ready, Playing, Won, Lost }

    [Tooltip("Màn bắt đầu, đếm từ 0, theo thứ tự tên file trong Resources/Levels")]
    public int levelIndex = 0;

    // Mọi tàu cùng tốc độ (luật của đề). 11 ô mỗi giây giống bản web.
    public const float CellsPerSecond = 11f;

    // Mỗi tàu một màu. Đầu tàu dùng cùng màu nhưng tối hơn.
    readonly Dictionary<string, Sprite> sprites = new();
    readonly Dictionary<string, AudioClip> sounds = new();
    AudioSource speaker;
    bool checkPending;
    public bool Muted { get; private set; }
    public void ToggleSound()
    {
        Muted = !Muted;
        speaker.mute = Muted;
        PlayerPrefs.SetInt("Muted", Muted ? 1 : 0);
        PlayerPrefs.Save();
        Sound("Click");
    }

    public void Sound(string key)
    {
        if (!sounds.TryGetValue(key, out var clip))
            sounds[key] = clip = Resources.Load<AudioClip>(key);
        if (clip && !Muted) speaker.PlayOneShot(clip);
    }

    public Sprite Art(string key)
    {
        if (sprites.TryGetValue(key, out var sprite)) return sprite;
        var tex = Resources.Load<Texture2D>(key);
        return sprites[key] = Sprite.Create(tex, new Rect(0,0,tex.width,tex.height),
            Vector2.one * .5f, tex.width, 0, SpriteMeshType.FullRect);
    }

    static readonly Color SwitchArrowColor = new Color(0.39f, 0.22f, 0.02f);
    static readonly Color BackgroundColor = new Color(0.93f, 0.93f, 0.93f);

    // ---------- Trạng thái để GameUI đọc ----------
    public LevelData Level { get; private set; }
    public GameState State { get; private set; }
    public float Elapsed { get; private set; }            // số giây đã chơi, chỉ chạy sau lần chạm đầu
    public float TimeLeft => Mathf.Max(0f, Level.time - Elapsed);
    public int TrainsLeft => trains.Count(t => t.state != Train.State.Gone);
    public int LevelCount => levelFiles.Length;
    public bool HasNextLevel => levelIndex + 1 < levelFiles.Length;
    public bool CanUndo => State == GameState.Playing && moveLog.Count > 0;
    public string Message { get; private set; } = "";
    public bool MessageIsBad { get; private set; }

    TextAsset[] levelFiles = new TextAsset[0];
    static Sprite square;  // sprite trắng 1x1 đơn vị, tô màu bằng SpriteRenderer.color
    Transform root;        // mọi thứ vẽ ra nằm dưới đây, xoá root là xoá cả màn
    readonly List<Train> trains = new List<Train>();
    readonly List<Train> moveLog = new List<Train>(); // các tàu đã cho chạy, theo thứ tự, để hoàn tác
    float messageTimer;                                // > 0 thì thông báo tự tắt khi hết giờ

    // Ghi: hướng hiện tại, mũi tên để xoay, và lúc lật gần nhất để làm hiệu ứng.
    int[] switchDirs = new int[0];
    Transform[] switchArrows = new Transform[0];
    Transform[] switchBlocks = new Transform[0];
    float[] switchFlipTime = new float[0];
    const float FlipAnimTime = 0.25f;
    const string StuckMessage = "Hết nước đi. Bấm Hoàn tác để thử thứ tự khác";

    void Start()
    {
        // Lấy mọi file JSON trong Resources/Levels rồi xếp theo tên.
        // Thêm level_06.json là có màn mới, không phải sửa code.
        speaker = gameObject.AddComponent<AudioSource>();
        Muted = PlayerPrefs.GetInt("Muted", 0) == 1;
        speaker.mute = Muted;
        levelFiles = Resources.LoadAll<TextAsset>("Levels").OrderBy(f => f.name).ToArray();
        if (levelFiles.Length == 0)
        {
            Debug.LogError("Không tìm thấy file màn nào trong Assets/Resources/Levels");
            return;
        }
        LoadLevel(levelIndex);
    }

    // ---------- Nạp màn, chơi lại, chuyển màn ----------

    public void LoadLevel(int index)
    {
        levelIndex = Mathf.Clamp(index, 0, levelFiles.Length - 1);
        Level = JsonUtility.FromJson<LevelData>(levelFiles[levelIndex].text);
        Debug.Log($"Đã đọc màn {levelFiles[levelIndex].name}: bảng {Level.size}x{Level.size}, {Level.trains.Length} tàu, {Level.switches.Length} ghi");

        State = GameState.Ready;   // đồng hồ chưa chạy, chờ lần chạm đầu tiên
        Elapsed = 0f;
        checkPending = true;
        moveLog.Clear();
        SetMessage("Chạm vào tàu để đưa tất cả ra khỏi ga.", false, 0f);

        CheckLevel();
        Draw();
        FitCamera();
    }

    public float Best(int i) => PlayerPrefs.GetFloat("Best.Dense." + levelFiles[i].name, 0);
    public void Restart() => LoadLevel(levelIndex);
    public void NextLevel() => LoadLevel(levelIndex + 1);

    // ---------- Mỗi khung hình ----------

    void Update()
    {
        if (Level == null) return;
        FitCamera(); // màn hình có thể đổi cỡ (WebGL toàn màn hình, xoay điện thoại)
        AnimateSwitches();

        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f) Message = "";
        }

        if (State == GameState.Playing)
        {
            Elapsed += Time.deltaTime;

            if (TrainsLeft == 0)
            {
                State = GameState.Won;
                Sound("Win");
                string key = "Best.Dense." + levelFiles[levelIndex].name;
                if (Elapsed < PlayerPrefs.GetFloat(key, float.MaxValue))
                {
                    PlayerPrefs.SetFloat(key, Elapsed);
                    PlayerPrefs.Save();
                }
                SetMessage($"Qua màn trong {Elapsed:0.0} giây", false, 0f);
            }
            else if (Elapsed >= Level.time)
            {
                Elapsed = Level.time;
                State = GameState.Lost;
                Sound("Lose");
                SetMessage("Hết giờ", true, 0f);
            }
            else
            {
                CheckStuck();
            }
        }

        if (State == GameState.Ready || State == GameState.Playing) ReadTap();
    }

    void ReadTap()
    {
        // Pointer gộp cả chuột và cảm ứng, nên chạy được trên máy tính lẫn điện thoại (WebGL).
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;
        if (GameUI.IsOverUI(pointer.position.ReadValue())) return; // bấm vào nút thì không tính là chạm bảng

        Vector2 world = Camera.main.ScreenToWorldPoint(pointer.position.ReadValue());
        int cell = WorldToCell(world);
        if (cell < 0) return;

        // Chỉ chạm được tàu đang đứng yên.
        Train train = trains.Find(t => t.state == Train.State.Idle && System.Array.IndexOf(t.startCells, cell) >= 0);
        if (train != null) Tap(train);
    }

    // ---------- Chạm vào tàu: chạy hay dội lại ----------

    void Tap(Train train)
    {
        checkPending = true;
        if (State == GameState.Ready) State = GameState.Playing; // đồng hồ chạy từ lần chạm đầu tiên

        LevelChecker.RouteResult route = LevelChecker.Route(Level, switchDirs, train.startCells);
        BuildPath(train, route, out List<Vector2> path, out List<int> pathCells);
        int firstAhead = train.Length;

        // Đi dọc các ô phía trước đầu tàu. Gặp ô đang bị tàu khác giữ thì dừng.
        int free = 0;
        foreach (int c in route.ahead)
        {
            Train blocker = trains.Find(t => t != train && t.Holds(c));
            if (blocker != null)
            {
                train.Bounce(path, pathCells, free);
                Sound("Bump");
                blocker.Flash();
                SetMessage(blocker.state == Train.State.Moving ? "Chờ tàu kia chạy qua đã" : "Bị chắn", false, 1.2f);
                return;
            }
            free++;
        }
        if (route.hitsSelf) // màn thiết kế sai, nhưng đừng để tàu đi xuyên qua chính nó
        {
            train.Bounce(path, pathCells, free);
            return;
        }

        // Không bị chắn: chạy ra ngoài bảng.
        // Ghi ở ô thứ k phía trước nằm ở điểm (độ dài + k) của đường,
        // đuôi rời ghi khi offset đạt (độ dài + k + 1).
        var flipAt = route.switchAt.Select(k => firstAhead + k + 1).ToList();
        train.Go(path, pathCells, new List<int>(route.switchIds), flipAt);
        moveLog.Add(train);
        checkPending = true;
        Sound("Go");
        Message = "";
    }

    // Đường đi đầy đủ: thân tàu (đuôi trước, đầu sau), các ô phía trước đầu tàu (có rẽ ở ghi),
    // rồi thêm (độ dài tàu + 1) điểm ngoài bảng để cả đuôi cũng ra hết.
    void BuildPath(Train train, LevelChecker.RouteResult route, out List<Vector2> path, out List<int> pathCells)
    {
        path = new List<Vector2>();
        pathCells = new List<int>();
        int[] cells = train.startCells;
        for (int i = cells.Length - 1; i >= 0; i--)
        {
            path.Add(CellToWorld(cells[i]));
            pathCells.Add(cells[i]);
        }
        foreach (int c in route.ahead)
        {
            path.Add(CellToWorld(c));
            pathCells.Add(c);
        }

        int row = route.exitRow, col = route.exitCol;
        float half = (Level.size - 1) / 2f;
        for (int i = 0; i <= cells.Length; i++)
        {
            path.Add(new Vector2(col - half, half - row));
            pathCells.Add(-1);
            row += LevelChecker.DirRow[route.exitDir];
            col += LevelChecker.DirCol[route.exitDir];
        }
    }

    // ---------- Ghi ----------

    // Gọi bởi Train khi đuôi tàu rời ghi: mũi tên lật 180 độ.
    public void FlipSwitch(int s)
    {
        switchDirs[s] = (switchDirs[s] + 2) % 4;
        switchFlipTime[s] = Time.time;
        Sound("Flip");
    }

    void AnimateSwitches()
    {
        for (int s = 0; s < switchDirs.Length; s++)
        {
            float q = Mathf.Clamp01((Time.time - switchFlipTime[s]) / FlipAnimTime);
            // Mũi tên quay nửa vòng từ hướng cũ sang hướng mới, khối ghi phồng lên một chút.
            float angle = DirAngle(switchDirs[s]) - 180f * (1f - q);
            switchArrows[s].rotation = Quaternion.Euler(0, 0, angle);
            float pop = 0.86f * (1f + 0.15f * Mathf.Sin(q * Mathf.PI));
            switchBlocks[s].localScale = new Vector3(pop, pop, 1f);
        }
    }

    static float DirAngle(int dir)
    {
        Vector2 v = DirToVector(dir);
        return Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
    }

    // ---------- Hoàn tác và hết nước đi ----------

    // Đưa tàu cho chạy gần nhất về chỗ cũ và lật lại những ghi nó đã lật.
    // Đồng hồ vẫn chạy tiếp, hoàn tác không trả lại thời gian.
    public void Undo()
    {
        if (!CanUndo) return;
        Train t = moveLog[moveLog.Count - 1];
        moveLog.RemoveAt(moveLog.Count - 1);
        foreach (int s in t.flipped) FlipSwitch(s);
        t.ResetToStart();
        checkPending = true;
        SetMessage("Đã hoàn tác", false, 1.2f);
    }

    // Không tàu nào đang chạy, còn tàu, mà tàu nào chạm vào cũng bị chắn: báo hết nước đi.
    void CheckStuck()
    {
        if (!checkPending || trains.Any(t => t.state == Train.State.Moving || t.state == Train.State.Bouncing)) return;
        checkPending = false;
        bool stuck = trains.Where(t => t.state == Train.State.Idle).All(IsBlocked);
        if (stuck) SetMessage(StuckMessage, true, 0f);
        else if (Message == StuckMessage) Message = "";
    }

    bool IsBlocked(Train train)
    {
        var route = LevelChecker.Route(Level, switchDirs, train.startCells);
        return route.hitsSelf || route.ahead.Any(c => trains.Any(o => o != train && o.Holds(c)));
    }

    void SetMessage(string text, bool bad, float seconds)
    {
        Message = text;
        MessageIsBad = bad;
        messageTimer = seconds;
    }

    // ---------- Đổi số ô ra vị trí và ngược lại ----------

    // Số ô = hàng * size + cột. Hàng 0 ở trên cùng nhưng trục y của Unity hướng lên,
    // nên y phải đảo dấu. Trừ nửa bảng để bảng nằm giữa màn hình.
    // Ví dụ size 7, ô 23: hàng 3, cột 2, ra vị trí (-1, 0).
    public Vector2 CellToWorld(int cell)
    {
        int row = cell / Level.size;
        int col = cell % Level.size;
        float half = (Level.size - 1) / 2f;
        return new Vector2(col - half, half - row);
    }

    // Ngược lại: từ vị trí chạm ra số ô. Trả về -1 nếu chạm ngoài bảng.
    public int WorldToCell(Vector2 pos)
    {
        float half = (Level.size - 1) / 2f;
        int col = Mathf.RoundToInt(pos.x + half);
        int row = Mathf.RoundToInt(half - pos.y);
        if (row < 0 || col < 0 || row >= Level.size || col >= Level.size) return -1;
        return row * Level.size + col;
    }

    // dir: 0 phải, 1 xuống, 2 trái, 3 lên. "Xuống" là y âm trong Unity.
    public static Vector2 DirToVector(int dir)
    {
        switch (dir)
        {
            case 0: return Vector2.right;
            case 1: return Vector2.down;
            case 2: return Vector2.left;
            default: return Vector2.up;
        }
    }

    // ---------- Kiểm tra dữ liệu, báo lỗi sớm nếu file màn viết sai ----------

    void CheckLevel()
    {
        int total = Level.size * Level.size;
        var used = new Dictionary<int, string>();

        for (int t = 0; t < Level.trains.Length; t++)
        {
            int[] cells = Level.trains[t].cells;
            if (cells == null || cells.Length < 2)
            {
                Debug.LogError($"Tàu {t} phải có ít nhất 2 ô (đầu và thân)");
                continue;
            }
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i] < 0 || cells[i] >= total) Debug.LogError($"Tàu {t}: ô {cells[i]} nằm ngoài bảng");
                if (used.TryGetValue(cells[i], out string who)) Debug.LogError($"Tàu {t}: ô {cells[i]} trùng với {who}");
                else used[cells[i]] = $"tàu {t}";

                // Hai ô liền nhau của một tàu phải kề nhau (không đi chéo, không nhảy cóc).
                if (i > 0 && (CellToWorld(cells[i]) - CellToWorld(cells[i - 1])).sqrMagnitude != 1f)
                    Debug.LogError($"Tàu {t}: ô {cells[i - 1]} và ô {cells[i]} không kề nhau");
            }
        }
        foreach (SwitchData s in Level.switches)
        {
            if (used.TryGetValue(s.cell, out string who)) Debug.LogError($"Ghi ở ô {s.cell} trùng với {who}");
            else used[s.cell] = "ghi";
        }
    }

    // ---------- Vẽ ----------

    void Draw()
    {
        if (root != null) Destroy(root.gameObject);
        trains.Clear();
        root = new GameObject("Level").transform;
        root.SetParent(transform, false);

        // Chấm xám ở giữa mỗi ô.
        var valley = MakeBlock("Valley", Vector2.zero, Vector2.one, Color.white, -3, root);
        valley.GetComponent<SpriteRenderer>().sprite = Art("Valley");
        scenery = valley.transform;
        var panel = MakeBlock("Panel", Vector2.zero, Vector2.one * Level.size * 1.10f, Color.white, -1, root);
        panel.GetComponent<SpriteRenderer>().sprite = Art("Panel");
        for (int c = 0; c < Level.size * Level.size; c++)
            MakeBlock("Tile " + c, CellToWorld(c), Vector2.one, Color.white, 0, root)
                .GetComponent<SpriteRenderer>().sprite = Art("Tile");

        // Ghi: khối vàng có mũi tên chỉ hướng rẽ.
        int n = Level.switches.Length;
        switchDirs = new int[n];
        switchArrows = new Transform[n];
        switchBlocks = new Transform[n];
        switchFlipTime = new float[n];
        for (int s = 0; s < n; s++)
        {
            SwitchData data = Level.switches[s];
            Vector2 pos = CellToWorld(data.cell);
            switchDirs[s] = data.dir;
            switchFlipTime[s] = -10f;
            switchBlocks[s] = MakeBlock("Switch " + data.cell, pos, new Vector2(0.86f, 0.86f), Color.white, 1, root).transform;
            switchBlocks[s].GetComponent<SpriteRenderer>().sprite = Art("Marker");
            switchArrows[s] = MakeArrow(root, pos, DirToVector(data.dir), 0.5f, SwitchArrowColor, 2);
        }

        // Tàu: mỗi tàu một GameObject có script Train, tự vẽ toa và tự chạy.
        for (int t = 0; t < Level.trains.Length; t++)
        {
            int[] cells = Level.trains[t].cells;
            if (cells == null || cells.Length < 2) continue;
            var go = new GameObject("Train " + t);
            go.transform.SetParent(root, false);
            Train train = go.AddComponent<Train>();
            train.Init(t, cells, this);
            trains.Add(train);
        }
    }

    static Sprite Square
    {
        get
        {
            if (square == null)
            {
                Texture2D tex = Texture2D.whiteTexture;
                square = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
            }
            return square;
        }
    }

    public static GameObject MakeBlock(string name, Vector2 pos, Vector2 size, Color color, int order, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Square;
        sr.color = color;
        sr.sortingOrder = order;
        return go;
    }

    // Mũi tên = một thanh ngang và hai thanh xiên ở mũi, xoay theo hướng dir.
    public static Transform MakeArrow(Transform parent, Vector2 center, Vector2 dir, float length, Color color, int order)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        var arrow = new GameObject("Arrow").transform;
        arrow.SetParent(parent, false);
        arrow.position = center;
        arrow.rotation = Quaternion.Euler(0, 0, angle);

        float thick = length * 0.2f;
        AddArrowPart(arrow, Vector2.zero, new Vector2(length, thick), 0f, color, order);
        float wing = length * 0.5f;
        Vector2 tip = new Vector2(length / 2f - wing * 0.3f, 0f);
        AddArrowPart(arrow, tip + new Vector2(0f, wing * 0.3f), new Vector2(wing, thick), -45f, color, order);
        AddArrowPart(arrow, tip - new Vector2(0f, wing * 0.3f), new Vector2(wing, thick), 45f, color, order);
        return arrow;
    }

    static void AddArrowPart(Transform arrow, Vector2 localPos, Vector2 size, float angle, Color color, int order)
    {
        var go = new GameObject("Part");
        go.transform.SetParent(arrow, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(0, 0, angle);
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Square;
        sr.color = color;
        sr.sortingOrder = order;
    }

    // Camera tự zoom cho vừa cả bảng, chừa chỗ trên dưới cho chữ và nút,
    // và vẫn vừa khi màn hình dọc (điện thoại).
    Transform scenery;
    void FitCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        cam.orthographic = true;

        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = BackgroundColor;
        // Same logical coordinates as GameUI. One cell occupies 510 / size points.
        float unitsPerPixel = Level.size / (510f * GameUI.Scale);
        cam.orthographicSize = Screen.height * .5f * unitsPerPixel;
        float y = -29f * Level.size / 510f;
        cam.transform.position = new Vector3(0, y, -10);
        scenery.position = new Vector3(0,y,0);
        float ratio = Art("Valley").bounds.size.y;
        scenery.localScale = Vector3.one * (Mathf.Max(Screen.width, Screen.height / ratio) * unitsPerPixel);
    }
}
