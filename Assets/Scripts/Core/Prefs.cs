using UnityEngine;

namespace KaraPati
{
    /// <summary>
    /// The only door to the PlayerPrefs: the save, the language, the sound switches and the theme all go through here.
    /// While the tests of the editor run, every key gets another name, so a test cannot read, change or delete the
    /// player's own save, not even when it crashes half-way. A built game does not have this second name at all.
    /// </summary>
    public static class Prefs
    {
#if UNITY_EDITOR
        /// <summary>Set by the tests before they press Play. It lives in the editor's session: gone when the editor closes or crashes.</summary>
        public const string TestFlag = "KaraPati.TestKeys";
        public const string TestPrefix = "karapati_TEST_";
        public static bool Testing => UnityEditor.SessionState.GetBool(TestFlag, false);
        static string Key(string key) => Testing ? TestPrefix + key : key;
#else
        static string Key(string key) => key;
#endif

        public static string GetString(string key, string none) => PlayerPrefs.GetString(Key(key), none);
        public static int GetInt(string key, int none) => PlayerPrefs.GetInt(Key(key), none);
        public static void SetString(string key, string value) => PlayerPrefs.SetString(Key(key), value);
        public static void SetInt(string key, int value) => PlayerPrefs.SetInt(Key(key), value);
        public static void DeleteKey(string key) => PlayerPrefs.DeleteKey(Key(key));
        public static void Save() => PlayerPrefs.Save();
    }
}
