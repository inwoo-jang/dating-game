using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DatingSim.EditorTools
{
    /// <summary>
    /// 메뉴: Tools ▸ DatingSim ▸ Build Android APK
    ///
    /// 카톡·에어드롭으로 파일만 보내면 설치되는 APK를 만든다.
    /// 스토어 업로드용 AAB가 아니라, 지인 테스트용 단일 APK다.
    ///
    /// 사전 준비 (한 번만):
    ///   Unity Hub ▸ 설치 ▸ 6000.5.10f1 ▸ 톱니바퀴 ▸ 모듈 추가
    ///     → Android Build Support
    ///     → OpenJDK
    ///     → Android SDK &amp; NDK Tools
    ///   셋 다 체크해야 한다. 용량은 약 8GB.
    /// </summary>
    public static class AndroidBuild
    {
        const string OutputDir = "../dist";
        const string PackageName = "com.inwoojang.datingsim";

        [MenuItem("Tools/DatingSim/Build Android APK")]
        public static void BuildApk()
        {
            if (!IsAndroidModuleInstalled())
            {
                const string message =
                    "Android Build Support 모듈이 설치되어 있지 않습니다.\n\n" +
                    "Unity Hub ▸ 설치 ▸ 6000.5.10f1 ▸ 톱니바퀴 ▸ 모듈 추가에서\n" +
                    "  · Android Build Support\n" +
                    "  · OpenJDK\n" +
                    "  · Android SDK & NDK Tools\n" +
                    "세 가지를 모두 체크해 설치한 뒤 다시 시도하세요. (약 8GB)";

                if (Application.isBatchMode) Debug.LogError("[AndroidBuild] " + message);
                else EditorUtility.DisplayDialog("Android 모듈 필요", message, "확인");
                return;
            }

            try
            {
                ConfigureAndroidPlayer();

                string dir = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), OutputDir));
                Directory.CreateDirectory(dir);
                string apk = Path.Combine(dir, $"7일의거리-{PlayerSettings.bundleVersion}.apk");

                var options = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    locationPathName = apk,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.None
                };

                Debug.Log($"[AndroidBuild] 빌드 시작 → {apk}");
                var report = BuildPipeline.BuildPlayer(options);

                if (report.summary.result == BuildResult.Succeeded)
                {
                    Debug.Log($"[AndroidBuild] SUCCESS  {apk}  " +
                              $"{report.summary.totalSize / (1024 * 1024)}MB  {report.summary.totalTime}");
                    if (!Application.isBatchMode) EditorUtility.RevealInFinder(apk);
                    else EditorApplication.Exit(0);
                }
                else
                {
                    Debug.LogError($"[AndroidBuild] FAILED  {report.summary.result}  errors={report.summary.totalErrors}");
                    if (Application.isBatchMode) EditorApplication.Exit(1);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[AndroidBuild] EXCEPTION {e}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        static bool IsAndroidModuleInstalled() =>
            BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android);

        static void ConfigureAndroidPlayer()
        {
            var android = NamedBuildTarget.Android;

            PlayerSettings.companyName = "DatingSim";
            PlayerSettings.productName = "7일의 거리";
            PlayerSettings.SetApplicationIdentifier(android, PackageName);

            // 세로 고정. 이 게임은 가로로 볼 이유가 없다.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            // ARM64는 IL2CPP가 필수다. 요즘 안드로이드 폰은 전부 ARM64.
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;   // Android 8.0 (Unity 6 최소)
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            // 스토어용 AAB가 아니라 그냥 파일로 보낼 APK.
            EditorUserBuildSettings.buildAppBundle = false;

            // 키스토어를 지정하지 않으면 Unity가 디버그 키로 서명한다.
            // 지인에게 파일로 보내 설치하는 용도로는 이걸로 충분하다.
            // (구글 플레이에 올리려면 그때 정식 키스토어가 필요하다)
            PlayerSettings.Android.useCustomKeystore = false;

            PlayerSettings.SetManagedStrippingLevel(android, ManagedStrippingLevel.Medium);

            if (string.IsNullOrEmpty(PlayerSettings.bundleVersion) || PlayerSettings.bundleVersion == "0.1")
                PlayerSettings.bundleVersion = "0.1";
            PlayerSettings.Android.bundleVersionCode = Mathf.Max(1, PlayerSettings.Android.bundleVersionCode + 1);
        }
    }
}
