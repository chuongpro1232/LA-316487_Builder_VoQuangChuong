using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Menu Tools > Build WebGL: build ra thư mục Builds/WebGL, sẵn để nén zip đưa lên itch.io.
// Chạy được cả từ dòng lệnh: Unity.exe -batchmode -quit -projectPath <project> -executeMethod WebGLBuilder.Build
public static class WebGLBuilder
{
    [MenuItem("Tools/Build WebGL")]
    public static void Build()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            Debug.LogError("Cần cài WebGL Build Support và mở lại Unity trước khi build.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }
        // Gzip kèm decompression fallback: itch.io không gửi header nén, trình duyệt tự giải nén.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        PlayerSettings.WebGL.template = "PROJECT:GaNang";
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = "Builds/WebGL",
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"Build WebGL: {report.summary.result}, {report.summary.totalSize / 1048576f:0.0} MB, {report.summary.totalErrors} lỗi");
        if (report.summary.result != BuildResult.Succeeded || report.summary.totalErrors > 0 ||
            !System.IO.File.Exists(System.IO.Path.Combine(options.locationPathName, "index.html")))
        {
            Debug.LogError("Bản WebGL chưa sẵn sàng. Kiểm tra lỗi build và file index.html.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
