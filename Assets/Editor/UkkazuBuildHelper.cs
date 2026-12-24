// Menu bantu di Unity Editor: Ukkazu > Siapkan Project Android / Build APK Tes.
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UkkazuToddlAR.EditorTools
{
    [InitializeOnLoad]
    public static class UkkazuBuildHelper
    {
        const string MainScenePath = "Assets/Scenes/Main.unity";
        const string SessionKey = "UkkazuToddlAR.MainSceneOpened";

        static UkkazuBuildHelper()
        {
            // Project ini bootstrap dari kode di scene Main. Tanpa ini
            // Unity membuka scene "Untitled" bawaan dan dialog
            // "Scene(s) Have Been Modified" muncul terus saat build
            // walau tidak ada yang diubah. Sekali per sesi editor,
            // buka Main.unity menggantikan Untitled kosong.
            EditorApplication.delayCall += EnsureMainSceneOpen;
        }

        static void EnsureMainSceneOpen()
        {
            if (SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            Scene active = SceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(active.path)) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath)
                    == null) return;
            EditorSceneManager.OpenScene(MainScenePath,
                OpenSceneMode.Single);
        }

        static void EnsureBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };
        }

        [MenuItem("Ukkazu/Siapkan Project Android")]
        public static void Prepare()
        {
            PlayerSettings.companyName = "Ukkazu Studio";
            PlayerSettings.productName = "Ukkazu ToddlAR";
            PlayerSettings.SetApplicationIdentifier(
                NamedBuildTarget.Android, "id.ukkazu.toddlar");
            PlayerSettings.defaultInterfaceOrientation =
                UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.minSdkVersion =
                AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion =
                AndroidSdkVersions.AndroidApiLevelAuto;
            EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android, BuildTarget.Android);
            EnsureBuildScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("Ukkazu ToddlAR: project siap. Colok HP " +
                      "(USB debugging), lalu Ukkazu > Build APK Tes, " +
                      "atau File > Build And Run.");
            EditorUtility.DisplayDialog("Ukkazu ToddlAR",
                "Project siap untuk Android (landscape, min API 26 (Android 8.0+)).\n\n" +
                "Berikutnya: colok HP dengan USB debugging, lalu " +
                "Ukkazu > Build APK Tes, atau File > Build And Run.",
                "OK");
        }

        [MenuItem("Ukkazu/Build APK Tes")]
        public static void BuildApk()
        {
            Prepare();
            string path = EditorUtility.SaveFilePanel(
                "Simpan APK Ukkazu ToddlAR", "", "UkkazuToddlAR", "apk");
            if (string.IsNullOrEmpty(path)) return;
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
                EditorUtility.DisplayDialog("Build berhasil",
                    "APK jadi di:\n" + path +
                    "\n\nKirim ke HP dan install untuk tes.", "OK");
            else
                EditorUtility.DisplayDialog("Build gagal",
                    "Lihat Console untuk error-nya, kirim screenshot ke Muse.",
                    "OK");
        }
    }
}
#endif
