using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Menu Tools > Kiểm tra màn: chạy LevelChecker trên mọi file trong Resources/Levels,
// in kết quả ra Console và ghi vào LevelReport.md ở thư mục gốc của project.
public static class LevelCheckerMenu
{
    [MenuItem("Tools/Kiểm tra màn")]
    public static void CheckAllLevels()
    {
        var files = Resources.LoadAll<TextAsset>("Levels").OrderBy(f => f.name).ToArray();
        var sb = new StringBuilder("# Báo cáo kiểm tra màn\n\n");
        foreach (TextAsset file in files)
        {
            LevelData level = JsonUtility.FromJson<LevelData>(file.text);
            string text = LevelChecker.Describe(file.name, level);
            Debug.Log(text);
            sb.AppendLine(text);
        }
        string path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "LevelReport.md");
        File.WriteAllText(path, sb.ToString());
        Debug.Log("Đã ghi " + path);
    }
}
