using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds the game for the browser. The method is public so it can also run from the command line
/// (Unity -batchmode -executeMethod ProjectBuilder.BuildWebGL).
/// </summary>
public static class ProjectBuilder
{
    // Outside the project folder (next to it), so the build never gets into git.
    private const string WebGLFolder = "../tilemap-webgl-build";

    /// <summary>Builds the game into ../tilemap-webgl-build, ready to zip and upload to itch.io.</summary>
    [MenuItem("Tools/Tilemap Level/Build WebGL")]
    public static void BuildWebGL()
    {
        // Gzip with the fallback loader works on itch.io, which doesn't send the compression headers.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        Directory.CreateDirectory(WebGLFolder);
        var options = new BuildPlayerOptions
        {
            scenes = new[] { LevelAssets.ScenePath },
            locationPathName = WebGLFolder,
            target = BuildTarget.WebGL,
        };
        BuildResult result = BuildPipeline.BuildPlayer(options).summary.result;
        Debug.Log("WebGL build: " + result);
    }
}
