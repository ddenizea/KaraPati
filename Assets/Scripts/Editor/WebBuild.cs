using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace KaraPati.EditorTools
{
    /// <summary>
    /// A web build for trying the game in a phone browser (iPhone without a Mac); not a store build. Files are not
    /// compressed here, because browsers refuse Brotli over plain http; Tools/serve-web.js compresses them on the way.
    /// Build it from a copy of the project: switching the platform imports every picture again.
    /// Batchmode: <c>-buildTarget WebGL -executeMethod KaraPati.EditorTools.WebBuild.Build</c>.
    /// </summary>
    public static class WebBuild
    {
        private const string CodeOptimization = "CodeOptimization";
        private const string Output = "Builds/Web";
        private const string Scene = "Assets/Scenes/SampleScene.unity";

        [MenuItem("KaraPati/Web Sürümü Oluştur (telefon tarayıcısı)")]
        public static void Build()
        {
            WebGLCompressionFormat compression = PlayerSettings.WebGL.compressionFormat;
            string template = PlayerSettings.WebGL.template;
            bool runInBackground = PlayerSettings.runInBackground;
            string codeSize = EditorUserBuildSettings.GetPlatformSettings("WebGL", CodeOptimization);
            WebGLTextureSubtarget textures = EditorUserBuildSettings.webGLBuildSubtarget;
            bool succeeded = false;
            Directory.CreateDirectory(Output);

            try
            {
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
                PlayerSettings.WebGL.template = "PROJECT:KaraPati";
                PlayerSettings.runInBackground = false;
                // ASTC: phones read it directly, while the default (DXT, for computers) they would unpack in software
                // on every start.
                EditorUserBuildSettings.webGLBuildSubtarget = WebGLTextureSubtarget.ASTC;
                // A smaller program downloads and starts faster.
                EditorUserBuildSettings.SetPlatformSettings("WebGL", CodeOptimization, "disksize");

                BuildSummary summary = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { Scene },
                    locationPathName = Output,
                    target = BuildTarget.WebGL,
                    targetGroup = BuildTargetGroup.WebGL,
                    options = BuildOptions.None
                }).summary;

                Debug.Log($"[WebBuild] {summary.result}: {Output}, {summary.totalErrors} errors, {summary.totalWarnings} warnings, " +
                    $"{summary.totalTime:mm\\:ss}");
                succeeded = summary.result == BuildResult.Succeeded;
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = compression;
                PlayerSettings.WebGL.template = template;
                PlayerSettings.runInBackground = runInBackground;
                EditorUserBuildSettings.SetPlatformSettings("WebGL", CodeOptimization, codeSize);
                EditorUserBuildSettings.webGLBuildSubtarget = textures;
                AssetDatabase.SaveAssets();
            }

            if (Application.isBatchMode)
            {
                EditorApplication.Exit(succeeded ? 0 : 1);
            }
        }
    }
}
