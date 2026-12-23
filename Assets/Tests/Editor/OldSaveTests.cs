using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    /// <summary>Saves of the version before the new balance: nothing is lost, the seals are converted once, every button is there.</summary>
    public class OldSaveTests : GameTest
    {
        // the two starts ("intro": the first talk not over, "begun": just begun) and the number of tasks done
        static readonly string[] Names = { "intro", "begun", "0", "8", "20", "36", "48", "72", "96" };
        static readonly string[] Buttons =
        {
            "CaseFile", "Eye", "Settings", "FriendBook", "Achievements", "Daily", "Chapters", "UstaKedim", "GameRoom",
            "Album", "Tower", "Play", "Event", "Next",
        };

        static string Purse() => $"tasks {GM.TasksDone} gold {GM.Gold} seals {GM.Stamps} level {GM.Level} xp {GM.Xp}";

        [UnityTest, Timeout(300000)]
        public IEnumerator Loads([ValueSource(nameof(Names))] string name) => Play(LoadsBody(name));

        IEnumerator LoadsBody(string name)
        {
            string json = OldSave(name);
            var old = JsonUtility.FromJson<SaveData>(json);
            Check(old.econ == 0, "this is no old save any more");
            yield return Start(json);

            // the seals, before anything else can add some
            int want = name == "intro" ? old.stamps : Economy.Convert(old.stamps, old.tasksDone);
            if (name != "intro") Check(GM.Stamps == want && want >= old.stamps, $"seals {old.stamps} became {GM.Stamps}, not {want}");
            int first = GM.Stamps;
            Call("Save");
            yield return Restart();
            Check(GM.Stamps == first, $"converted a second time: {first} became {GM.Stamps}");
            yield return Restart();
            Check(GM.Stamps == first, $"converted a third time: {first} became {GM.Stamps}");

            yield return Quiet();
            yield return Wait(1.5f);
            yield return Quiet();
            Check(!GM.Ftue, "an old player gets the first hour again");
            Check(GM.TasksDone == old.tasksDone && GM.Gold >= old.gold && GM.Level >= old.level && GM.Pumpkins >= old.pumpkins, "lost: " + Purse());
            Check(GM.Board.Cells(d => true).Count >= old.cells.Count, $"things on the table {old.cells.Count} became {GM.Board.Cells(d => true).Count}");
            Check(GM.TowerFloorsOpen == Mathf.Max(1, old.towerFloors) && GM.Placed.Count == (old.placed?.Count ?? 0), "the tower changed");
            Check(GM.PotLit, "the pot is cold");

            Home.ShowChapter(Story.CurrentChapter(GM.TasksDone));
            yield return Wait(2.6f);
            yield return Settle();
            var shown = GM.Root.GetComponentsInChildren<Button>().Select(b => b.name).ToHashSet();
            foreach (var b in Buttons) Check(shown.Contains(b) || b == "Next" && GM.TasksDone >= 88, "no button " + b);

            string before = Purse();
            Call("Save");
            yield return Restart();
            Check(Purse() == before, "loaded again: " + before + " became " + Purse());
        }
    }
}
