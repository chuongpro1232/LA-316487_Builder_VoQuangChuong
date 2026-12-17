using System.Collections.Generic;
using System.Text;

// Luật đường đi của tàu và công cụ kiểm tra màn.
// Board dùng Route() khi người chơi chạm, công cụ kiểm tra dùng Route() để thử mọi thứ tự,
// nên game và công cụ luôn chạy cùng một luật.
public static class LevelChecker
{
    // dir: 0 phải, 1 xuống, 2 trái, 3 lên. Đổi ra bước đi theo hàng và cột (hàng tăng là đi xuống).
    public static readonly int[] DirRow = { 0, 1, 0, -1 };
    public static readonly int[] DirCol = { 1, 0, -1, 0 };

    public class RouteResult
    {
        public List<int> ahead = new List<int>();     // các ô trên bảng mà đầu tàu sẽ đi qua, theo thứ tự
        public List<int> switchAt = new List<int>();  // vị trí trong ahead mà tàu đi qua ghi
        public List<int> switchIds = new List<int>(); // ghi nào (chỉ số trong level.switches)
        public int exitRow, exitCol, exitDir;         // ô đầu tiên ngoài bảng và hướng lúc ra
        public bool hitsSelf;                         // đường đâm vào thân chính nó (lỗi thiết kế màn)
        public List<string> warnings = new List<string>();
    }

    public static int FindSwitch(LevelData level, int cell)
    {
        for (int i = 0; i < level.switches.Length; i++)
            if (level.switches[i].cell == cell) return i;
        return -1;
    }

    // Đường đi của tàu nếu chạm vào nó lúc này, với hướng ghi hiện tại là switchDirs.
    // Đi thẳng theo hướng tàu, gặp ghi thì rẽ theo mũi tên, tới mép bảng thì dừng.
    // Hàm này không xét tàu khác, việc bị chắn do Board hoặc Analyze xét sau.
    public static RouteResult Route(LevelData level, int[] switchDirs, int[] cells)
    {
        var r = new RouteResult();
        int n = level.size;
        int row = cells[0] / n, col = cells[0] % n;
        int dRow = row - cells[1] / n, dCol = col - cells[1] % n;
        int dir = DirFromStep(dRow, dCol);

        while (true)
        {
            row += DirRow[dir];
            col += DirCol[dir];
            if (row < 0 || col < 0 || row >= n || col >= n) break;
            int c = row * n + col;
            if (System.Array.IndexOf(cells, c) >= 0) { r.hitsSelf = true; r.warnings.Add($"tàu đầu ô {cells[0]} đâm vào thân chính nó"); break; }
            if (r.ahead.Contains(c)) { r.hitsSelf = true; r.warnings.Add($"tàu đầu ô {cells[0]} đi vòng qua ô {c} hai lần"); break; }
            r.ahead.Add(c);

            int s = FindSwitch(level, c);
            if (s >= 0)
            {
                if (r.switchIds.Contains(s)) r.warnings.Add($"tàu đầu ô {cells[0]} đi qua ghi ô {c} hai lần");
                if ((dir - switchDirs[s]) % 2 == 0) r.warnings.Add($"tàu đầu ô {cells[0]} vào ghi ô {c} không vuông góc với mũi tên");
                r.switchAt.Add(r.ahead.Count - 1);
                r.switchIds.Add(s);
                dir = switchDirs[s];
            }
        }
        r.exitRow = row;
        r.exitCol = col;
        r.exitDir = dir;
        return r;
    }

    public static int DirFromStep(int dRow, int dCol)
    {
        for (int d = 0; d < 4; d++)
            if (DirRow[d] == dRow && DirCol[d] == dCol) return d;
        return 0;
    }

    // ================= Công cụ kiểm tra màn =================
    //
    // Trạng thái = tập tàu còn lại + hướng của từng ghi. Một nước đi = chạm một tàu thoát được.
    // Duyệt mọi trạng thái đi tới được, mỗi trạng thái chỉ tính một lần (lưu trong memo).
    // Giả sử người chơi chờ tàu trước chạy xong mới chạm tàu sau.

    public class Report
    {
        public bool solvable;
        public List<int> solution = new List<int>();  // một lời giải, chỉ số tàu đếm từ 0
        public double winningOrders;                  // số thứ tự chạm dẫn tới thắng
        public double randomWinRate;                  // xác suất thắng nếu mỗi lần chạm ngẫu nhiên một tàu thoát được
        public int deadEnds;                          // số trạng thái còn tàu mà không tàu nào thoát được
        public int statesVisited;
        public int firstMoves;                        // số tàu thoát được ngay lúc đầu
        public HashSet<string> warnings = new HashSet<string>();
    }

    class Ctx
    {
        public LevelData level;
        public bool flip;
        public Dictionary<long, (double orders, double rate)> memo = new Dictionary<long, (double, double)>();
        public Report report = new Report();
    }

