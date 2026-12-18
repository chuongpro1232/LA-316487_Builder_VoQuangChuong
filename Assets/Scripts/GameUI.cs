using System.Collections.Generic;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    Board board;
    GUIStyle label;
    Font font;
    readonly Dictionary<string, Texture2D> art = new();
    static readonly Color Ink = new Color32(50,43,32,255);
    static readonly Color Paper = new Color32(255,247,218,255);
    static readonly Color Gold = new Color32(255,205,103,255);
    static readonly Color Green = new Color32(18,95,84,255);
    static readonly Color Red = new Color32(169,49,32,255);
    public static float Scale => Mathf.Min(Screen.width / 600f, Screen.height / 900f);

    void Awake()
    {
        board = GetComponent<Board>();
        font = Resources.Load<Font>("Nunito");
        foreach (var t in Resources.LoadAll<Texture2D>("Station")) art[t.name] = t;
    }

    public static bool IsOverUI(Vector2 pos)
    {
        float y = (Screen.height * .5f - pos.y) / Scale + 450;
        return y < 140 || y > 702;
    }

    void Text(Rect area,string value,int size,Color color)
    {
        label.fontSize = size;
        label.normal.textColor = color;
        GUI.Label(area,value,label);
    }

    // The art moves with the caption. The hit area stays fixed during a press.
    bool Button(Rect hit,string icon,string caption,Color ink,int shift=0,bool enabled=true,int size=25)
    {
        var e = Event.current;
        bool hover = enabled && hit.Contains(e.mousePosition);
        var visual = hit;
        if (hover) visual.y += GUIUtility.hotControl == 0 ? -2 : 3;
        GUI.DrawTexture(visual,art[icon]);
        if (caption.Length > 0)
        {
            visual.x += shift;
            visual.y -= 3;
            Text(visual,caption,size,ink);
        }
        if (!enabled || !GUI.Button(hit,GUIContent.none,GUIStyle.none)) return false;
        board.Sound("Click");
        return true;
    }

    void OnGUI()
    {
        if (!board || board.Level == null) return;
        label ??= new GUIStyle { font = font, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        var old = GUI.matrix;
        float s = Scale;
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-600*s)/2,(Screen.height-900*s)/2,0),
            Quaternion.identity, new Vector3(s,s,1));
        DrawGame();
        GUI.matrix = old;
    }

    void DrawGame()
    {
        int level = board.levelIndex;
        bool won = board.State == Board.GameState.Won;
        bool lost = board.State == Board.GameState.Lost;
        GUI.DrawTexture(new Rect(20,10,560,122),art["Sign"]);
        Text(new Rect(122,24,165,42),"GA NẮNG",32,Gold);
        Text(new Rect(120,65,168,31),$"Màn {level+1}   ·   {board.TrainsLeft} tàu",21,Paper);
        int seconds = Mathf.CeilToInt(board.TimeLeft);
        Color clock = seconds <= 10 ? new Color32(255,143,110,255) : Paper;
        Text(new Rect(350,32,116,58),$"{seconds/60:00}:{seconds%60:00}",36,clock);
        if (seconds > 0) GUI.DrawTexture(new Rect(56,103,488*board.TimeLeft/board.Level.time,6),
            Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,seconds<=10 ? clock : Gold,0,3);
        if (Button(new Rect(483,32,60,62),board.Muted ? "Silent":"Sound","",Ink)) board.ToggleSound();

        GUI.DrawTexture(new Rect(20,710,560,182),art["Station"]);
        string hint = board.Level.switches.Length > 0 ? "Ghi vàng lật khi đuôi tàu đi qua." :
            "Chọn tàu có đường trống phía trước.";
        if (level == 0) hint = "Chạm vào tàu để đưa tất cả ra khỏi ga.";
        string msg = board.State == Board.GameState.Ready || string.IsNullOrEmpty(board.Message) ? hint : board.Message;
        if (lost) msg = "Chơi lại để bắt đầu chuyến mới.";
        if (won) msg = board.HasNextLevel ? "Đường đã thông. Sẵn sàng đến ga tiếp!" : "Bạn đã hoàn thành hành trình!";
        if (!lost && board.MessageIsBad) msg = "Hết nước đi. Hoàn tác để thử lại.";
        Text(new Rect(60,726,480,44),msg,21,board.MessageIsBad ? Red : Ink);
        if (Button(new Rect(42,776,252,62),board.CanUndo ? "Undo" : "Disabled","Hoàn tác",
            board.CanUndo ? Paper : new Color32(197,211,200,255),22,board.CanUndo)) board.Undo();
        if (Button(new Rect(306,776,252,62),"Replay","Chơi lại",Ink,21)) { board.Restart(); return; }
        int n = board.LevelCount;
        float step = 550f/n;
        float width = Mathf.Min(52,step-2);
        for (int i=0;i<n;i++)
        {
            string icon = level == i ? "Current" : board.Best(i)>0 ? "Done" : "Stop";
            Rect stop = new Rect(25+(i+.5f)*step-width/2,855-width/2,width,width);
            if (Button(stop,icon,(i+1).ToString(),icon=="Done" ? Paper : Ink,0,true,(int)(width*.46f)))
            { board.LoadLevel(i); return; }
        }
        if (!won && !lost) return;
        GUI.DrawTexture(new Rect(38,158,524,524),Texture2D.whiteTexture,
            ScaleMode.StretchToFill,true,0,new Color32(11,30,32,162),0,16);
        GUI.DrawTexture(new Rect(73,270,454,278),art["Ticket"]);
        GUI.DrawTexture(new Rect(234,245,132,76),art[won ? "Win" : "Lost"]);
        Text(new Rect(97,320,406,55),lost ? "Hết giờ!" : board.HasNextLevel ? "Đã rời ga!" : "Đến ga cuối!",37,lost ? Red : Green);
        Text(new Rect(96,372,408,54),lost ? "Thử mở đường cho tàu khác trước nhé." :
            $"{board.Elapsed:0.0} giây    ·    Kỷ lục {board.Best(level):0.0} giây",22,Ink);
        if (Button(new Rect(174,448,252,62),"Next",lost ? "Thử lại" : board.HasNextLevel ? "Màn tiếp" : "Về màn đầu",Ink,-18))
            board.LoadLevel(lost ? level : board.HasNextLevel ? level+1 : 0);
    }
}
