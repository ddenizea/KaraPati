using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEngine;

namespace KaraPati.Tests
{
    /// <summary>Looks at the files of the project; nothing is played.</summary>
    public class ProjectTests
    {
        const string Scripts = "Assets/Scripts", Table = "Assets/Resources/Lang/strings.csv";

        static IEnumerable<string> Sources() =>
            Directory.GetFiles(Scripts, "*.cs", SearchOption.AllDirectories).Where(f => !f.Replace('\\', '/').Contains("/Editor/"));

        static string Unescape(string s) => Regex.Replace(s, @"\\(.)", m => m.Groups[1].Value == "n" ? "\n" : m.Groups[1].Value == "t" ? "\t" : m.Groups[1].Value);

        [Test]
        public void EveryTextHasEnglish()
        {
            var rows = (List<List<string>>)typeof(L).GetMethod("ParseCsv", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                .Invoke(null, new object[] { File.ReadAllText(Table) });
            CollectionAssert.AreEqual(new[] { "tr", "en" }, rows[0].Take(2));
            var english = new Dictionary<string, string>();
            var bad = new List<string>();
            static string Holes(string s) => string.Join(" ", Regex.Matches(s, @"\{\d+").Select(m => m.Value).Distinct().OrderBy(x => x));
            foreach (var r in rows.Skip(1).Where(r => r[0].Length > 0))
            {
                string key = Unescape(r[0]), en = r.Count > 1 ? r[1] : "";
                if (!english.TryAdd(key, en)) bad.Add("twice in the table: " + key);
                if (en.Trim().Length == 0) bad.Add("no English: " + key);
                else if (Holes(key) != Holes(en)) bad.Add("other {0} in English: " + key);
            }
            int used = 0;
            foreach (var file in Sources())
                foreach (Match m in Regex.Matches(File.ReadAllText(file), "\\bL\\.[TFN]\\(\\s*\"((?:[^\"\\\\\\n]|\\\\.)*)\""))
                {
                    used++;
                    string key = Unescape(m.Groups[1].Value);
                    if (key.Length > 0 && !english.ContainsKey(key)) bad.Add(Path.GetFileName(file) + ", not in the table: " + key);
                }
            Assert.Greater(used, 1000, "texts found in the code");
            Assert.IsEmpty(bad, string.Join("\n", bad));
        }

        /// <summary>
        /// The save is safe from the tests only as long as nothing goes round Prefs. One exception, on purpose: the save menu
        /// of the editor (back up, restore, delete) means the player's own save, so it uses the real names and has to
        /// refuse while something plays or the tests run.
        /// </summary>
        [Test]
        public void OnlyPrefsTouchesPlayerPrefs()
        {
            const string Menu = "KaraPatiSetup.cs";
            bool Uses(string code) => Regex.IsMatch(Regex.Replace(code, "//.*", ""), @"\bPlayerPrefs\s*\.");   // comments may name it
            var bad = Directory.GetFiles(Scripts, "*.cs", SearchOption.AllDirectories)
                .Where(f => Path.GetFileName(f) != "Prefs.cs" && Path.GetFileName(f) != Menu && Uses(File.ReadAllText(f))).ToArray();
            Assert.IsEmpty(bad, string.Join("\n", bad));

            var items = Regex.Split(File.ReadAllText(Scripts + "/Editor/" + Menu), @"(?=\[MenuItem\()").Where(Uses).ToArray();
            Assert.AreEqual(3, items.Length, "menu items that touch the save");
            foreach (var item in items)
            {
                int ask = item.IndexOf("if (SaveBusy()) return;", System.StringComparison.Ordinal);
                Assert.IsTrue(ask >= 0 && ask < item.IndexOf("PlayerPrefs.", System.StringComparison.Ordinal), "does not ask SaveBusy first: " + item.Split('\n')[0]);
            }
        }

        /// <summary>A key the tests do not know would not be cleared after them, and nobody would notice when they change the real one.</summary>
        [Test]
        public void TestsKnowEveryKey()
        {
            string known = File.ReadAllText("Assets/Tests/Editor/TestKeys.cs");
            var keys = Sources().SelectMany(f => Regex.Matches(File.ReadAllText(f), "\\w*Key = \"(karapati_\\w+)\"").Select(m => m.Groups[1].Value)).Distinct().ToArray();
            Assert.GreaterOrEqual(keys.Length, 8);
            Assert.IsEmpty(keys.Where(k => !known.Contains("\"" + k + "\"")).ToArray());
        }

        /// <summary>A big picture that Unity could not compress costs four to eight times the memory and makes the game that much
        /// bigger to download. It happens silently: with mipmaps on a picture whose sides are not powers of two.</summary>
        [Test]
        public void BigPicturesAreCompressed()
        {
            const long Most = 512 * 1024;
            var size = typeof(Editor).Assembly.GetType("UnityEditor.TextureUtil").GetMethod("GetStorageMemorySizeLong",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            var bad = new List<string>();
            int seen = 0;
            foreach (var path in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources" }).Select(AssetDatabase.GUIDToAssetPath).Distinct())
            {
                if (path.StartsWith("Assets/Resources/UI/") || path.StartsWith("Assets/Resources/Fonts/")) continue;
                seen++;
                var art = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                // on a computer nothing packs a picture whose sides are not multiples of 4; the phone is what counts
                if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android && (art.width % 4 != 0 || art.height % 4 != 0)) continue;
                long bytes = (long)size.Invoke(null, new object[] { art });
                if (bytes > Most && !UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsCompressedFormat(art.graphicsFormat))
                    bad.Add($"{path}: {art.width} x {art.height}, {art.format}, {bytes / 1048576f:0.0} MB");
            }
            Assert.Greater(seen, 500, "pictures found");
            Assert.IsEmpty(bad, string.Join("\n", bad));
        }

        /// <summary>"Not allowed" sounds the same everywhere: only Feel plays it (the mini games use the sound for a miss).</summary>
        [Test]
        public void OnlyFeelRefuses()
        {
            var own = new[] { "Feel.cs", "MouseHunt.cs", "PotionMemory.cs", "YarnToss.cs" };
            Assert.IsEmpty(Sources().Where(f => !own.Contains(Path.GetFileName(f)) && File.ReadAllText(f).Contains("Sfx.Play(\"error\"")).ToArray());
        }

        /// <summary>Compiles the scripts as for a build: the game is in there, the tests and their key names are not.</summary>
        [Test]
        public void NothingOfTheTestsInABuild()
        {
            string dir = "Temp/KaraPatiPlayerScripts";
            var target = EditorUserBuildSettings.activeBuildTarget;
            var result = PlayerBuildInterface.CompilePlayerScripts(
                new ScriptCompilationSettings { target = target, group = BuildPipeline.GetBuildTargetGroup(target) }, dir);
            CollectionAssert.Contains(result.assemblies, "Assembly-CSharp.dll");
            CollectionAssert.DoesNotContain(result.assemblies, "Assembly-CSharp-Editor.dll");
            foreach (var a in result.assemblies)
            {
                var bytes = File.ReadAllBytes(Path.Combine(dir, a));
                string names = Encoding.ASCII.GetString(bytes), texts = Encoding.Unicode.GetString(bytes) + Encoding.Unicode.GetString(bytes, 1, bytes.Length - 1);
                foreach (var word in new[] { "KaraPati.Tests", "nunit.framework", "TestPrefix" }) Assert.IsFalse(names.Contains(word), a + " has " + word);
                Assert.IsFalse(texts.Contains(Prefs.TestPrefix), a + " has the test keys");
                if (a == "Assembly-CSharp.dll") Assert.IsTrue(texts.Contains("karapati_save_v1"), "the search itself works");
            }
        }
    }
}
