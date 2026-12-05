using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace StoryBranch.EditorTools
{
    public sealed class BackgroundTextureImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            bool isCharacter = assetPath.StartsWith("Assets/Resources/StoryCharacters/", StringComparison.Ordinal);
            if (!isCharacter && !assetPath.StartsWith("Assets/Resources/StoryBackgrounds/", StringComparison.Ordinal)) return;
            var importer = (TextureImporter)assetImporter;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 2048;
            if (isCharacter)
            {
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
            }
        }
    }

    public static class BackgroundPreviewBuild
    {
        public static void BuildWindows()
        {
            var textures = Resources.LoadAll<Texture2D>("StoryBackgrounds");
            if (textures.Length != 34 || textures.Any(t => t.width != 1920 || t.height != 1080))
                throw new InvalidOperationException("Expected 34 background textures at 1920 × 1080.");

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/StoryBranch.unity" },
                locationPathName = "Builds/BackgroundPreview/StoryBranch.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            Debug.Log($"[Background preview] {report.summary.result}, {report.summary.totalErrors} errors.");
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
