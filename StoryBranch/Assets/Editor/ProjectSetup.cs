using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace StoryBranch.EditorTools
{
    /// <summary>Prepara el proyecto: recursos esenciales de TextMesh Pro y escena principal en Build Settings.
    /// Uso en batch: -executeMethod StoryBranch.EditorTools.ProjectSetup.Run</summary>
    public static class ProjectSetup
    {
        const string ScenePath = "Assets/Scenes/StoryBranch.unity";

        [MenuItem("StoryBranch/Preparar proyecto")]
        public static void Run()
        {
            PlayerSettings.companyName = "ULaSalle-DV";
            PlayerSettings.productName = "StoryBranch";
            ImportTmpEssentials();
            CreateMainScene();
            AssetDatabase.SaveAssets();
            Debug.Log("[StoryBranch] Proyecto preparado.");
        }

        static void ImportTmpEssentials()
        {
            if (Directory.Exists("Assets/TextMesh Pro")) return;
            var package = Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", SearchOption.AllDirectories)
                .FirstOrDefault();
            if (package == null)
            {
                Debug.LogError("[StoryBranch] No se encontró TMP Essential Resources.unitypackage. Usa Window ▸ TextMeshPro ▸ Import TMP Essential Resources.");
                return;
            }
#pragma warning disable CS0618 // la API nueva no está documentada en 6000.6; esta sigue funcionando
            AssetDatabase.ImportPackage(package, false);
#pragma warning restore CS0618
            AssetDatabase.Refresh();
            Debug.Log($"[StoryBranch] Importado {package}");
        }

        static void CreateMainScene()
        {
            if (!File.Exists(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                var cam = Camera.main;
                if (cam != null)
                {
                    cam.clearFlags = CameraClearFlags.SolidColor;
                    cam.backgroundColor = new Color(0.06f, 0.07f, 0.09f);
                }
                new GameObject("StoryBranchApp").AddComponent<StoryBranchApp>();
                Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            var scenes = EditorBuildSettings.scenes.ToList();
            if (!scenes.Exists(s => s.path == ScenePath))
            {
                scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
        }
    }
}
