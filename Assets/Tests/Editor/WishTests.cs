using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    public class WishTests : GameTest
    {
        static WishPanel Panel => Get<WishPanel>("wishPanel");
        static int Ticks => Panel.GetComponentsInChildren<Image>().Count(i => i.name == "Needed");
        static int Herbs(int level) => GM.Board.Cells(d => d.chain == Chains.Ot && d.level == level).Count;

        static void Wish(int units)
        {
            Stat("wish_chain", 1);   // catnip
            Stat("wish_cust", Array.FindIndex(Customers.All, c => c.id == "boo") + 1);
            Stat("wish_units", units);
            GM.RefreshWish();
        }

        /// <summary>"Give all" never takes what a waiting order asks for; that goes only when it is tapped itself.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator KeepsWhatAnOrderNeeds() => Play(KeepsBody());

        IEnumerator KeepsBody()
        {
            yield return StartOld("48");
            yield return GoToTable();
            NoKittens();
            ClearTable();
            Wish(0);
            Check(GM.WishChain == Chains.Ot, "the wish is for " + GM.WishChain);
            PutOrder(0, Order("boo", (Chains.Ot, 4)));
            PutOrder(1, Order("kurbaga", (Chains.Ot, 3), (Chains.Ag, 2)));
            PutOrder(2, Order("sis", (Chains.Kristal, 5)));
            foreach (int level in new[] { 4, 3, 3, 2, 1, 5 }) Add(Chains.Ot, level, 1 << (level - 1));
            GM.OnBoardChanged();
            yield return Wait(0.5f);

            GM.OpenWish();
            yield return Wait(0.4f);
            Check(Ticks == 2, "green ticks: " + Ticks);
            yield return Finger.Tap(Finger.Middle((RectTransform)Button(Panel, "GiveAll").transform));
            Check(GM.WishUnits == 4 + 2 + 1 + 16, "given: " + GM.WishUnits);
            Check(Herbs(4) == 1 && Herbs(3) == 1 && Herbs(2) + Herbs(1) + Herbs(5) == 0, "the orders' things are gone");
            Check(Panel.IsOpen && !Button(Panel, "GiveAll").interactable, "only ticked things left and \"Give all\" still works");
            yield return Finger.Tap(Finger.Middle((RectTransform)Button(Panel, "Give").transform));
            Check(GM.WishUnits == 23 + 8 && Herbs(4) == 0, "one by one it does not go");
            Panel.Close();

            // the last few points: rather a free thing that is too big than the one an order waits for
            ClearTable();
            Wish(Economy.WishUnits - 4);
            PutOrder(0, Order("boo", (Chains.Ot, 3)));
            PutOrder(1, Order("kurbaga", (Chains.Ag, 2)));
            Add(Chains.Ot, 3, 4);
            Add(Chains.Ot, 5, 16);
            GM.OnBoardChanged();
            yield return null;
            int seals = GM.Stamps, level0 = GM.Level;
            GM.GiveWishAll();
            Check(GM.WishChain == null && Herbs(3) == 1 && Herbs(5) == 0, "the order's thing went into the wish");
            Check(GM.Stamps - seals - (GM.Level - level0) == Economy.WishSeals, "paid " + (GM.Stamps - seals));
            yield return CloseDialogs();
            seals = GM.Stamps;
            yield return Reload();
            yield return Reload();
            Check(GM.Stamps == seals && GM.WishChain == null, "paid again after loading");
        }

        /// <summary>What the cats bring does not count, and a wish is never given up without a question.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator GiftsAndGivingUp() => Play(GiftsBody());

        IEnumerator GiftsBody()
        {
            yield return StartOld("48");
            yield return GoToTable();
            NoKittens();
            ClearTable();
            Wish(0);
            for (int i = 0; i < Orders.Length; i++) PutOrder(i, Order("sis", (Chains.Kristal, 5)));
            Add(Chains.Ot, 4);
            Add(Chains.Ot, 3, 4);
            GM.OnBoardChanged();
            yield return Wait(0.5f);
            var badge = (RectTransform)Get<WishBadge>("wishBadge").transform;
            var gift = GM.Board.Cells(d => d.chain == Chains.Ot && d.own == 0)[0];
            var own = GM.Board.Cells(d => d.chain == Chains.Ot && d.own > 0)[0];
            yield return Finger.Drag(GM.Board.ViewRect(gift), badge, 3);   // a quick flick
            yield return Wait(0.35f);
            Check(GM.WishUnits == 0 && GM.Board.Get(gift) != null, "a gift was taken or fell somewhere else");
            yield return Finger.Drag(GM.Board.ViewRect(own), badge, 3);
            yield return Wait(0.35f);
            Check(GM.WishUnits == 4 && GM.Board.Get(own) == null, $"dragged onto the badge: {GM.WishUnits}, finger on {Finger.Under(Finger.Middle(GM.Board.ViewRect(own) ?? badge))}, badge {Finger.Middle(badge)}, from {own}, on the table: " +
                string.Join(" ", GM.Board.Cells(d => d.chain == Chains.Ot).Select(c => c + " " + GM.Board.Get(c).own)));

            foreach (int units in new[] { 4, 0 })
            {
                Wish(units);
                GM.OpenWish();
                GM.DropWish();
                yield return Wait(0.4f);
                Check(DialogOpen && GM.WishChain != null, units + " points: given up without a question");
                var answers = Get<Button[]>("dialogAnswers");
                answers[1].onClick.Invoke();
                yield return Wait(0.2f);
                Check(GM.WishChain != null && GM.WishUnits == units, "\"keep going\" does not keep it");
            }
            GM.DropWish();
            yield return Wait(0.4f);
            Get<Button[]>("dialogAnswers")[0].onClick.Invoke();
            yield return Wait(0.2f);
            Check(GM.WishChain == null && !Panel.IsOpen, "given up and still there");
        }
    }
}
