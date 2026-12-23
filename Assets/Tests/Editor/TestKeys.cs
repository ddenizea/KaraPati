using System.Collections.Generic;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace KaraPati.Tests
{
    /// <summary>
    /// Keeps the tests away from the player's save. Before a test presses Play it switches <see cref="Prefs"/> to other key
    /// names; the game then neither sees nor writes the real ones. They are switched back only when nothing plays any
    /// more, because the game saves once more while it closes. The switch lives in the editor's session, so after a crash
    /// it is simply gone and there is nothing to restore.
    /// </summary>
    [InitializeOnLoad]
    static class TestKeys
    {
        const string RunFlag = "KaraPati.TestRun", OffLater = "KaraPati.TestKeysOffLater", RealBefore = "KaraPati.RealBefore";
        static readonly string[] Names =
        {
            "karapati_save_v1", "karapati_save_v1_backup", "karapati_lang", "karapati_theme",
            "karapati_sound_mode", "karapati_music_on", "karapati_effects_on", "karapati_calm_motion",
            "karapati_vibration_on",
        };

        class Runs : ScriptableObject, ICallbacks
        {
            public void RunStarted(ITestAdaptor tests) => SessionState.SetBool(RunFlag, true);
            public void RunFinished(ITestResultAdaptor result)
            {
                SessionState.SetBool(RunFlag, false);
                if (Prefs.Testing) Off();
            }
            public void TestStarted(ITestAdaptor test) { }
            public void TestFinished(ITestResultAdaptor result) { }
        }

        static TestKeys()
        {
            TestRunnerApi.RegisterTestCallback(ScriptableObject.CreateInstance<Runs>());
            EditorApplication.playModeStateChanged += state =>
            {
                bool running = SessionState.GetBool(RunFlag, false);
                if (state == PlayModeStateChange.EnteredEditMode && Prefs.Testing && (!running || SessionState.GetBool(OffLater, false))) Off();
                // somebody presses Play after a test run that was broken off: that is the player's own game
                if (state == PlayModeStateChange.ExitingEditMode && Prefs.Testing && !running) Off();
            };
        }

        public static void On()
        {
            if (EditorApplication.isPlaying) throw new System.InvalidOperationException("The tests start from edit mode only.");
            SessionState.SetString(RealBefore, Real());
            SessionState.SetBool(OffLater, false);
            SessionState.SetBool(Prefs.TestFlag, true);
            Clear();
        }

        /// <summary>Back to the real names. While something still plays it waits for the end of play mode.</summary>
        static void Off()
        {
            if (EditorApplication.isPlaying) { SessionState.SetBool(OffLater, true); return; }
            Clear();
            SessionState.EraseBool(OffLater);
            SessionState.EraseBool(Prefs.TestFlag);
            // the language and the theme are still the ones of the tests in memory: load everything afresh
            if (!Application.isBatchMode) EditorApplication.delayCall += EditorUtility.RequestScriptReload;
        }

        static void Clear()
        {
            foreach (var n in Names) PlayerPrefs.DeleteKey(Prefs.TestPrefix + n);
            PlayerPrefs.Save();
        }

        /// <summary>True when the player's own values are exactly what they were before the test.</summary>
        public static bool RealUntouched => Real() == SessionState.GetString(RealBefore, "");

        // read straight from the PlayerPrefs under the real names; never written
        static string Real()
        {
            var all = new List<string>();
            foreach (var n in Names)
                all.Add(n + "=" + (PlayerPrefs.HasKey(n) ? PlayerPrefs.GetString(n, "") + "/" + PlayerPrefs.GetInt(n, -1) : "none"));
            return string.Join("\n", all);
        }
    }
}
