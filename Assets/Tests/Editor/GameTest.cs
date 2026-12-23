using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    /// <summary>
    /// The base of every test that plays the real game: presses Play with the test keys (see <see cref="TestKeys"/>), hands the
    /// test a running game and closes it again. A test body is written like a coroutine and started with Play(...).
    /// </summary>
    public abstract class GameTest
    {
        protected const string Scene = "Assets/Scenes/SampleScene.unity", OldSaves = "Assets/Tests/Editor/OldSaves/";
        const string SaveKey = "karapati_save_v1", BackupKey = "karapati_save_v1_backup";
        protected const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        protected const BindingFlags FS = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static;
        protected static readonly long Minute = TimeSpan.TicksPerMinute;

        protected static GameManager GM => GameManager.I;
        readonly List<string> bad = new List<string>();
        int checks;

        [UnitySetUp]
        public IEnumerator PressPlay()
        {
            bad.Clear();
            checks = 0;
            TestKeys.On();
            EditorSceneManager.OpenScene(Scene);
            LogAssert.ignoreFailingMessages = true;   // the editor's own messages; the game's are counted in Listen
            yield return new EnterPlayMode();
            Application.runInBackground = true;
            Application.logMessageReceived += Listen;
            Time.timeScale = 1f;
            Theme.Set(Theme.Id.Krem);
            Sfx.SetMusic(false);
            Sfx.SetEffects(false);
            L.SetLanguage("en");
            L.Missing.Clear();
            Finger.Plug();
        }

        [UnityTearDown]
        public IEnumerator PressStop()
        {
            Application.logMessageReceived -= Listen;
            Time.timeScale = 1f;
            Finger.Unplug();
            yield return new ExitPlayMode();
            Assert.IsTrue(TestKeys.RealUntouched, "the player's own save, language, theme or sound changed during a test");
        }

        void Listen(string text, string stack, LogType type)
        {
            if (type == LogType.Log || type == LogType.Warning) return;
            if (stack.Contains("KaraPati") || !stack.Contains("UnityEditor.")) bad.Add(type + ": " + text + "\n" + stack);
        }

        // ------------------------------------------------------------------ running a body, one frame at a time
        protected IEnumerator Play(IEnumerator body)
        {
            var stack = new Stack<IEnumerator>();
            stack.Push(body);
            while (stack.Count > 0)
            {
                var top = stack.Peek();
                if (!top.MoveNext()) { stack.Pop(); continue; }
                if (top.Current is IEnumerator inner) { stack.Push(inner); continue; }
                int frame = Time.frameCount;
                for (int i = 0; i < 1000 && Time.frameCount == frame; i++) yield return null;   // the editor ticks more often than the game
            }
            foreach (var m in L.Missing) bad.Add("no English for: " + m);
            TestContext.WriteLine(checks + " checks");
            if (bad.Count > 0) Assert.Fail(bad.Count + " of " + checks + " checks:\n" + string.Join("\n", bad));
        }

        /// <summary>Written down when it is wrong; the test goes on and fails at its end with the whole list.</summary>
        protected void Check(bool ok, string what)
        {
            checks++;
            if (!ok) bad.Add(what);
        }

        protected static IEnumerator Wait(float seconds)
        {
            float until = Time.time + seconds;
            do yield return null; while (Time.time < until);
        }

        // ------------------------------------------------------------------ looking into the game
        protected static T Get<T>(string field) => (T)typeof(GameManager).GetField(field, F).GetValue(GM);
        protected static void Set(string field, object value) => typeof(GameManager).GetField(field, F).SetValue(GM, value);
        protected static void Prop(string name, object value) => typeof(GameManager).GetProperty(name, F).SetValue(GM, value);
        protected static object Call(string method, params object[] args) => typeof(GameManager).GetMethod(method, F).Invoke(GM, args);
        protected static void Stat(string key, int value) => Call("SetStat", key, value);
        protected static void SetEnergy(int n) => typeof(Wallet).GetProperty("Energy", F).SetValue(Get<Wallet>("wallet"), n);
        protected static void SetStamps(int n) => typeof(Wallet).GetProperty("Stamps", F).SetValue(Get<Wallet>("wallet"), n);
        protected static HomeScreen Home => Get<HomeScreen>("home");
        protected static CounterCat Cat => GM.Orders.KaraPati;
        protected static bool DialogOpen => Get<GameObject>("dialogRoot").activeSelf;
        protected static string DialogText => Get<Text>("dialogText").text;
        protected static Button Button(Component inside, string name) => inside.GetComponentsInChildren<Button>().FirstOrDefault(b => b.name == name);
        protected static RectTransform Find(string name) => GM.GetComponentsInChildren<RectTransform>().FirstOrDefault(t => t.name == name);

        protected static void SetTasks(int n)
        {
            Prop("TasksDone", n);
            typeof(HomeScreen).GetField("shownDone", F).SetValue(Home, n);
            Home.ShowChapter(Story.CurrentChapter(n));
            Home.Refresh(false);
        }

        /// <summary>The question under a finished chapter on the home screen, or null.</summary>
        protected static RectTransform Secret => TaskList.Find("Secret") as RectTransform;
        protected static RectTransform TaskList => (RectTransform)typeof(HomeScreen).GetField("taskList", F).GetValue(Home);
        /// <summary>The big button under a finished chapter.</summary>
        protected static IEnumerator GoOn() => Finger.Tap(Finger.Middle((RectTransform)TaskList.Find("Next")));

        // the orders at the counter
        protected static OrderSave[] Orders => (OrderSave[])typeof(OrderPanel).GetField("orders", F).GetValue(GM.Orders);
        protected static object OnOrders(string method, params object[] args) =>
            typeof(OrderPanel).GetMethod(method, F | BindingFlags.Static).Invoke(GM.Orders, args);
        protected static OrderSave Order(string who, params (string chain, int level)[] things)
        {
            var o = new OrderSave { cust = who, ghost = who };
            foreach (var t in things) o.reqs.Add(new ReqSave { chain = t.chain, level = t.level });
            return o;
        }
        protected static void PutOrder(int slot, OrderSave o)
        {
            Orders[slot] = o;
            OnOrders("ReadSave", Orders.ToList());
            GM.Orders.Refresh();
        }

        // the table
        protected static int Things(string chain = null) => GM.Board.Cells(d => chain == null ? Chains.IsIngredient(d.chain) : d.chain == chain).Count;
        protected static void ClearTable()
        {
            foreach (var c in GM.Board.Cells(d => Chains.IsIngredient(d.chain) || Chains.IsPotion(d.chain)).ToArray()) GM.Board.Remove(c);
            GM.OnBoardChanged();
        }
        protected static void Add(string chain, int level, int own = 0) => GM.Board.Set(GM.Board.EmptyCells()[0], new ItemData(chain, level) { own = own });

        /// <summary>No kitten jumps in and carries things away in the middle of a test.</summary>
        protected static void NoKittens()
        {
            typeof(KittenChaos).GetField("spawnTimer", F).SetValue(GM.Cats, 9999f);
            foreach (var k in UnityEngine.Object.FindObjectsByType<KittenAgent>(FindObjectsInactive.Exclude))
                if (k.IsWild) typeof(KittenChaos).GetMethod("Remove", F).Invoke(GM.Cats, new object[] { k });
        }

        // ------------------------------------------------------------------ saves
        protected static SaveData Now()
        {
            Call("Save");
            return JsonUtility.FromJson<SaveData>(Prefs.GetString(SaveKey, ""));
        }

        protected static void SetStat(SaveData s, string key, int value)
        {
            int i = s.statKeys.IndexOf(key);
            if (i >= 0) { s.statVals[i] = value; return; }
            s.statKeys.Add(key);
            s.statVals.Add(value);
        }

        /// <summary>The running game is thrown away without saving (as if the phone had killed it) and starts from this save; null: a new game.</summary>
        protected static IEnumerator Start(string json)
        {
            if (GM) UnityEngine.Object.Destroy(GM.gameObject);
            yield return null;
            yield return null;
            if (json == null) Prefs.DeleteKey(SaveKey); else Prefs.SetString(SaveKey, json);
            Prefs.DeleteKey(BackupKey);
            new GameObject("KaraPati Game").AddComponent<GameManager>();
            yield return Wait(0.3f);
            Finger.Look();
        }

        /// <summary>Killed and started again from the last thing the game wrote.</summary>
        protected static IEnumerator Restart() => Start(Prefs.GetString(SaveKey, ""));

        /// <summary>Saved, changed (the clock, a counter...) and loaded again.</summary>
        protected static IEnumerator Reload(Action<SaveData> change = null)
        {
            var s = Now();
            change?.Invoke(s);
            s.lastDailyDay = DailyRewards.Today;   // the daily reward stays away
            yield return Start(JsonUtility.ToJson(s));
        }

        /// <summary>An old save as it was written then; only its festival is moved to today, or it would be over.</summary>
        protected static string OldSave(string name) =>
            Regex.Replace(File.ReadAllText(OldSaves + "old_" + name + ".json"), "\"eventStart\":[1-9]\\d*",
                "\"eventStart\":" + (DateTime.UtcNow.Ticks - TimeSpan.TicksPerHour));

        // ------------------------------------------------------------------ windows
        int answers;

        protected IEnumerator CloseDialogs()
        {
            for (int i = 0; i < 40 && DialogOpen; i++)
            {
                if (Get<object>("asking") != null) Call("Answer", answers++ % 2); else Call("CloseDialog");
                yield return Wait(0.05f);
            }
        }

        protected IEnumerator CloseAll()
        {
            foreach (var f in typeof(GameManager).GetFields(F))
            {
                if (!typeof(MonoBehaviour).IsAssignableFrom(f.FieldType) || !(f.GetValue(GM) is MonoBehaviour panel) || !panel) continue;
                var open = f.FieldType.GetProperty("IsOpen");
                if (open == null || !(bool)open.GetValue(panel)) continue;
                f.FieldType.GetMethod("Close", F, null, Type.EmptyTypes, null)?.Invoke(panel, null);
            }
            yield return Wait(0.5f);
            yield return CloseDialogs();
        }

        /// <summary>Until nobody talks any more.</summary>
        protected IEnumerator Settle()
        {
            float t0 = Time.realtimeSinceStartup;
            yield return Wait(0.2f);
            while ((GM.StoryTalking || DialogOpen) && Time.realtimeSinceStartup - t0 < 40f)
            {
                yield return CloseDialogs();
                yield return Wait(0.1f);
            }
            Check(!GM.StoryTalking, "the story does not stop talking at task " + GM.TasksDone);
        }

        protected IEnumerator Quiet()
        {
            yield return Settle();
            yield return CloseAll();
        }

        /// <summary>From an old save, until everything it has to say is said (the Night Basket comes a little later).</summary>
        protected IEnumerator StartOld(string name)
        {
            yield return Start(OldSave(name));
            yield return Quiet();
            yield return Wait(3f);
            yield return Quiet();
        }

        protected IEnumerator GoToTable()
        {
            GM.FirstTime("kp_tap");   // Kara Pati has already said that she can be tapped
            if (GM.Tut.Step != 0) GM.Tut.Step = Tutorial.Done;   // the old saves are from the middle of the guide
            if (!GM.OnBoard) GM.GoBoard();
            yield return Wait(1.2f);
            yield return CloseAll();
        }

        // ------------------------------------------------------------------ the numbers on paper
        static string[] paper;
        protected static string[] Paper => paper ??= File.ReadAllLines("Docs/DengeSayilari.md");

        /// <summary>The "Yeni" column of a rule in Docs/DengeSayilari.md.</summary>
        protected static string Rule(string name)
        {
            foreach (var line in Paper) if (line.StartsWith("| " + name + " |")) return line.Split('|')[3];
            throw new Exception("Docs/DengeSayilari.md has no rule \"" + name + "\"");
        }
        protected static int[] Numbers(string rule) => Regex.Matches(Rule(rule), @"\d+").Select(m => int.Parse(m.Value)).ToArray();
    }
}
