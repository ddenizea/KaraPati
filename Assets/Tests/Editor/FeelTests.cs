using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    /// <summary>Merging, serving and refusing: the pictures never hold up the player and never stay behind.</summary>
    public class FeelTests : GameTest
    {
        static readonly Vector2Int A = new Vector2Int(1, 3), B = new Vector2Int(3, 3), C = new Vector2Int(5, 3), D = new Vector2Int(3, 5);
        static Vector2 At(Vector2Int c) => Finger.Of(GM.Board.FxLayer, BoardController.CellPos(c));
        static void Lay(Vector2Int c, string chain, int level) => GM.Board.Set(c, new ItemData(chain, level));
        static string On(Vector2Int c) { var d = GM.Board.Get(c); return d == null ? "nothing" : d.chain + d.level; }
        static int Shown(FeelFx fx) { int n = 0; foreach (Transform t in fx.transform) if (t.gameObject.activeSelf) n++; return n; }
        /// <summary>Without the bubbles a merge sometimes gives as a present.</summary>
        static int Free() => GM.Board.Cells(d => Chains.IsIngredient(d.chain) && !d.bubble).Count;
        static int Views => GM.Board.GetComponentsInChildren<ItemView>(true).Length;
        static int Laid => GM.Board.AllCells().Count(c => GM.Board.Get(c) != null);
        static string Counter(string field) => Get<Text>(field).text;

        /// <summary>The free places in the middle: machines and kittens out of the way, customers who want nothing of this.</summary>
        IEnumerator EmptyTable()
        {
            NoKittens();
            ClearTable();
            foreach (var g in GM.Board.Cells(d => Chains.IsGenerator(d.chain)).ToArray())
                if (g.y < 7) GM.Board.MoveItem(g, GM.Board.EmptyCells().Last(), 0.01f);
            for (int i = 0; i < 3; i++) PutOrder(i, Order("sis", (Chains.Sihir, 6)));
            yield return Wait(0.8f);
        }

        void NothingLeft(string when)
        {
            var b = GM.Board;
            Check(Shown(b.Sparks) + Shown(b.Glow) + Shown(GM.PurseFx) == 0 && b.Sparks.Busy + b.Glow.Busy + GM.PurseFx.Busy == 0, when + ": pictures stayed on the layers");
            Check(b.FxLayer.childCount == 1, when + ": " + b.FxLayer.childCount + " things on the sparkle layer");
            Check(Views == Laid, when + ": " + Views + " pictures for " + Laid + " things");
            foreach (var v in b.GetComponentsInChildren<ItemView>())
                Check(v.Icon.localEulerAngles == Vector3.zero && (Mathf.Abs(v.Icon.localScale.x - 1f) < 0.04f && Mathf.Abs(v.Icon.localScale.y - 1f) < 0.04f), when + ": " + v.data.chain + " stayed crooked, " + v.Icon.localScale);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator MergingNeverWaits() => Play(Merging());

        IEnumerator Merging()
        {
            yield return StartOld("48");
            yield return GoToTable();
            yield return EmptyTable();

            // by hand: the new thing is taken while it still swells, and merged again
            Lay(A, Chains.Ot, 1);
            Lay(B, Chains.Ot, 1);
            Lay(C, Chains.Ot, 2);
            yield return Finger.Down(At(A));
            yield return Finger.Move(At(B));
            yield return Finger.Up();
            Check(On(A) == "nothing" && On(B) == Chains.Ot + 2, "after the first merge: " + On(A) + ", " + On(B));
            float since = Time.unscaledTime;
            yield return Finger.Down(At(B));
            Check(GM.Board.IsDragging(B), "the new thing cannot be taken yet");
            Check(Time.unscaledTime - since < 0.25f, "too slow to say anything: the picture was already still");
            yield return Finger.Move(At(C));
            yield return Finger.Up();
            Check(On(B) == "nothing" && On(C) == Chains.Ot + 3, "after the second merge: " + On(B) + ", " + On(C));
            yield return Wait(1f);
            NothingLeft("two merges");

            // twenty as fast as it goes, a new one every frame, up to the highest level
            ClearTable();
            yield return Wait(0.5f);
            int things = Free(), merged = GM.Stat("merge");
            var made = new[] { 5, 3, 2 };
            for (int i = 0; i < 20; i++)
            {
                int level = made[i % 3];
                Lay(A, Chains.Kristal, level);
                Lay(D, Chains.Kristal, level);
                GM.Board.OnItemDropped(GM.Board.ViewAt(A), RectTransformUtility.WorldToScreenPoint(Camera.main, GM.Board.ViewRect(D).position));
                Check(On(A) == "nothing" && On(D) == Chains.Kristal + (level + 1), "merge " + i + ": " + On(A) + ", " + On(D));
                Check(Free() == things + 1, "merge " + i + ": " + Free() + " things");
                yield return null;
                GM.Board.Set(D, null);
            }
            Check(GM.Stat("merge") == merged + 20, "counted " + (GM.Stat("merge") - merged));
            Check(GM.Board.Sparks.transform.childCount <= 24 && GM.Board.Glow.transform.childCount <= 24, "too many pictures were made");
            yield return Wait(1f);
            Check(Free() == things, Free() + " things at the end, " + things + " before");
            NothingLeft("twenty merges");

            // refused: it is back in its place and stands straight
            Lay(A, Chains.Ot, 2);
            GM.Board.OnItemDropped(GM.Board.ViewAt(A), At(new Vector2Int(2, 0)));
            yield return Wait(0.1f);
            Check(GM.Board.ViewAt(A).Icon.localEulerAngles != Vector3.zero, "it does not shake its head");
            yield return Wait(0.5f);
            Check((GM.Board.ViewRect(A).anchoredPosition - BoardController.CellPos(A)).magnitude < 0.5f, "it did not come back");
            NothingLeft("a refusal");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator CoinsReachTheirCounter() => Play(Serving());

        IEnumerator Serving()
        {
            yield return StartOld("48");
            foreach (var c in Customers.All) GM.AddFriendship(c.id, 30);
            yield return Quiet();
            yield return GoToTable();
            foreach (bool calm in new[] { false, true })
            {
                Motion.SetCalm(calm);
                string how = calm ? "calm: " : "";
                yield return EmptyTable();
                PutOrder(1, Order(Customers.All[1].id, (Chains.Kristal, 2), (Chains.Ot, 3)));
                Lay(A, Chains.Kristal, 2);
                Lay(B, Chains.Ot, 3);
                GM.OnBoardChanged();
                yield return Wait(0.5f);
                int gold = GM.Gold, seals = GM.Stamps, pay = (int)OnOrders("Reward", Orders[1]);
                OnOrders("Deliver", 1);
                Check(GM.Gold > gold && GM.Stamps > seals, how + "the purse has to wait for the pictures");
                Check(Now().gold == GM.Gold, how + "the save has to wait for the pictures");
                Check(Counter("goldText") == (calm ? GM.Gold : GM.Gold - pay).ToString(), how + "the counter shows " + Counter("goldText") + " at first, " + pay + " of " + GM.Gold + " are on their way");   // a sticker one already has brings gold by chance, at once
                Check((GM.PurseFx.Busy > 0) != calm, how + GM.PurseFx.Busy + " pictures on their way");
                yield return Wait(1.4f);
                Check(Counter("goldText") == GM.Gold.ToString() && Counter("stampText") == GM.Stamps.ToString(), how + "the counters show " + Counter("goldText") + ", " + Counter("stampText"));
                yield return Wait(3f);
                NothingLeft(how + "an order");
            }
            Motion.SetCalm(false);

            // off to the shop while the coins still fly
            PutOrder(1, Order(Customers.All[1].id, (Chains.Kristal, 2)));
            Lay(A, Chains.Kristal, 2);
            GM.OnBoardChanged();
            yield return Wait(0.3f);
            OnOrders("Deliver", 1);
            yield return null;
            GM.GoHome();
            yield return Wait(1.6f);
            Check(Counter("goldText") == GM.Gold.ToString() && Counter("stampText") == GM.Stamps.ToString(), "at home the counters show " + Counter("goldText") + ", " + Counter("stampText"));
        }

        /// <summary>The game is closed while coins are on their way: PressStop finds out whether something stayed in the scene.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator ClosingWhileCoinsFly() => Play(Closing());

        IEnumerator Closing()
        {
            yield return StartOld("48");
            yield return GoToTable();
            yield return EmptyTable();
            PutOrder(1, Order("kurbaga", (Chains.Kristal, 2)));
            Lay(A, Chains.Kristal, 2);
            GM.OnBoardChanged();
            yield return Wait(0.3f);
            OnOrders("Deliver", 1);
            yield return Wait(0.1f);
            Check(GM.PurseFx.Busy > 0, "nothing is on its way");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator VibrationIsShortAndSaved() => Play(Vibrating());

        IEnumerator Vibrating()
        {
            // a computer: no switch
            Vibration.Pretend = null;
            yield return StartOld("48");
            GM.OpenSettings();
            yield return Wait(0.4f);
            Check(!Find("Vibration") && Find("CalmMotion"), "a switch for something this device cannot do");
            Check(Vibration.On, "off from the start");
            GM.CloseSettings();

            var felt = new List<(float at, int ms)>();
            Vibration.Pretend = ms => felt.Add((Time.unscaledTime, ms));
            yield return Restart();
            yield return Quiet();
            GM.OpenSettings();
            yield return Wait(0.5f);
            var row = Find("Vibration");
            Check(row, "no switch");
            float effects = Find("Effects").anchoredPosition.y, calm = Find("CalmMotion").anchoredPosition.y;
            Check(row.anchoredPosition.y < effects && row.anchoredPosition.y > calm, "it is not right under the effects");
            var panel = Find("SettingsMenu");
            Check(panel.rect.height <= GM.Root.rect.height, "the window became too high: " + panel.rect.height);
            var state = row.GetComponentsInChildren<Text>().First(t => t.name == "State");
            Check(state.text == "On", "it says " + state.text);
            yield return Finger.Tap(Finger.Middle(row));
            Check(!Vibration.On && state.text == "Off", "switched off: it says " + state.text);
            Check(felt.Count == 0, "a button vibrated");
            GM.CloseSettings();
            Call("Save");
            Vibration.SetOn(false);
            yield return Restart();
            Check(!Vibration.On, "forgotten at the next start");
            yield return Quiet();
            yield return GoToTable();
            yield return EmptyTable();
            Lay(B, Chains.Ot, 2);
            Feel.Merged(GM.Board, B, GM.Board.Get(B));
            Check(felt.Count == 0, "it vibrates although it is off");

            Vibration.SetOn(true);
            Feel.Merged(GM.Board, B, GM.Board.Get(B), true);
            Feel.NotAllowed();
            Check(felt.Count == 0, "a cat's merge or a refusal vibrated");
            float until = Time.unscaledTime + 2f;
            while (Time.unscaledTime < until) { Feel.Merged(GM.Board, B, GM.Board.Get(B)); yield return null; }
            Check(felt.Count >= 6 && felt.Count <= 8, felt.Count + " in two seconds");
            for (int i = 4; i < felt.Count; i++) Check(felt[i].at - felt[i - 4].at >= 1f, "more than four in a second");
            Check(felt.All(f => f.ms <= 15), "a merge vibrates too long: " + felt.Max(f => f.ms));
            yield return Wait(0.4f);
            felt.Clear();
            Lay(B, Chains.Ot, 4);
            Feel.Merged(GM.Board, B, GM.Board.Get(B));
            Check(felt.Count == 1 && felt[0].ms > 12 && felt[0].ms <= 40, "a high merge");
            yield return Wait(0.4f);
            Feel.WishDone();
            Check(felt.Count == 2 && felt[1].ms <= 60, "a wish");
            yield return Wait(1f);
            NothingLeft("sixty merges a second");
            Vibration.Pretend = null;
        }
    }
}
