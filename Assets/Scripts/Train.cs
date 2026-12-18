using System.Collections.Generic;
using UnityEngine;

// Một tàu: biết mình đang ở đâu, tự vẽ và tự chạy.
// Board quyết định tàu được chạy hay phải dội lại, Train chỉ làm theo.
public class Train : MonoBehaviour
{
    public enum State { Idle, Bouncing, Moving, Gone }

    public State state = State.Idle;
    public int index;          // số thứ tự tàu trong file màn, đếm từ 0
    public int[] startCells;   // ô ban đầu, ô đầu tiên là ĐẦU tàu
    public int Length => startCells.Length;

    // Đường đi của tàu, viết từ ĐUÔI tới ĐẦU rồi đi tiếp ra ngoài bảng.
    // Toa thứ i (0 là đuôi) đứng ở điểm path[offset + i].
    // offset = 0 là tàu đứng yên. offset tăng dần thì cả tàu trượt tới như con rắn.
    List<Vector2> path = new List<Vector2>();
    List<int> pathCells = new List<int>();   // số ô ứng với từng điểm, -1 nếu ngoài bảng
    float offset;

    // Ghi trên đường: offset đạt flipAt[k] nghĩa là đuôi vừa rời ghi flipIds[k], lúc đó lật ghi.
    List<int> flipIds = new List<int>(), flipAt = new List<int>();
    public readonly List<int> flipped = new List<int>(); // các ghi tàu này đã lật, để hoàn tác

    // Dội lại: tàu nhích tới chỗ chắn rồi lùi về theo hình sin.
    float bounceTimer, bounceTime, bounceDistance;
    float flashTimer;  // > 0 thì tàu đang nháy đỏ vì chắn tàu khác

    Board board;
    // Viền nằm dưới cả thân và khớp nối để đường màu liền qua các góc.
    const float Width = .52f;
    const float Border = .08f;
    static readonly Color32 Ink = new Color32(21,44,66,255);
    static readonly string[] Paint = { "1467DF", "DA3736", "068554", "863AC8", "E66113", "008CA8", "D02B7E", "91502B", "4344AB", "699314" };
    Transform[] cars, links;
    SpriteRenderer[] carRenderers, linkRenderers;
    Color paint;

    public void Init(int trainIndex, int[] cells, Board owner)
    {
        index = trainIndex;
        startCells = cells;
        board = owner;
        int style = index % Paint.Length;
        ColorUtility.TryParseHtmlString("#" + Paint[style], out paint);
        cars = new Transform[Length];
        carRenderers = new SpriteRenderer[Length];
        links = new Transform[Length - 1];
        linkRenderers = new SpriteRenderer[Length - 1];
        for (int i = 0; i < Length; i++)
        {
            bool head = i == Length - 1;
            var car = Board.MakeBlock("Car " + i, Vector2.zero, Vector2.one, Color.white, head ? 6 : 5, transform);
            cars[i] = car.transform;
            carRenderers[i] = car.GetComponent<SpriteRenderer>();
            carRenderers[i].sprite = board.Art((head ? "Cab" : "Coach") + style);
            if (head)
            {
                cars[i].localScale = Vector3.one * .92f;
                continue;
            }
            var end = Board.MakeBlock("Rim", Vector2.zero, Vector2.one * (Width + Border), Ink, 3, cars[i]);
            end.GetComponent<SpriteRenderer>().sprite = board.Art("RoundEnd");
            cars[i].localScale = Vector3.one * Width;
            end.transform.localScale = Vector3.one * ((Width + Border) / Width);
            var link = Board.MakeBlock("Link " + i, Vector2.zero, Vector2.one, paint, 4, transform);
            links[i] = link.transform;
            linkRenderers[i] = link.GetComponent<SpriteRenderer>();
            Board.MakeBlock("Rim", Vector2.zero, new Vector2(1,(Width + Border) / Width), Ink, 3, links[i]);
        }
        ResetToStart();
    }

    public void ResetToStart()
    {
        // Lúc đứng yên, đường đi chỉ gồm các ô của chính tàu (đuôi trước, đầu sau).
        path = new List<Vector2>();
        pathCells = new List<int>();
        for (int i = Length - 1; i >= 0; i--)
        {
            path.Add(board.CellToWorld(startCells[i]));
            pathCells.Add(startCells[i]);
        }
        offset = 0f;
        flipIds.Clear();
        flipAt.Clear();
        flipped.Clear();
        flashTimer = 0f;
        state = State.Idle;
        gameObject.SetActive(true);
        Place();
    }

