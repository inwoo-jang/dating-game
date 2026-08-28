using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DatingSim.EditorTools
{
    /// <summary>
    /// 커맨드라인 WebGL 빌드 진입점.
    ///   Unity -batchmode -quit -projectPath . -buildTarget WebGL \
    ///         -executeMethod DatingSim.EditorTools.CIBuild.BuildWebGL
    /// 에디터에서는 Tools ▸ DatingSim ▸ Build WebGL 로도 실행된다.
    /// </summary>
    public static class CIBuild
    {
        /// <summary>저장소 루트의 docs/ — GitHub Pages가 이 폴더를 그대로 서빙한다.</summary>
        const string OutputDir = "../docs";

        [MenuItem("Tools/DatingSim/Build WebGL")]
        public static void BuildWebGL()
        {
            try
            {
                ImportTmpEssentials();
                FontSetup.CreateOrLoad();
                EnsureScenes();                    // 이미 있으면 건드리지 않는다
                CharacterSpriteImporter.Import();  // 스프라이트 연결만 (파괴적이지 않음)
                ConfigurePlayer();

                string output = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), OutputDir));
                Directory.CreateDirectory(output);

                // Jekyll이 Unity 빌드 파일을 건드리지 않게 한다.
                File.WriteAllText(Path.Combine(output, ".nojekyll"), string.Empty);

                var options = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    locationPathName = output,
                    target = BuildTarget.WebGL,
                    targetGroup = BuildTargetGroup.WebGL,
                    options = BuildOptions.None
                };

                Debug.Log($"[CIBuild] 빌드 시작 — 씬 {options.scenes.Length}개 → {output}");
                var report = BuildPipeline.BuildPlayer(options);

                if (report.summary.result == BuildResult.Succeeded)
                {
                    Debug.Log($"[CIBuild] SUCCESS  size={report.summary.totalSize / (1024 * 1024)}MB  time={report.summary.totalTime}");
                    if (Application.isBatchMode) EditorApplication.Exit(0);
                }
                else
                {
                    Debug.LogError($"[CIBuild] FAILED  result={report.summary.result}  errors={report.summary.totalErrors}");
                    if (Application.isBatchMode) EditorApplication.Exit(1);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[CIBuild] EXCEPTION {e}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        /// <summary>
        /// 씬이 하나라도 없을 때만 스켈레톤을 생성한다.
        /// 이미 있으면 절대 덮어쓰지 않는다 — 에디터에서 손으로 다듬은 씬을
        /// 빌드 한 번에 날려버리면 안 되기 때문이다.
        /// 씬을 처음 상태로 되돌리고 싶으면 Tools ▸ DatingSim ▸ Build Project Skeleton 을 직접 쓴다.
        /// </summary>
        static void EnsureScenes()
        {
            string[] required = { "Boot", "Title", "Prologue", "Main", "Ending" };
            var missing = new List<string>();
            foreach (var name in required)
                if (!File.Exists($"Assets/Scenes/{name}.unity")) missing.Add(name);

            if (missing.Count == 0)
            {
                Debug.Log("[CIBuild] 씬이 모두 존재합니다. 기존 씬을 그대로 사용합니다.");
                RegisterScenesIfNeeded(required);
                return;
            }

            Debug.Log($"[CIBuild] 씬 없음({string.Join(", ", missing)}) → 스켈레톤 생성");
            ProjectSetup.BuildAll();
        }

        static void RegisterScenesIfNeeded(string[] required)
        {
            if (EditorBuildSettings.scenes.Length == required.Length) return;

            var list = new List<EditorBuildSettingsScene>();
            foreach (var name in required)
                list.Add(new EditorBuildSettingsScene($"Assets/Scenes/{name}.unity", true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        /// <summary>
        /// TMP 기본 리소스(TMP Settings, 셰이더, 기본 머티리얼)를 임포트한다.
        /// AssetDatabase.ImportPackage는 비동기라 같은 세션에서 결과를 쓸 수 없다.
        /// 동기 버전(internal)을 리플렉션으로 호출한다.
        /// </summary>
        static void ImportTmpEssentials()
        {
            const string settingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
            if (AssetDatabase.LoadAssetAtPath<TMPro.TMP_Settings>(settingsPath) != null)
            {
                Debug.Log("[CIBuild] TMP Essential Resources 이미 존재");
                return;
            }

            string package = FindEssentialsPackage();
            if (package == null)
                throw new Exception("TMP Essential Resources.unitypackage 를 찾지 못했습니다.");

            Debug.Log($"[CIBuild] TMP Essential Resources 동기 임포트: {package}");
            var immediate = typeof(AssetDatabase).GetMethod(
                "ImportPackageImmediately",
                BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);

            if (immediate == null)
                throw new Exception("AssetDatabase.ImportPackageImmediately 를 찾지 못했습니다.");

            immediate.Invoke(null, new object[] { package });
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            if (AssetDatabase.LoadAssetAtPath<TMPro.TMP_Settings>(settingsPath) == null)
                throw new Exception("TMP Settings 임포트에 실패했습니다.");

            Debug.Log("[CIBuild] TMP Essential Resources 임포트 완료");
        }

        static string FindEssentialsPackage()
        {
            string[] roots = { "Library/PackageCache", "Packages" };
            foreach (var root in roots)
            {
                if (!Directory.Exists(root)) continue;
                var hit = Directory.GetFiles(root, "TMP Essential Resources.unitypackage", SearchOption.AllDirectories)
                                   .FirstOrDefault();
                if (hit != null) return Path.GetFullPath(hit);
            }
            return null;
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "DatingSim";
            PlayerSettings.productName = "7일의 거리";

            // 모바일 세로 비율 캔버스
            PlayerSettings.defaultWebScreenWidth = 540;
            PlayerSettings.defaultWebScreenHeight = 960;
            PlayerSettings.runInBackground = true;

            // 정적 호스팅(Netlify / GitHub Pages)에서 헤더 설정 없이 동작하게 한다.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
            PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.WebGL, Il2CppCompilerConfiguration.Master);

            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.High);
        }
    }
}
