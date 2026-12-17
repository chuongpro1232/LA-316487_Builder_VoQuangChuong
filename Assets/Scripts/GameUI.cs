using System.Collections.Generic;
using UnityEngine;

// Chữ và nút trên màn hình, vẽ bằng OnGUI cho gọn: không cần Canvas, prefab hay font riêng.
// GameUI chỉ đọc trạng thái từ Board và gọi lệnh của Board, không giữ luật chơi.
[RequireComponent(typeof(Board))]
public class GameUI : MonoBehaviour
{
    Board board;
    GUIStyle label, big, message, button;
    static readonly List<Rect> buttonRects = new List<Rect>(); // để Board biết cú chạm có rơi vào nút không

    static readonly Color TextColor = new Color(0.07f, 0.07f, 0.07f);
    static readonly Color SubColor = new Color(0.33f, 0.33f, 0.33f);
    static readonly Color BadColor = new Color(0.69f, 0f, 0.13f);
    static readonly Color GoodColor = new Color(0.09f, 0.42f, 0.17f);

    void Awake() => board = GetComponent<Board>();

    // Vị trí chạm tính theo pixel màn hình, gốc ở dưới trái (cách Input System dùng).
    public static bool IsOverUI(Vector2 screenPos)
    {
        Vector2 gui = new Vector2(screenPos.x, Screen.height - screenPos.y); // OnGUI có gốc ở trên trái
        foreach (Rect r in buttonRects) if (r.Contains(gui)) return true;
        return false;
    }

    void MakeStyles(float s)
    {
        label = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(22 * s), alignment = TextAnchor.MiddleLeft };
        label.normal.textColor = SubColor;
        big = new GUIStyle(label) { fontSize = Mathf.RoundToInt(32 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight };
        big.normal.textColor = TextColor;
        message = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
        button = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(22 * s) };
    }

    void OnGUI()
    {
        if (board == null || board.Level == null) return;
        buttonRects.Clear();

        // Cỡ chữ theo chiều cao màn hình, khung chữ không rộng quá 560 điểm để giống bản web.
        float s = Mathf.Clamp(Screen.height / 800f, 0.6f, 2f);
        MakeStyles(s);
        float w = Mathf.Min(Screen.width - 20f * s, 560f * s);
        float x = (Screen.width - w) / 2f;
        float lineH = 44f * s;

        // Hàng trên: màn mấy, còn bao nhiêu tàu, đồng hồ.
        float y = 10f * s;
        GUI.Label(new Rect(x, y, w, lineH), $"Màn {board.levelIndex + 1}/{board.LevelCount}   ·   Còn {board.TrainsLeft} tàu", label);
        big.normal.textColor = board.State == Board.GameState.Lost ? BadColor : TextColor;
        GUI.Label(new Rect(x, y, w, lineH), $"{Mathf.CeilToInt(board.TimeLeft)} giây", big);

        // Thông báo ngay dưới bảng.
        float bottom = Screen.height - 10f * s;
        float buttonH = 48f * s;
        float msgY = bottom - buttonH * 2f - 10f * s - lineH * 1.4f;
        bool won = board.State == Board.GameState.Won;
        message.normal.textColor = board.MessageIsBad ? BadColor : won ? GoodColor : SubColor;
        GUI.Label(new Rect(x, msgY, w, lineH * 1.4f), board.Message, message);

        // Hàng nút: Hoàn tác, Chơi lại, Màn tiếp (khi thắng và còn màn).
        float gap = 8f * s;
        float by = bottom - buttonH * 2f - gap;
        int count = won && board.HasNextLevel ? 3 : 2;
        float bw = (w - gap * (count - 1)) / count;
        GUI.enabled = board.CanUndo;
        if (Button(new Rect(x, by, bw, buttonH), "Hoàn tác")) board.Undo();
        GUI.enabled = true;
        if (Button(new Rect(x + bw + gap, by, bw, buttonH), "Chơi lại")) board.Restart();
        if (count == 3 && Button(new Rect(x + 2 * (bw + gap), by, bw, buttonH), "Màn tiếp ▶")) board.NextLevel();

        // Hàng chọn màn: nhảy thẳng tới màn bất kỳ (tiện cho người chấm thử màn 4 và 5).
        float ly = by + buttonH + gap;
        int n = board.LevelCount;
        float lw = (w - gap * (n - 1)) / n;
        for (int i = 0; i < n; i++)
        {
            string text = i == board.levelIndex ? $"[{i + 1}]" : $"{i + 1}";
            if (Button(new Rect(x + i * (lw + gap), ly, lw, buttonH), text)) board.LoadLevel(i);
        }
    }

    bool Button(Rect r, string text)
    {
        buttonRects.Add(r);
        return GUI.Button(r, text, button);
    }
}
