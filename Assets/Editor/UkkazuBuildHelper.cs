// Menu bantu di Unity Editor: Ukkazu > Siapkan Project Android / Build APK Tes.
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace UkkazuToddlAR.EditorTools
{
    public static class UkkazuBuildHelper
    {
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
                AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion =
                AndroidSdkVersions.AndroidApiLevelAuto;
            EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android, BuildTarget.Android);
            AssetDatabase.SaveAssets();
            Debug.Log("Ukkazu ToddlAR: project siap. Colok HP " +
                      "(USB debugging), lalu Ukkazu > Build APK Tes, " +
                      "atau File > Build And Run.");
            EditorUtility.DisplayDialog("Ukkazu ToddlAR",
                "Project siap untuk Android (landscape, min API 24).\n\n" +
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
