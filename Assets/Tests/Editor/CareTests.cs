using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace KaraPati.Tests
{
    /// <summary>What comes with time (the Night Basket, the bowls, the tower's guests): never twice, not even with a moved clock.</summary>
    public class CareTests : GameTest
    {
        [UnityTest, Timeout(300000)]
        public IEnumerator NightBasket() => Play(NightBody());

        static void Closed(SaveData s, double minutes, int tasks = 40)
        {
            s.tasksDone = tasks;
            s.stamp = DateTime.UtcNow.Ticks - (long)(minutes * Minute);
            s.nightAt = 0;
            s.cells.RemoveAll(c => Chains.IsIngredient(c.chain));
        }

        IEnumerator NightBody()
        {
            yield return StartOld("36");
            int each = Economy.NightMinutes, most = Economy.NightMax, from = Economy.NightFromTask;
            ClearTable();
            foreach (var (minutes, things) in new[] { (each - 1.0, 0), (each + 1.0, 1), (each * 2 + 5.0, 2), (each * most + 5.0, most), (6000.0, most), (-120.0, 0) })
            {
                yield return Reload(s => Closed(s, minutes));
                Check(Things() == things, $"closed for {minutes} minutes: {Things()} things, not {things}");
                Check(GM.Board.Cells(d => Chains.IsIngredient(d.chain) && d.level != Economy.NightLevel).Count == 0, "a thing of another level");
            }
            yield return Reload(s => Closed(s, 600, from - 1));
            Check(Things() == 0, "comes before the end of chapter 4");
            yield return Reload(s => Closed(s, 600, from));
            Check(Things() == most, "does not come after chapter 4");

            // the same save loaded twice: the phone killed the game before it could save
            var old = Now();
            Closed(old, 600);
            string json = JsonUtility.ToJson(old);
            yield return Start(json);
            yield return Start(json);
            Check(Things() == most, "loaded twice: " + Things());
            yield return Reload();
            yield return Reload();
            Check(Things() == most, "saved and loaded three times: " + Things());

            // the clock ten hours ahead, back, and ahead again
            yield return Reload(s => Closed(s, 600));
            yield return Reload(s => { s.stamp += 600 * Minute; s.nightAt += 600 * Minute; });
            Check(Things() == most, "clock back: " + Things());
            yield return Reload(s => { s.stamp -= 600 * Minute; s.nightAt = DateTime.UtcNow.Ticks + 5 * Minute; });
            Check(Things() == most, "the same hours a second time: " + Things());
            yield return Reload(s => { Closed(s, 600); s.nightAt = DateTime.UtcNow.Ticks + TimeSpan.FromDays(20).Ticks; });
            Check(Things() == most, "the clock was weeks ahead once and nothing comes any more");

            // a full table keeps some free places
            ClearTable();
            foreach (var c in GM.Board.EmptyCells().Skip(Economy.NightFreeCells + 3).ToArray()) GM.Board.Set(c, new ItemData(Chains.Ot, 1));
            int before = Things();
            yield return Reload(s => { s.stamp -= 600 * Minute; s.nightAt = 0; });
            Check(GM.Board.EmptyCells().Count == Economy.NightFreeCells && Things() == before + 3, $"full table: {before} things became {Things()}");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator Bowls() => Play(BowlsBody());

        IEnumerator BowlsBody()
        {
            yield return StartOld("36");
            yield return Reload(s => { SetStat(s, "bowl_day", 0); SetStat(s, "bowl_n", 0); });
            yield return Quiet();
            long dry = DateTime.UtcNow.Ticks - TimeSpan.FromHours(48).Ticks;
            int today = DailyRewards.Today, gift = Economy.BowlEnergy;
            void Empty(bool food, bool water)
            {
                if (food) Set("lastFed", dry);
                if (water) Set("lastWatered", dry);
            }
            SetEnergy(10);
            Empty(true, true);
            GM.FillFood();
            Check(GM.Energy == 10, "one bowl gives energy");
            yield return Reload();   // closed between the two bowls
            GM.FillWater();
            Check(GM.Energy == 10 + gift, "both bowls: energy " + GM.Energy);
            GM.FillFood();
            GM.FillWater();
            Empty(true, false);
            GM.FillFood();
            Empty(false, true);
            GM.FillWater();
            Check(GM.Energy == 10 + gift, "full bowls or only one empty bowl: energy " + GM.Energy);
            for (int k = 2; k <= Economy.BowlsPerDay + 1; k++)
            {
                Empty(true, true);
                GM.FillWater();
                GM.FillFood();
            }
            int most = 10 + gift * Economy.BowlsPerDay;
            Check(GM.Energy == most, $"more often than allowed: energy {GM.Energy}, not {most}");

            IEnumerator Again(int day, int want, string what)
            {
                yield return Reload(s => { s.lastFed = s.lastWatered = dry; SetStat(s, "bowl_day", day); });
                int e = GM.Energy;
                GM.FillFood();
                GM.FillWater();
                Check(GM.Energy == e + want, $"{what}: energy {e} became {GM.Energy}");
            }
            yield return Again(today, 0, "loaded again");
            yield return Again(today, 0, "loaded twice");
            yield return Again(today + 1, 0, "clock a day back");
            yield return Again(today - 1, gift, "the next day");
            yield return Reload(s => s.lastFed = s.lastWatered = DateTime.UtcNow.Ticks + TimeSpan.FromDays(30).Ticks);
            Check(GM.FoodLevel <= 0f && GM.WaterLevel <= 0f, "filled with the clock a month ahead: full for a month");

            // with the finger, in the tower
            yield return Quiet();
            GM.GoTower();
            yield return Wait(1.5f);
            yield return CloseAll();
            GM.TowerUI.ScrollToFloor(0, true);
            Stat("bowl_n", 0);
            Empty(true, true);
            GM.TowerUI.Refresh();
            yield return Wait(0.5f);
            yield return Finger.Tap(Finger.Middle(Find("Food")));
            yield return Wait(1f);
            yield return Finger.Tap(Finger.Middle(Find("Water")));
            yield return Wait(1f);
            Check(GM.FoodLevel > 0.95f && GM.WaterLevel > 0.95f, $"tapped: food {GM.FoodLevel}, water {GM.WaterLevel}");
        }

        /// <summary>One room, one guest: with only the first floor open the others wait until the present is taken and the player comes back.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TowerGuests() => Play(GuestsBody());

        static string[] Guests => UnityEngine.Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Exclude)
            .Where(t => t.name.StartsWith("Friend_")).Select(t => t.name).OrderBy(n => n).ToArray();

        IEnumerator OpenTower()
        {
            if (GM.OnTower) { GM.LeaveTower(); yield return Wait(1f); }
            yield return CloseAll();
            GM.GoTower();
            yield return Wait(1.5f);
            yield return CloseDialogs();
            GM.TowerUI.ScrollToFloor(0, true);
            yield return Wait(0.3f);
        }

        IEnumerator GuestsBody()
        {
            yield return StartOld("36");
            yield return Reload(s => { s.towerFloors = 1; s.friendGifts?.Clear(); });
            yield return Quiet();
            var friends = Customers.All.Where(c => c.id != Customers.NightOwl).Take(3).ToArray();
            foreach (var c in friends) { GM.AddFriendship(c.id, 999); yield return CloseDialogs(); }
            var today = GM.BestFriendsToday(TowerFriends.MaxVisitors);
            Check(today.Count == TowerFriends.MaxVisitors, today.Count + " best friends");

            var seen = new System.Collections.Generic.HashSet<string>();
            for (int k = 0; k < today.Count; k++)
            {
                yield return OpenTower();
                Check(Guests.Length == 1, "in one room: " + string.Join(" ", Guests));
                if (Guests.Length != 1) yield break;
                string who = Guests[0].Substring("Friend_".Length);
                Check(seen.Add(who), who + " comes twice");
                GM.TakeFriendGift(Customers.Get(who));
                GM.TowerUI.Refresh();
                yield return Wait(0.2f);
                Check(Guests.Length == 1 && Guests[0] == "Friend_" + who, "the guest leaves at once");
                yield return CloseDialogs();
            }
            Set("towerFloors", 3);
            yield return OpenTower();
            Check(Guests.Length == today.Count, "three floors, guests: " + string.Join(" ", Guests));
        }
    }
}
