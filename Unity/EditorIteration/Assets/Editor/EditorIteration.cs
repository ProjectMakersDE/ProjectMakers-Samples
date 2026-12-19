// Runs only in the standalone sample, via -executeMethod ProjectMakers.EditorIteration.Run.
using System;
using System.IO;
using System.Globalization;
using System.Diagnostics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ProjectMakers
{
    [InitializeOnLoad]
    public static class EditorIteration
    {
        const string Prefix = "PM.Iteration.";
        const string Target = "Assets/IterationInput.cs";
        const string Report = "iteration.csv";
        static long Now => Stopwatch.GetTimestamp();
        static int Get(string k) => SessionState.GetInt(Prefix + k, 0);
        static void Set(string k, int v) => SessionState.SetInt(Prefix + k, v);
        static void Stamp(string k) => SessionState.SetString(Prefix + k, Now.ToString(CultureInfo.InvariantCulture));
        static long At(string k) => long.Parse(SessionState.GetString(Prefix + k, "0"), CultureInfo.InvariantCulture);
        static double Ms(string a, string b) => (At(b) - At(a)) * 1000.0 / Stopwatch.Frequency;
        static string Source(int n) => "public static class IterationInput { public const int Revision = " + n + "; }";

        static EditorIteration()
        {
            if (!Application.isBatchMode) return;
            AssemblyReloadEvents.beforeAssemblyReload += () => { if (Get("phase") == 2) Stamp("before"); };
            AssemblyReloadEvents.afterAssemblyReload += () => {
                if (Get("phase") == 2) { Stamp("after"); Set("phase", 3); }
            };
            EditorApplication.playModeStateChanged += Play;
            EditorApplication.update += Tick;
        }

        public static void Run()
        {
            if (!Application.isBatchMode || !File.Exists(Target) || File.ReadAllText(Target).Trim() != Source(0)
                || File.Exists(Report) || Get("phase") != 0)
                throw new InvalidOperationException("Run in a fresh batch copy of EditorIteration.");
            EditorSettings.enterPlayModeOptionsEnabled = false;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            File.WriteAllText(Report, "iteration,warmup,edit_to_reload_start_ms,assembly_reload_ms,edit_to_update_ms,play_entry_ms\n");
            Debug.Log("PM runtime " + Application.unityVersion + " / " + typeof(object).Assembly.GetName().Name
                + " / " + System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription + " / " + SystemInfo.graphicsDeviceType);
            Set("phase", 1);
            Stamp("idle");
        }

        static void Play(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && Get("phase") == 4)
            {
                Stamp("entered");
                Set("phase", 5);
            }
            if (state == PlayModeStateChange.EnteredEditMode && Get("phase") == 6)
            {
                int n = Get("n");
                string row = string.Format(CultureInfo.InvariantCulture, "{0},{1},{2:F3},{3:F3},{4:F3},{5:F3}",
                    n, n <= 2 ? 1 : 0, Ms("edit","before"), Ms("before","after"),
                    Ms("edit","ready"), Ms("play","entered"));
                Debug.Log("PM sample " + row);
                File.AppendAllText(Report, row + "\n");
                Set("phase", n < 12 ? 1 : 7);
                Stamp("idle");
            }
        }

        static void Tick()
        {
            int phase = Get("phase");
            if (phase == 0) return;
            if ((Now - At("idle")) / Stopwatch.Frequency > 180) { Fail("Timeout in phase " + phase); return; }
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (phase == 1 && Now - At("idle") > Stopwatch.Frequency / 2)
            {
                int n = Get("n") + 1;
                if (File.ReadAllText(Target).Trim() != Source(n-1)) { Fail("Source changed"); return; }
                Set("n", n);
                Set("phase", 2);
                Debug.Log("PM edit " + n);
                Stamp("edit");
                File.WriteAllText(Target, Source(n) + "\n");
                AssetDatabase.ImportAsset(Target, ImportAssetOptions.ForceUpdate);
            }
            else if (phase == 3)
            {
                Stamp("ready");
                if (!(At("edit") < At("before") && At("before") < At("after")
                    && At("after") <= At("ready"))) { Fail("Incomplete event sequence"); return; }
                if ((int)typeof(IterationInput).GetField("Revision").GetRawConstantValue() != Get("n")) { Fail("Stale assembly"); return; }
                Set("phase", 4);
                Stamp("play");
                EditorApplication.EnterPlaymode();
            }
            else if (phase == 5)
            {
                Set("phase", 6);
                EditorApplication.ExitPlaymode();
            }
            else if (phase == 7)
            {
                Set("phase", 0);
                Debug.Log("PM complete");
                EditorApplication.Exit(0);
            }
        }

        static void Fail(string reason)
        {
            Set("phase", 0);
            Debug.LogError("PM failed: " + reason);
            EditorApplication.Exit(2);
        }
    }
}