    public static Report Analyze(LevelData level, bool flipSwitches = true)
    {
        var ctx = new Ctx { level = level, flip = flipSwitches };
        int all = (1 << level.trains.Length) - 1;
        int[] dirs = new int[level.switches.Length];
        for (int i = 0; i < dirs.Length; i++) dirs[i] = level.switches[i].dir;

        var result = Visit(ctx, all, dirs);
        Report rep = ctx.report;
        rep.winningOrders = result.orders;
        rep.randomWinRate = result.rate;
        rep.solvable = result.orders > 0;
        rep.statesVisited = ctx.memo.Count;
        rep.firstMoves = Moves(ctx, all, dirs).Count;
        if (rep.solvable) FindSolution(ctx, all, dirs, rep.solution);
        return rep;
    }

    // Các tàu thoát được ở trạng thái này, kèm đường đi để biết nó lật ghi nào.
    static List<(int train, RouteResult route)> Moves(Ctx ctx, int mask, int[] dirs)
    {
        var moves = new List<(int, RouteResult)>();
        var held = new HashSet<int>();
        for (int t = 0; t < ctx.level.trains.Length; t++)
            if ((mask & (1 << t)) != 0)
                foreach (int c in ctx.level.trains[t].cells) held.Add(c);

        for (int t = 0; t < ctx.level.trains.Length; t++)
        {
            if ((mask & (1 << t)) == 0) continue;
            RouteResult r = Route(ctx.level, dirs, ctx.level.trains[t].cells);
            foreach (string w in r.warnings) ctx.report.warnings.Add(w);
            if (r.hitsSelf) continue;
            bool blocked = false;
            foreach (int c in r.ahead) if (held.Contains(c)) { blocked = true; break; }
            if (!blocked) moves.Add((t, r));
        }
        return moves;
    }

    static int[] After(Ctx ctx, int[] dirs, RouteResult r)
    {
        int[] next = (int[])dirs.Clone();
        if (ctx.flip)
            foreach (int s in r.switchIds) next[s] = (next[s] + 2) % 4; // đuôi rời ghi thì mũi tên lật 180 độ
        return next;
    }

    static long Key(int mask, int[] dirs)
    {
        long k = mask;
        for (int i = 0; i < dirs.Length; i++) k |= (long)dirs[i] << (32 + 2 * i);
        return k;
    }

    static (double orders, double rate) Visit(Ctx ctx, int mask, int[] dirs)
    {
        if (mask == 0) return (1, 1);
        long key = Key(mask, dirs);
        if (ctx.memo.TryGetValue(key, out var known)) return known;

        var moves = Moves(ctx, mask, dirs);
        double orders = 0, rate = 0;
        if (moves.Count == 0) ctx.report.deadEnds++;
        foreach (var m in moves)
        {
            var sub = Visit(ctx, mask & ~(1 << m.train), After(ctx, dirs, m.route));
            orders += sub.orders;
            rate += sub.rate / moves.Count;
        }
        ctx.memo[key] = (orders, rate);
        return (orders, rate);
    }

    static void FindSolution(Ctx ctx, int mask, int[] dirs, List<int> solution)
    {
        while (mask != 0)
        {
            foreach (var m in Moves(ctx, mask, dirs))
            {
                int nextMask = mask & ~(1 << m.train);
                int[] nextDirs = After(ctx, dirs, m.route);
                if (Visit(ctx, nextMask, nextDirs).orders > 0)
                {
                    solution.Add(m.train);
                    mask = nextMask;
                    dirs = nextDirs;
                    break;
                }
            }
        }
    }

    // Báo cáo dạng chữ cho một màn.
    public static string Describe(string name, LevelData level)
    {
        Report r = Analyze(level);
        var sb = new StringBuilder();
        sb.AppendLine($"## {name}: bảng {level.size}x{level.size}, {level.trains.Length} tàu, {level.switches.Length} ghi, {level.time} giây");
        if (!r.solvable)
        {
            sb.AppendLine("- KHÔNG giải được!");
        }
        else
        {
            sb.AppendLine($"- Giải được. Một lời giải (chỉ số tàu): {string.Join(", ", r.solution)}");
            sb.AppendLine($"- Số thứ tự thắng: {r.winningOrders:0}");
            sb.AppendLine($"- Chạm ngẫu nhiên vào tàu thoát được: thắng {r.randomWinRate * 100:0.##}%");
        }
        sb.AppendLine($"- Tàu thoát được ngay lúc đầu: {r.firstMoves}");
        sb.AppendLine($"- Ngõ cụt (còn tàu mà hết nước đi): {r.deadEnds}");
        sb.AppendLine($"- Số trạng thái đã xét: {r.statesVisited}");
        if (level.switches.Length > 0)
        {
            Report noFlip = Analyze(level, false);
            sb.AppendLine($"- Nếu ghi không lật: {(noFlip.solvable ? $"thắng {noFlip.randomWinRate * 100:0.##}% khi chạm ngẫu nhiên" : "không giải được")}");
        }
        foreach (string w in r.warnings) sb.AppendLine($"- CẢNH BÁO: {w}");
        return sb.ToString();
    }
}
