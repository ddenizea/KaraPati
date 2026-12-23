using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    /// <summary>The home screen after the last chapter: two things that are left to do, and where they lead.</summary>
    public class AfterStoryTests : GameTest
    {
        /// <summary>The rows as they are now; the thrown away ones live until the end of the frame.</summary>
        static RectTransform[] Rows => Enumerable.Range(0, TaskList.childCount).Select(i => (RectTransform)TaskList.GetChild(i)).Where(r => r.name == "Row").ToArray();
        static string Say(int row) => row < Rows.Length ? Rows[row].Find("Title").GetComponent<Text>().text : "nothing";

        static IEnumerator Again()
        {
            Home.Refresh(false);
            yield return null;
            yield return null;
        }

        IEnumerator TapGo(int row)
        {
            yield return Finger.Tap(Finger.Middle((RectTransform)Rows[row].Find("Go")));
            yield return Wait(0.6f);
        }

        static void Points(CustomerDef c, int n)
        {
            var friends = Get<List<int>>("friends");
            while (friends.Count < Customers.All.Length) friends.Add(0);
            friends[Customers.IndexOf(c.id)] = n;
        }

        static void Full() { foreach (var c in Customers.All) Points(c, c.PointsFor(c.MaxStage)); }

        [UnityTest, Timeout(300000)]
        public IEnumerator TwoGoals() => Play(GoalsBody());

        IEnumerator GoalsBody()
        {
            yield return StartOld("96");
            GM.Tut.Step = Tutorial.Done;
            Home.Refresh(false);
            yield return Wait(1.5f);
            yield return CloseAll();
            yield return Quiet();
            Home.ShowChapter(Story.Chapters.Length - 1);
            yield return Again();
            Check(Say(0) == L.T("Hikâye tamamlandı!\nDükkân artık senin.") && Rows.Length == 3, "first row: " + Say(0) + ", rows " + Rows.Length);

            // the nearest friend, and to its page in the book
            Full();
            var frog = Customers.Get("kurbaga");
            var boo = Customers.Get("boo");
            var owl = Customers.Get(Customers.NightOwl);
            Points(boo, boo.PointsFor(boo.MaxStage) - 3);
            Points(frog, frog.PointsFor(frog.MaxStage) - 2);
            Points(owl, owl.PointsFor(owl.MaxStage) - 1);
            Set("towerFloors", 3);
            Stat("wish_chain", 1);
            Stat("wish_units", 40);
            Stat("wish_cust", 1);
            yield return Again();
            yield return CloseAll();   // a new page in the book is announced
            int need = frog.steps[frog.MaxStage - 1];
            Check(Say(1) == L.F("{0} ile dostluk: {1}/{2}", frog.name, need - 2, need), "nearest friend: " + Say(1));
            yield return TapGo(1);
            Check(Get<FriendBookPanel>("friendBook").IsOpen && Find("Detail"), "the book does not open at the page");
            yield return CloseAll();

            // the first unfinished job: a wish, the Master, the tower, the album
            Check(Say(2) == L.F("Büyük Dilek: {0}/{1}", 40, 128), "wish: " + Say(2));
            yield return TapGo(2);
            Check(Get<WishPanel>("wishPanel").IsOpen, "the wish does not open");
            Stat("wish_units", 41);
            yield return CloseAll();
            Check(Say(2) == L.F("Büyük Dilek: {0}/{1}", 41, 128), "after the wish's window: " + Say(2));
            Stat("wish_chain", 0);
            Prop("UstaXp", UstaLevels.XpFor(3));
            yield return Again();
            Check(Say(2) == L.F("Usta Kedi: {0}. seviye", 3), "Master: " + Say(2));
            Prop("UstaXp", UstaLevels.XpFor(UstaLevels.Max));
            yield return Again();
            Check(Say(2) == L.F("Kule: {0}. kat {1} altın", 4, 2000), "tower: " + Say(2));
            yield return TapGo(2);
            var open = ((Button[])typeof(TowerScreen).GetField("unlockBtns", F).GetValue(GM.TowerUI))[3];
            Finger.Look();
            float y = Finger.Middle((RectTransform)open.transform).y;
            Check(GM.OnTower && open.isActiveAndEnabled && y > Finger.Height * 0.2f && y < Finger.Height * 0.8f, "the fourth floor's button is not in sight: " + y);
            Set("towerFloors", Tower.Floors);
            GM.LeaveTower();
            yield return Wait(1f);
            yield return CloseAll();
            var stickers = Get<HashSet<string>>("stickers");
            stickers.Remove("r4");
            yield return Again();
            Check(Say(2) == L.F("Albüm: {0}/{1}", stickers.Count, 25), "album: " + Say(2));
            yield return TapGo(2);
            Check(Get<AlbumPanel>("album").IsOpen, "the album does not open");
            yield return CloseAll();

            // only the Countess of the night is left; then one goal alone; then nothing
            Full();
            Points(owl, owl.PointsFor(owl.MaxStage) - 1);
            yield return Again();
            Check(GM.Level < owl.unlockLevel || Say(1).Contains(owl.name), "the last friend: " + Say(1));
            Full();
            yield return Again();
            Check(Rows.Length == 2 && Say(1) == L.F("Albüm: {0}/{1}", stickers.Count, 25), "one goal: " + Say(1));
            foreach (var s in Stickers.Sets) { foreach (var id in s.ids) stickers.Add(id); Get<HashSet<string>>("claimedSets").Add(s.id); }
            Get<HashSet<string>>("claimedSets").Add(Stickers.GrandId);
            yield return Again();
            Check(Rows.Length == 2 && Say(1) == L.T("Bütün işler bitti. Kara Pati kucağında uyumak istiyor."), "all done: " + Say(1));

            // the picture of the two old friends, and back
            if (GM.ReunionSeen)
            {
                yield return TapGo(0);
                Check((int)typeof(HomeScreen).GetField("view", F).GetValue(Home) == Story.ReunionChapter, "no postcard");
            }
            else Check(false, "the reunion was not shown");
        }

        /// <summary>The longest names and numbers stay inside their rows, in both languages.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TextsFit() => Play(FitBody());

        IEnumerator FitBody()
        {
            foreach (var lang in new[] { "tr", "en" })
            {
                L.SetLanguage(lang);
                yield return StartOld("96");
                Home.ShowChapter(Story.Chapters.Length - 1);
                foreach (var c in Customers.All.Where(c => c.unlockLevel <= GM.Level))
                {
                    Full();
                    Points(c, c.PointsFor(c.MaxStage) - 1);
                    yield return Again();
                    for (int i = 0; i < Rows.Length; i++)
                    {
                        var t = Rows[i].Find("Title").GetComponent<Text>();
                        Check(t.preferredHeight <= t.rectTransform.rect.height + 0.5f, lang + " cut off: " + t.text);
                    }
                    Check(Say(1).Contains(c.name), lang + ": " + Say(1) + " instead of " + c.name);
                }
            }
        }
    }
}
