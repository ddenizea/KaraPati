using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    /// <summary>What a visiting kitten likes to do: it helps a little or makes you laugh, it never costs anything and is never in the way.</summary>
    public class HabitTests : GameTest
    {
        static object OnCats(string method, params object[] args) => typeof(KittenChaos).GetMethod(method, F).Invoke(GM.Cats, args);
        static void CatsSet(string field, object value) => typeof(KittenChaos).GetField(field, F).SetValue(GM.Cats, value);
        static Vector2Int CellOf(string chain) => GM.Board.Cells(d => d.chain == chain)[0];
        static string Table => string.Join(" ", GM.Board.AllCells().Where(c => GM.Board.Get(c) != null).Select(c => c + GM.Board.Get(c).chain + GM.Board.Get(c).level));
        static ItemData Pot { get { GM.Board.FindFirst(d => Chains.IsStation(d.chain), out var c); return GM.Board.Get(c); } }
        static int Pays(int slot) => (int)OnOrders("Reward", Orders[slot]);

        static KittenAgent Visit(int color)
        {
            NoKittens();
            var a = (KittenAgent)OnCats("Create", 1, new Vector2(-700f, 0f), color);
            a.JumpIn(a.Pos, new Vector2(-420f, 0f));
            OnCats("PlanHabit", a);
            return a;
        }

        IEnumerator Done(KittenAgent a)
        {
            float t0 = Time.time;
            while (a && a.habit != KittenAgent.Habit.None && Time.time - t0 < 17f) yield return null;
            Check(a && a.habit == KittenAgent.Habit.None, KittenColors.Name(a ? a.color : 0) + ": the habit does not end");
        }

        IEnumerator Until(KittenAgent a, KittenAgent.Habit part)
        {
            float t0 = Time.time;
            while (a.habit != part && a.habit != KittenAgent.Habit.None && Time.time - t0 < 17f) yield return null;
            Check(a.habit == part, KittenColors.Name(a.color) + " does not get to " + part);
        }

        IEnumerator Begin()
        {
            yield return StartOld("48");
            yield return GoToTable();
            NoKittens();
            ClearTable();
            SetPot(0, 0);
            PutOrder(0, Order("boo", (Chains.Ot, 4)));
            PutOrder(1, Order("kurbaga", (Chains.Kristal, 5)));
            PutOrder(2, Order("sis", (Chains.Kristal, 6)));
            yield return Wait(0.3f);
        }

        static void SetPot(int brew, float seconds)
        {
            Pot.mix = "";
            Pot.brew = brew;
            Pot.readyNotified = true;
            Pot.brewUntil = brew == 0 ? 0 : DateTime.UtcNow.Ticks + TimeSpan.FromSeconds(seconds).Ticks;
        }

        static void Put(int x, int y, string chain, int level) => GM.Board.Set(new Vector2Int(x, y), new ItemData(chain, level));
        static bool Side(Vector2Int a, Vector2Int b) => (a - b).sqrMagnitude == 1;

        [UnityTest, Timeout(300000)]
        public IEnumerator EachColour() => Play(ColourBody());

        IEnumerator ColourBody()
        {
            yield return Begin();

            // orange: a present for the order that waits, beside its twin
            Put(5, 5, Chains.Ot, 1);
            var a = Visit(KittenColors.Turuncu);
            Check(a.carryChain == Chains.Ot && a.carryOwn == 0, "it brings " + a.carryChain);
            yield return Until(a, KittenAgent.Habit.Show);
            Check(Get<Text>("toastText").text == L.T("Bu yavru hediye getirmeyi seviyor!"), "the first time it says " + Get<Text>("toastText").text);
            yield return Done(a);
            var herbs = GM.Board.Cells(d => d.chain == Chains.Ot && d.level == 1);
            Check(herbs.Count == 2 && Side(herbs[0], herbs[1]), "the present is not beside its twin: " + Table);
            Check(GM.Board.Get(BoardController.LocalToCell(a.Pos)) == null, "it sits on a thing");
            Get<Text>("toastText").text = "";
            a = Visit(KittenColors.Turuncu);
            yield return Done(a);
            Check(Get<Text>("toastText").text == "", "it says it again: " + Get<Text>("toastText").text);

            // a full table: no present, nothing lost
            foreach (var c in GM.Board.EmptyCells().ToArray()) GM.Board.Set(c, new ItemData(Chains.Mantar, 2));
            int depot = GM.Storage.Count;
            string before = Table;
            a = Visit(KittenColors.Turuncu);
            yield return Wait(1.5f);
            Check(a.habit == KittenAgent.Habit.None && string.IsNullOrEmpty(a.carryChain) && Table == before && GM.Storage.Count == depot, "on a full table");

            // white: nothing to do on a full table, then two twins side by side
            a = Visit(KittenColors.Beyaz);
            yield return Wait(1.6f);
            Check(a.habit == KittenAgent.Habit.None && Table == before, "white on a full table");
            ClearTable();
            Put(1, 2, Chains.Mantar, 2);
            Put(5, 6, Chains.Mantar, 2);
            Put(3, 4, Chains.Ot, 4);   // boo waits for it
            Put(0, 8, Chains.Ot, 4);
            GM.OnBoardChanged();
            int things = Things();
            var needed = GM.Board.Cells(d => d.chain == Chains.Ot).Where(c => GM.Board.IsNeeded(c)).ToArray();
            a = Visit(KittenColors.Beyaz);
            yield return Until(a, KittenAgent.Habit.Show);
            yield return Done(a);
            var fish = GM.Board.Cells(d => d.chain == Chains.Mantar && d.level == 2);
            Check(Things() == things && fish.Count == 2 && Side(fish[0], fish[1]), "white: " + Table);
            Check(needed.Length == 1 && needed.All(c => GM.Board.Get(c)?.chain == Chains.Ot), "white took what an order waits for");
            Check(GM.Board.Get(BoardController.LocalToCell(a.Pos)) == null, "white sits on a thing");

            // grey: a boiling potion five seconds sooner; an empty pot only surprises it; a finished potion is left alone
            SetPot(1, 300f);
            long until = Pot.brewUntil;
            a = Visit(KittenColors.Gri);
            yield return Until(a, KittenAgent.Habit.Show);
            Check(until - Pot.brewUntil == TimeSpan.FromSeconds(Economy.HabitBrewSeconds).Ticks, "grey took off " + TimeSpan.FromTicks(until - Pot.brewUntil).TotalSeconds + " s");
            Check(!OverKitten(BoardController.PotCell), "grey is in front of the pot's touch");
            yield return Done(a);
            Check(until - Pot.brewUntil == TimeSpan.FromSeconds(Economy.HabitBrewSeconds).Ticks, "more than once");
            SetPot(0, 0);
            a = Visit(KittenColors.Gri);
            yield return Until(a, KittenAgent.Habit.Show);
            yield return Done(a);
            Check(Pot.brew == 0 && Pot.brewUntil == 0, "the empty pot changed");
            SetPot(1, -5f);
            a = Visit(KittenColors.Gri);
            yield return Wait(1.6f);
            Check(a.habit == KittenAgent.Habit.None && Pot.BrewReady, "a finished potion");
            SetPot(0, 0);

            // black-and-white: only its tail
            before = Table;
            int gold = GM.Gold;
            a = Visit(KittenColors.SiyahBeyaz);
            yield return Until(a, KittenAgent.Habit.Show);
            yield return Wait(0.3f);
            Check(a.tail == KittenAgent.Tail.Chase, "it does not chase its tail");
            yield return Done(a);
            Check(a.tail == KittenAgent.Tail.None && Table == before && GM.Gold == gold, "the tail changed something");
            Motion.SetCalm(true);
            a = Visit(KittenColors.SiyahBeyaz);
            yield return Until(a, KittenAgent.Habit.Show);
            float worst = 0f;
            var body = a.transform.Find("Body");
            for (float t = 0f; t < 1.5f; t += Time.deltaTime) { worst = Mathf.Max(worst, Mathf.Abs(body.localPosition.x)); yield return null; }
            Check(a.tail == KittenAgent.Tail.None && worst < 0.5f, "with less motion it whirls");
            Motion.SetCalm(false);
            yield return Done(a);

            // calico: the first order pays five more, on the card, in the purse, after loading, and only once
            int pays = Pays(0);
            a = Visit(KittenColors.UcRenkli);
            yield return Until(a, KittenAgent.Habit.Show);
            Check(Pays(0) == pays + Economy.HabitLuck && Orders[1].luck == 0, "the first order pays " + Pays(0) + " after " + pays);
            var desk = Cat.transform.parent.Find("Desk0");
            Check(desk.GetComponentsInChildren<Text>().Any(t => t.text == Pays(0).ToString()), "the card does not say " + Pays(0));
            yield return Done(a);
            a = Visit(KittenColors.UcRenkli);
            yield return Wait(1.6f);
            Check(a.habit == KittenAgent.Habit.None && Pays(0) == pays + Economy.HabitLuck, "luck twice");
            yield return Reload();
            yield return Quiet();
            yield return GoToTable();
            Check(Orders[0].luck == Economy.HabitLuck, "the luck is gone after loading");
        }

        static bool OverKitten(Vector2Int cell) => Finger.Under(Finger.Middle(GM.Board.ViewRect(cell))).Contains("Kitten");

        [UnityTest, Timeout(300000)]
        public IEnumerator NeverInTheWay() => Play(WayBody());

        IEnumerator WayBody()
        {
            yield return Begin();
            Put(3, 4, Chains.Mantar, 3);
            Put(5, 7, Chains.Ag, 1);
            GM.OnBoardChanged();

            // the player holds something: it waits, and begins when the hand is free
            var hold = Finger.Middle(GM.Board.ViewRect(new Vector2Int(3, 4)));
            var a = Visit(KittenColors.SiyahBeyaz);
            yield return Finger.Down(hold);
            yield return Wait(2.5f);
            Check(a.habit == KittenAgent.Habit.Wait, "it begins while the player holds something: " + a.habit);
            yield return Finger.Up();
            yield return Until(a, KittenAgent.Habit.Show);

            // over a thing it lets the touch through
            a.Pos = BoardController.CellPos(new Vector2Int(3, 4));
            yield return null;
            Check(!OverKitten(new Vector2Int(3, 4)), "the kitten takes the touch from the thing below");
            yield return Done(a);

            // taken in the hand the habit is over, and the present lies on the table
            a = Visit(KittenColors.Turuncu);
            yield return Wait(0.8f);
            string chain = a.carryChain;
            int had = Things(chain);
            a.Pos = BoardController.CellPos(new Vector2Int(1, 6));
            a.Idle(1f);
            yield return Finger.Down(Finger.Middle(a.rt));
            yield return Wait(0.3f);
            Check(a.habit == KittenAgent.Habit.None && string.IsNullOrEmpty(a.carryChain) && Things(chain) == had + 1, $"in the hand: {a.habit}, carries {a.carryChain}, {had} became {Things(chain)}");
            yield return Finger.Up();

            // the Master waits until it is over, then it hisses as always
            GM.Cats.DebugSpawn(3);
            yield return null;
            var master = (KittenAgent)OnCats("Master");
            OnCats("SeatMaster", master);
            a = Visit(KittenColors.SiyahBeyaz);
            a.age = 60f;
            CatsSet("hissCd", 0f);
            while (a && a.habit != KittenAgent.Habit.None)
            {
                Check(!a.IsGone, "chased away in the middle of its habit");
                if (a.IsGone) break;
                CatsSet("hissCd", 0f);
                yield return null;
            }
            float t0 = Time.time;
            CatsSet("hissCd", 0f);
            while (a && !a.IsGone && Time.time - t0 < 6f) yield return null;
            Check(!a || a.IsGone, "the Master does not hiss any more");
        }
    }
}
