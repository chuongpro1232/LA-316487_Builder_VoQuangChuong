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
        // Gzip kèm decompression fallback: itch.io không gửi header nén, trình duyệt tự giải nén.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = "Builds/WebGL",
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"Build WebGL: {report.summary.result}, {report.summary.totalSize / 1048576f:0.0} MB, {report.summary.totalErrors} lỗi");
        if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
