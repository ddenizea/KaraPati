using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace KaraPati.Tests
{
    /// <summary>Every number of Docs/DengeSayilari.md against the game. Whoever changes one has to change both.</summary>
    public class BalanceTests : GameTest
    {
        static int[] OldCost => (int[])typeof(Economy).GetField("oldCost", FS).GetValue(null);
        static int Seals(string who, params (string, int)[] things) => (int)OnOrders("StampReward", Order(who, things));

        [Test]
        public void TaskPrices()
        {
            var rows = Paper.Select(l => Regex.Match(l, @"^\| (.+) \| `(\w+)` \| \d+ \| (\d+) \| \*\*(\d+)\*\* \|")).Where(m => m.Success).ToArray();
            Assert.AreEqual(96, rows.Length, "rows on paper");
            Assert.AreEqual(96, Story.TotalTasks);
            for (int i = 0; i < 96; i++)
            {
                Assert.AreEqual(rows[i].Groups[2].Value, Story.TaskAt(i).id, "task " + (i + 1));
                Assert.AreEqual(int.Parse(rows[i].Groups[4].Value), Story.TaskAt(i).cost, Story.TaskAt(i).id);
                Assert.AreEqual(int.Parse(rows[i].Groups[3].Value), OldCost[i], "old price of " + Story.TaskAt(i).id);
            }
            Assert.AreEqual(1851, Enumerable.Range(0, 96).Sum(i => Story.TaskAt(i).cost));
            Assert.AreEqual(540, OldCost.Sum());
        }

        [Test]
        public void EnergyBar()
        {
            var m = Regex.Match(Rule("Enerji çubuğu"), @"Min\((\d+), (\d+) \+ \(level - 1\) \* (\d+)\)");
            int most = int.Parse(m.Groups[1].Value), first = int.Parse(m.Groups[2].Value), each = int.Parse(m.Groups[3].Value);
            for (int level = 1; level <= 60; level++) Assert.AreEqual(Mathf.Min(most, first + (level - 1) * each), Levels.MaxEnergy(level), "level " + level);
            Assert.AreEqual(100, Levels.MaxEnergy(1));
            Assert.AreEqual(196, Levels.MaxEnergy(13));
            Assert.AreEqual(200, Levels.MaxEnergy(14));
            Assert.AreEqual(120f, GameManager.EnergyRegenSec);
        }

        [Test]
        public void Rules()
        {
            var five = Numbers("Günün İlk Beşi");
            CollectionAssert.AreEqual(new[] { Economy.FiveOrders, Economy.FiveSeals, Economy.FiveFromTask }, five.Take(3), "first five");
            CollectionAssert.AreEqual(new[] { Economy.BowlEnergy, Economy.BowlsPerDay }, Numbers("Mama ve su").Take(2), "bowls");
            CollectionAssert.AreEqual(new[] { Economy.WishUnits, Economy.WishSeals }, Numbers("Büyük Dilek").Take(2), "wish");
            CollectionAssert.AreEqual(new[] { Economy.WishFrom, Economy.WishGap, Economy.WishBasket }, Numbers("Büyük Dilek ne zaman").Take(3), "wish, when");
            var night = Numbers("Gece Sepeti");
            CollectionAssert.AreEqual(new[] { Economy.NightMinutes, Economy.NightLevel, Economy.NightMax }, night.Take(3), "night");
            Assert.AreEqual(Economy.NightFromTask, night[4]);
            Assert.AreEqual(Economy.NightFreeCells, night[5]);
            CollectionAssert.AreEqual(Expeditions.Energy, Numbers("Kısa Gezinti"), "trips");
            CollectionAssert.AreEqual(new[] { Economy.HabitLuck, Economy.HabitBrewSeconds }, Numbers("Yavru huyları").Take(2), "habits");
            CollectionAssert.AreEqual(Tower.FloorPrice.Skip(1), Numbers("Kule katları"), "tower floors");
        }

        /// <summary>The seals of an old save buy the same repairs at the new prices, for every task and up to 200 seals.</summary>
        [Test]
        public void SealConversion()
        {
            Assert.AreEqual(361, Economy.Convert(98, 36));
            Assert.AreEqual(96, Economy.Convert(25, 36));
            for (int i = 0; i <= 96; i++) Assert.AreEqual(0, Economy.Convert(0, i));
            for (int n = 0; n < 300; n++) Assert.AreEqual(n, Economy.Convert(n, 96));
            int Repairs(int seals, int from, System.Func<int, int> price)
            {
                int done = 0;
                for (int k = from; k < 96 && seals >= price(k); k++) { seals -= price(k); done++; }
                return done;
            }
            var old = OldCost;
            for (int i = 0; i < 96; i++)
                for (int n = 0; n < 200; n++)
                {
                    int now = Economy.Convert(n, i);
                    if (now < n || Repairs(now, i, k => Story.TaskAt(k).cost) < Repairs(n, i, k => old[k])) Assert.Fail($"{n} seals at task {i} become {now}");
                }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator RunningGame() => Play(RunningGameBody());

        IEnumerator RunningGameBody()
        {
            yield return Start(null);
            Check(GM.Gold == 20 && GM.Stamps == 1 && GM.Energy == GM.MaxEnergy, $"new game: {GM.Gold} gold, {GM.Stamps} seals, {GM.Energy} energy");
            yield return CloseDialogs();
            yield return CloseAll();

            // what an order pays
            var pay = Numbers("Mühür, malzeme seviyesi 1-6");
            for (int l = 1; l <= 6; l++) Check(Seals("boo", (Chains.Ot, l)) == pay[l - 1], $"seals for level {l}: {Seals("boo", (Chains.Ot, l))}");
            foreach (var r in Recipes.All)
            {
                int want = pay[r.aLevel - 1] + pay[r.bLevel - 1] + 1;
                Check(Seals("boo", (Chains.Iksir, r.id)) == want && r.Seals == want, $"seals for potion {r.id}: {r.Seals}, not {want}");
            }
            Check(Seals("boo", (Chains.Sihir, 3)) == pay[2] + 1, "magic pays one more");
            Check(Seals(Customers.NightOwl, (Chains.Ot, 4)) == pay[3] + 2, "the Countess pays two more");
            Check(Seals("boo", (Chains.Ot, 4), (Chains.Ag, 3)) == pay[3] + pay[2], "two things are added");
            GM.AddFriendship("boo", 999);
            yield return CloseDialogs();
            Check(Seals("boo", (Chains.Ot, 1)) == pay[0] + 1, "a best friend pays one more");

            // what is asked for: many orders from the real generator
            var hard = Numbers("Zor sipariş (tek 6. seviye eşya)");
            int most = Numbers("Normal sipariş")[0];
            Prop("Level", 20);
            Prop("TasksDone", 96);
            Recipes.MagicOpen = true;
            Get<HashSet<string>>("hintsSeen").Add("got_karakazan");
            foreach (int served in new[] { 0, hard[1] - 1, hard[1], 300 })
            {
                Prop("Served", served);
                int all = 0, hards = 0, tooMuch = 0, twoFives = 0;
                for (int k = 0; k < 20000; k++)
                {
                    var o = (OrderSave)OnOrders("Generate");
                    if (o.cust == Customers.NightOwl || o.reqs.Any(q => Chains.IsPotion(q.chain))) continue;
                    all++;
                    if (o.reqs.Count == 1 && o.reqs[0].level == 6) { hards++; continue; }
                    if (o.reqs.Sum(q => 1 << (q.level - 1)) > most) tooMuch++;
                    if (o.reqs.Count(q => q.level == 5) > 1) twoFives++;
                }
                float share = hards / (float)all;
                Check(tooMuch == 0 && twoFives == 0, $"after {served} orders: {tooMuch} ask for more than {most} units, {twoFives} for two of level 5");
                Check(served < hard[1] ? hards == 0 : Mathf.Abs(share - hard[0] / 100f) < 0.015f, $"after {served} orders: {share:P1} are hard");
            }

            // the Master follows the scent of what is wanted
            ClearTable();
            GM.Cats.DebugSpawn(3);
            yield return Wait(1.5f);
            yield return CloseDialogs();
            var master = typeof(KittenChaos).GetMethod("Master", F).Invoke(GM.Cats, null);
            for (int i = 0; i < Orders.Length; i++) PutOrder(i, Order("boo", (Chains.Ag, 3)));
            const int Times = 3000;
            int hit = 0;
            for (int k = 0; k < Times; k++)
            {
                typeof(KittenChaos).GetMethod("ProduceForMaster", F).Invoke(GM.Cats, new[] { master });
                foreach (var c in GM.Board.Cells(d => Chains.IsIngredient(d.chain)))
                {
                    if (GM.Board.Get(c).chain == Chains.Ag) hit++;
                    if (GM.Board.Get(c).own != 0) Check(false, "a thing from the Master counts as the player's own");
                    GM.Board.Remove(c);
                }
                GM.Orders.Refresh();
            }
            float byChance = 1f / Chains.Ingredients.Length, scent = (hit / (float)Times - byChance) / (1f - byChance);
            Check(Mathf.Abs(scent - Numbers("Koku izi")[0] / 100f) < 0.05f, $"scent {scent:P0}");

            // the short trip is free
            yield return CloseAll();
            SetEnergy(0);
            GM.Cats.SendOnTrip(1);
            Check(GM.Cats.Trip < 0, "a trip for 10 energy starts without energy");
            GM.Cats.SendOnTrip(0);
            Check(GM.Cats.Trip == 0 && GM.Energy == 0, "the short trip does not start without energy");
        }

        /// <summary>The first five orders of a day pay more, from the third chapter on; a moved clock gives nothing extra.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator FirstFiveOfTheDay() => Play(FirstFiveBody());

        IEnumerator FirstFiveBody()
        {
            yield return StartOld("20");
            yield return Reload(s => { s.tasksDone = Economy.FiveFromTask - 1; SetStat(s, "five_day", 0); SetStat(s, "five_n", 0); });
            yield return Quiet();
            yield return GoToTable();
            NoKittens();
            yield return Deliver(false, "before the third chapter");
            Prop("TasksDone", Economy.FiveFromTask);
            GM.OnBoardChanged();
            for (int k = 1; k <= Economy.FiveOrders + 2; k++) yield return Deliver(k <= Economy.FiveOrders, "order " + k + " of the day");
            int today = DailyRewards.Today;
            yield return Reload();
            Check(GM.FiveLeft == 0, "five more after a restart");
            yield return Reload(s => SetStat(s, "five_day", today + 1));
            Check(GM.FiveLeft == 0, "five more with the clock a day back");
            yield return Reload(s => SetStat(s, "five_day", today - 1));
            Check(GM.FiveLeft == Economy.FiveOrders, "no new five the next day");
        }

        IEnumerator Deliver(bool extra, string what)
        {
            ClearTable();
            for (int i = 0; i < Orders.Length; i++) PutOrder(i, Order("boo", (Chains.Ot, 3)));
            int plain = (int)OnOrders("StampReward", Orders[0]);
            Add(Chains.Ot, 3);
            GM.OnBoardChanged();
            yield return Wait(0.4f);
            int seals = GM.Stamps, level = GM.Level, gifts = GM.Stat("free_seal");   // a sticker found twice brings a seal as well
            var give = GM.Orders.ReadyGiveButton();
            Check(give, what + ": no button");
            if (!give) yield break;
            yield return Finger.Tap(Finger.Middle((RectTransform)give.transform));
            yield return Wait(0.2f);
            int got = GM.Stamps - seals - (GM.Level - level) - (GM.Stat("free_seal") - gifts), want = plain + (extra ? Economy.FiveSeals : 0);
            Check(got == want, $"{what}: paid {got}, not {want}");
            yield return Wait(1.7f);
            yield return CloseDialogs();
        }
    }
}
