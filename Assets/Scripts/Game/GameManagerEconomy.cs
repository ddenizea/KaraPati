using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace KaraPati
{
    /// <summary>The balance at work (numbers in <see cref="Economy"/>): first five orders of a day, bowls, Night Basket, Big Wish,
    /// and the counters that stay on this device.</summary>
    public partial class GameManager
    {
        // ------------------------------------------------------------------ things counted per day
        /// <summary>Is the stored day still today? A clock that was set back a day does not start a new one.</summary>
        bool SameDay(string key) { int d = Stat(key + "_day") - DailyRewards.Today; return d == 0 || d == 1; }
        int DayCount(string key) => SameDay(key) ? Stat(key + "_n") : 0;

        void CountToday(string key)
        {
            int n = DayCount(key) + 1;
            if (!SameDay(key)) SetStat(key + "_day", DailyRewards.Today);
            SetStat(key + "_n", n);
        }

        /// <summary>Orders of today that still pay the extra seals.</summary>
        public int FiveLeft => TasksDone < Economy.FiveFromTask ? 0 : Mathf.Max(0, Economy.FiveOrders - DayCount("five"));

        /// <summary>The next order's extra seals (0 when today's five are done).</summary>
        public int FiveBonus => FiveLeft > 0 ? Economy.FiveSeals : 0;

        public void CountFive() => CountToday("five");

        // ------------------------------------------------------------------ bowls
        /// <summary>One bowl was filled. Both had to be empty; the second one brings the energy. Returns what it brought.</summary>
        int CareEnergy(bool wasEmpty, bool bothEmpty)
        {
            if (bothEmpty) { SetStat("bowl_ready", 1); return 0; }
            if (!wasEmpty || Stat("bowl_ready") == 0) return 0;
            SetStat("bowl_ready", 0);
            if (DayCount("bowl") >= Economy.BowlsPerDay) return 0;
            CountToday("bowl");
            AddEnergy(Economy.BowlEnergy);
            return Economy.BowlEnergy;
        }

        /// <summary>The first bowl is full and the second one will bring energy.</summary>
        bool CareWaits => Stat("bowl_ready") == 1 && DayCount("bowl") < Economy.BowlsPerDay;

        // ------------------------------------------------------------------ away and back
        long pausedAt;    // the game went to the background (UTC ticks)
        long nightAt;     // the cats were last paid out for (UTC ticks)
        readonly List<ItemData> nightItems = new List<ItemData>();
        NightBasketPanel nightPanel;
        const double NewSessionSec = 300;

        void WentAway() => pausedAt = DateTime.UtcNow.Ticks;

        /// <summary>Back from the background without a new start: the same as after loading.</summary>
        void CameBack()
        {
            if (pausedAt == 0 || Board == null) return;
            long from = pausedAt;
            pausedAt = 0;
            double away = TimeSpan.FromTicks(Math.Max(0, DateTime.UtcNow.Ticks - from)).TotalSeconds;
            wallet.Regen((float)away, MaxEnergy, EnergyRegenSec);
            if (away > NewSessionSec) AddStat("session");
            NightBasket(from);
            RefreshHud();
            MarkDirty();
        }

        /// <summary>What the cats gathered while the game was closed. It is on the table at once; the window only shows it.</summary>
        void NightBasket(long since)
        {
            long now = DateTime.UtcNow.Ticks;
            if (nightAt - now > TimeSpan.TicksPerDay) nightAt = 0;   // the clock was far ahead once
            if (TasksDone < Economy.NightFromTask) return;
            int n = Economy.NightItems(Math.Max(since, nightAt), now);
            if (n <= 0) return;
            nightAt = now;
            nightItems.Clear();
            while (n-- > 0 && Board.EmptyCells().Count > Economy.NightFreeCells && Board.NearestEmpty(BoardController.HouseCell, out var e))
            {
                var item = new ItemData(Chains.RandomIngredient(), Economy.NightLevel);
                Board.Set(e, item);
                nightItems.Add(item);
            }
            if (nightItems.Count == 0) return;
            OnBoardChanged();
            StartCoroutine(ShowNight());
        }

        IEnumerator ShowNight()
        {
            yield return new WaitForSeconds(1f);   // the daily reward says hello first
            while (ModalOpen || StoryTalking || home.Working || Board.AnyHeld) yield return null;
            nightPanel.Open(nightItems);
        }

        // ------------------------------------------------------------------ the Big Wish
        WishPanel wishPanel;
        WishBadge wishBadge;

        /// <summary>The kind of ingredient wished for, or null.</summary>
        public string WishChain { get { int i = Stat("wish_chain"); return i > 0 && i <= Chains.Ingredients.Length ? Chains.Ingredients[i - 1] : null; } }
        public int WishUnits => Stat("wish_units");
        public CustomerDef WishCustomer { get { int i = Stat("wish_cust"); return i > 0 && i <= Customers.All.Length ? Customers.All[i - 1] : Customers.All[0]; } }
        public void OpenWish() => wishPanel.Open();
        public void RefreshWish() { if (wishBadge) wishBadge.Refresh(); }

        /// <summary>After an order: does somebody come with a Big Wish? One at a time, and never soon after the last one.</summary>
        void MaybeWish()
        {
            if (WishChain != null || Served < Economy.WishFrom || Served - Stat("wish_last") < Economy.WishGap) return;
            var chains = new List<int>();
            for (int i = 0; i < Chains.Ingredients.Length; i++)
                if (GeneratorLevel(Chains.SourceOf(Chains.Ingredients[i])) >= Economy.WishBasket) chains.Add(i + 1);
            if (chains.Count == 0) return;
            var who = new List<int>();
            for (int i = 0; i < Customers.All.Length; i++)
                if (Customers.All[i].id != Customers.NightOwl && FriendStage(Customers.All[i]) > 0) who.Add(i + 1);
            SetStat("wish_chain", chains[Random.Range(0, chains.Count)]);
            SetStat("wish_cust", who.Count > 0 ? who[Random.Range(0, who.Count)] : 1);
            SetStat("wish_units", 0);
            AddStat("wish_start");
            RefreshWish();
            StartCoroutine(TellWish());
        }

        IEnumerator TellWish()
        {
            yield return new WaitForSeconds(2.5f);   // after the thanks for the order
            while (ModalOpen || Board.AnyHeld) yield return null;
            if (WishChain == null || !OnBoard) yield break;   // the picture on the shelf says it
            wishBadge.Hop();
            if (FirstTime("intro_wish"))
                ShowDialog(WishCustomer.name, L.T("Büyük bir dileğim var! Acelesi yok, parça parça da getirebilirsin. Rafta, kazanla Kedi Evi'nin arasında bekliyorum."), OpenWish);
            else Toast(L.F("{0} bir Büyük Dilek tuttu! Raftaki resmine dokun.", WishCustomer.name), UIKit.Orange, 4f);
        }

        /// <summary>Can this item be given to the wish? Only what came from the player's own taps on a machine counts.</summary>
        public bool WishTakes(ItemData d) => d != null && !d.Locked && d.own > 0 && d.chain == WishChain;

        /// <summary>The items for the wish on the table, those that count most first; what an order waits for comes last.</summary>
        public List<Vector2Int> WishItems()
        {
            var list = Board.Cells(WishTakes);
            list.Sort((a, b) => Board.IsNeeded(a) != Board.IsNeeded(b) ? (Board.IsNeeded(a) ? 1 : -1) : Board.Get(b).own.CompareTo(Board.Get(a).own));
            return list;
        }

        /// <summary>The right ingredient lies on the table, but the cats brought it.</summary>
        public bool WishOnlyGifts => WishItems().Count == 0 && Board.Cells(d => d.chain == WishChain && !d.Locked).Count > 0;

        /// <summary>An item was dropped on the wishing customer. True when that settled it.</summary>
        public bool WishDrop(Vector2Int c, Vector2 screen)
        {
            if (!wishBadge.Over(screen)) return false;
            if (GiveWish(c)) return true;
            Tween.Move(Board.ViewAt(c).rt, BoardController.CellPos(c), Feel.SlideBack);
            Feel.NotHere(Board.ViewRect(c));
            Toast(Board.Get(c).chain == WishChain ? L.T("Bu bir hediye. Dilek için sepetten kendin çıkardıkların sayılır.") : L.T("Dileğe bu değil, resimdeki malzemeden lazım."));
            return true;
        }

        public bool GiveWish(Vector2Int c)
        {
            var d = Board.Get(c);
            if (!WishTakes(d)) return false;
            int units = Mathf.Min(Economy.WishUnits, WishUnits + d.own);
            SetStat("wish_units", units);
            Board.Remove(c);
            Board.HideSelector();
            ShowInfo(null);
            Sfx.Play("gift", 1.2f, 0.7f);
            OnBoardChanged();
            wishBadge.Hop();
            if (units >= Economy.WishUnits) FinishWish(); else RefreshWish();
            return true;
        }

        /// <summary>Gives what is needed and no more: big ones first, the last one as small as will do.
        /// What an order waits for stays on the table.</summary>
        public void GiveWishAll()
        {
            while (WishChain != null)
            {
                int need = Economy.WishUnits - WishUnits;
                Vector2Int best = new Vector2Int(-1, -1), over = best;
                foreach (var c in WishItems())
                {
                    if (Board.IsNeeded(c)) continue;
                    if (Board.Get(c).own <= need) { best = c; break; }
                    over = c;   // the list goes down, so this ends as the smallest that is too big
                }
                if (best.x < 0) best = over;
                if (best.x < 0 || !GiveWish(best)) return;
            }
        }

        void EndWish()
        {
            SetStat("wish_chain", 0);
            SetStat("wish_units", 0);
            SetStat("wish_last", Served);
            wishPanel.Close();
            RefreshWish();
        }

        void FinishWish()
        {
            var who = WishCustomer;
            EndWish();
            AddStat("wish_done");
            AddStamps(Economy.WishSeals, true);
            // a cat sticker that is still missing, or an ornament for the tower
            var missing = new List<string>();
            foreach (var id in Stickers.Sets[1].ids) if (!stickers.Contains(id)) missing.Add(id);
            string gift;
            if (missing.Count > 0 && Random.value < 0.5f)
            {
                string id = missing[Random.Range(0, missing.Count)];
                GiveSticker(id);
                gift = L.F("{0} etiketi", Stickers.Name(id));
            }
            else
            {
                string id = Decor.ItemId(Random.Range(0, Decor.Slots), Random.Range(1, Decor.Variants));
                GiftTowerDecor(id);
                gift = L.F("kule için {0}", Decor.ItemName(id));
            }
            Feel.WishDone();
            Orders.KaraPati.Cheer();
            ShowDialog(who.name, L.F("Dileğim gerçek oldu, inanamıyorum! Bunlar senin: +{0} Pati Mührü, {1}.", Economy.WishSeals, gift));
            Save();
        }

        /// <summary>The player does not want this wish: never without a question.</summary>
        public void DropWish()
        {
            string ask = WishUnits > 0 ? L.F("Vazgeçiyor muyuz? Verdiğin {0} puan geri gelmez.", WishUnits) : L.T("Bu dilekten vazgeçelim mi? Yenisi biraz sonra gelir.");
            Confirm(WishCustomer.name, ask, L.T(WishPanel.GiveUp), L.T("Devam edelim"), EndWish, true);
        }

        // ------------------------------------------------------------------ counters, only on this device
        const int PlayStep = 10;       // seconds are written in tens
        float playAcc, zeroAcc;

        int PlaySeconds => Stat("sec_play") + (int)playAcc;

        /// <summary>Time in front of the game; written without asking for a save of its own.</summary>
        void PlayTick(float dt)
        {
            dt = Mathf.Min(dt, 1f);
            playAcc += dt;
            if (playAcc >= PlayStep) { playAcc -= PlayStep; stats["sec_play"] = Stat("sec_play") + PlayStep; }
            if (!OnBoard || Energy > 0) return;
            zeroAcc += dt;
            if (zeroAcc >= PlayStep) { zeroAcc -= PlayStep; stats["sec_zero"] = Stat("sec_zero") + PlayStep; }
        }

        /// <summary>When something happened for the first time; only for games that began with this version.</summary>
        public void FirstSec(string key) { if (Ftue && !stats.ContainsKey(key)) SetStat(key, Mathf.Max(1, PlaySeconds)); }

        void CountRepair(int chapter, bool chapterDone)
        {
            FirstSec("first_fix_sec");
            int now = PlaySeconds;
            SetStat("gap_max", Mathf.Max(Stat("gap_max"), now - Stat("gap_from")));
            SetStat("gap_from", now);
            if (!chapterDone) return;
            string ch = "ch" + (chapter + 1);
            SetStat(ch + "_sec", now);
            SetStat(ch + "_ord", Served);
            SetStat(ch + "_tap", Stat("tap"));
        }
    }
}