    // ---------- Lệnh từ Board ----------

    // Đường trống: chạy ra khỏi bảng. newPath và newCells đã gồm cả đoạn ngoài bảng.
    public void Go(List<Vector2> newPath, List<int> newCells, List<int> switchIds, List<int> switchFlipAt)
    {
        path = newPath;
        pathCells = newCells;
        flipIds = switchIds;
        flipAt = switchFlipAt;
        flipped.Clear();
        offset = 0f;
        state = State.Moving;
    }

    // Bị chắn: freeCells là số ô trống trước chỗ chắn. Tàu nhích tới đó rồi dội lại.
    public void Bounce(List<Vector2> newPath, List<int> newCells, int freeCells)
    {
        path = newPath;
        pathCells = newCells;
        bounceDistance = freeCells + 0.2f;      // nhích qua chỗ trống và chạm nhẹ vào vật chắn
        bounceTime = 0.2f + 0.06f * freeCells;  // đi xa thì dội lâu hơn một chút
        bounceTimer = 0f;
        state = State.Bouncing;
    }

    public void Flash() => flashTimer = 0.45f;

    // Tàu có đang giữ ô này không? Tàu khác cần ô bị giữ thì không đi được.
    // Tàu đang chạy giữ mọi ô trên đường của nó, ô nào đuôi đã đi qua thì nhả ra.
    public bool Holds(int cell)
    {
        if (state == State.Gone) return false;
        if (state != State.Moving) return System.Array.IndexOf(startCells, cell) >= 0;
        int i = pathCells.IndexOf(cell);
        return i >= 0 && offset < i + 1;
    }

    // ---------- Chạy mỗi khung hình ----------

    void Update()
    {
        if (board.State != Board.GameState.Playing) return;
        if (state == State.Idle && flashTimer <= 0) return;
        float dt = Time.deltaTime;

        if (state == State.Moving)
        {
            offset += Board.CellsPerSecond * dt;

            // Đuôi rời ghi thì lật ghi đó.
            for (int k = 0; k < flipIds.Count; k++)
            {
                if (offset >= flipAt[k] && flipped.Count == k)
                {
                    flipped.Add(flipIds[k]);
                    board.FlipSwitch(flipIds[k]);
                }
            }

            // Đầu tàu tới điểm cuối của đường (đã ở ngoài bảng) thì tàu biến mất.
            if (offset >= path.Count - Length)
            {
                state = State.Gone;
                gameObject.SetActive(false);
                return;
            }
        }
        else if (state == State.Bouncing)
        {
            bounceTimer += dt;
            if (bounceTimer >= bounceTime)
            {
                offset = 0f;
                state = State.Idle;
            }
            else
            {
                // sin đi từ 0 lên 1 rồi về 0: tàu tiến tới rồi lùi về chỗ cũ.
                offset = Mathf.Sin(Mathf.PI * bounceTimer / bounceTime) * bounceDistance;
            }
        }

        if (flashTimer > 0f) flashTimer -= dt;
        Place();
    }

    // Vị trí ở khoảng cách u trên đường, u có thể lẻ (ví dụ 2.5 là giữa điểm 2 và 3).
    Vector2 PointAt(float u)
    {
        int i = Mathf.Clamp(Mathf.FloorToInt(u), 0, path.Count - 2);
        return Vector2.Lerp(path[i], path[i + 1], u - i);
    }

    // Đặt các toa, khớp nối và mũi tên theo offset hiện tại.
    void Place()
    {
        bool red = flashTimer > 0f;
        for (int i = 0; i < Length; i++)
        {
            cars[i].position = PointAt(offset + i);
            int j = Mathf.Clamp(Mathf.CeilToInt(offset + i - .0001f), 1, path.Count - 1);
            Vector2 dir = path[j] - path[j-1];
            cars[i].rotation = Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
            Color c = Color.white;
            carRenderers[i].color = red ? Color.Lerp(c, Color.red, 0.6f) : c;
        }

        // Khớp nối nằm giữa hai toa, xoay theo hướng nối hai toa.
        for (int i = 0; i < Length - 1; i++)
        {
            Vector2 a = cars[i].position, b = cars[i + 1].position;
            Vector2 d = b - a;
            linkRenderers[i].color = red ? Color.Lerp(paint, Color.red, .6f) : paint;
            links[i].position = (a + b) / 2f;
            links[i].rotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            links[i].localScale = new Vector3(d.magnitude, Width, 1f);
        }

        // Mũi tên ở đầu tàu chỉ theo đoạn đường mà đầu tàu đang đi.
    }
}
