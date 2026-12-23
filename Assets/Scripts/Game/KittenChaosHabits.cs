using System;
using UnityEngine;

namespace KaraPati
{
    /// <summary>
    /// What a kitten likes: right after it has jumped onto the table it shows it once, a small version of its talent as an
    /// Apprentice. Orange brings a present, grey watches the pot, white lays two twins side by side, black-and-white chases
    /// its own tail, the calico brings the first customer luck. A habit never locks, merges or uses up anything, lets every
    /// touch through to the things below, and is skipped when there is nothing to do. Nobody chases the kitten until it is done.
    /// </summary>
    public partial class KittenChaos
    {
        const float HabitWait = 0.6f;        // it looks around first
        const float HabitLimit = 14f;        // longest time with the way there: then it is a kitten like the others
        const float HabitShow = 2.4f, TailTime = 2.2f, DizzyTime = 1.2f;
        static readonly Vector2 ShelfWord = new Vector2(128f, -6f);   // on the shelf its word stands beside it: above is the edge of the table
        const float PotSeat = 130f, PotSeatBusy = 160f;   // right of the pot, further away when an Apprentice stirs there

        /// <summary>Its name in the info bar, in the order of KittenColors.</summary>
        static readonly TrList HabitNames = new TrList(L.N("Hediyeci"), L.N("Kazan bekçisi"), L.N("Titiz"), L.N("Kuyruk avcısı"), L.N("Uğurlu"));
        static readonly TrList HabitLines = new TrList
        (
            L.N("Bu yavru hediye getirmeyi seviyor!"),
            L.N("Bu yavru kazanın başında beklemeyi seviyor!"),
            L.N("Bu yavru eşleri yan yana getirmeyi seviyor!"),
            L.N("Bu yavru kendi kuyruğunu kovalamayı seviyor!"),
            L.N("Bu yavru uğur getiriyor: ilk müşteri fazladan altın verecek!")
        );

        public static string HabitName(int color) => color >= 0 && color < HabitNames.Length ? HabitNames[color] : L.T("Yaramaz Yavru");

        /// <summary>A kitten has just come to visit.</summary>
        void PlanHabit(KittenAgent a)
        {
            a.habit = KittenAgent.Habit.Wait;
            a.habitT = HabitWait;
            a.habitAge = 0f;
            if (a.color != KittenColors.Turuncu) return;
            if (B.EmptyCells().Count == 0) { a.habit = KittenAgent.Habit.None; return; }
            a.carryChain = WantedChain(out _);
            a.carryLevel = 1;
            a.carryOwn = 0;   // a present, not from the player's own taps
            a.SetCarry(ProcArt.Item(a.carryChain, a.carryLevel));
        }

        void HabitTick(float dt)
        {
            for (int i = 0; i < agents.Count; i++)
            {
                var a = agents[i];
                if (!a || a.habit == KittenAgent.Habit.None || a.state == KittenAgent.State.Entering) continue;
                a.habitAge += dt;
                if (a.IsHeld || a.IsGone || a.Training || a.parked || a.habitAge > HabitLimit) { EndHabit(a); continue; }
                a.habitT -= dt;
                switch (a.habit)
                {
                    case KittenAgent.Habit.Wait:
                        if (a.habitT > 0f || B.AnyHeld) break;
                        if (FindHabit(a)) a.habit = KittenAgent.Habit.Go; else EndHabit(a);
                        break;
                    case KittenAgent.Habit.Go:
                        if (!WalkTo(a, a.habitAt)) break;
                        if (a.state != KittenAgent.State.Idle) a.Idle(1f);
                        if (B.AnyHeld) break;   // nothing on the table moves while the player holds something
                        if (!ShowHabit(a)) { EndHabit(a); break; }
                        a.habit = KittenAgent.Habit.Show;
                        if (GM.FirstTime("habit_" + a.color)) GM.Toast(HabitLines[a.color], UIKit.Orange, 4f);
                        break;
                    case KittenAgent.Habit.Show:
                        ShowTick(a);
                        break;
                }
            }
        }

        /// <summary>Where it goes to show it (habitAt); false: nothing to do on this visit.</summary>
        bool FindHabit(KittenAgent a)
        {
            switch (a.color)
            {
                case KittenColors.Turuncu:
                    if (string.IsNullOrEmpty(a.carryChain)) return false;
                    a.habitTo = FindMate(a.carryChain, a.carryLevel, out var mate) ? mate : BoardController.LocalToCellClamped(a.Pos);
                    if (!B.NearestEmpty(a.habitTo, out a.habitTo)) return false;
                    a.habitAt = BoardController.CellPos(a.habitTo);
                    return true;
                case KittenColors.Gri:
                    if (!B.FindFirst(d => Chains.IsStation(d.chain), out var pot) || B.Get(pot).BrewReady) return false;
                    a.habitAt = Clamp(BoardController.CellPos(pot) + new Vector2(StirrerAt(pot) ? PotSeatBusy : PotSeat, 0f));
                    return true;
                case KittenColors.Beyaz:
                    if (!B.FindApartPair(out a.habitFrom, out a.habitTo)) return false;
                    a.habitAt = Beside(a, a.habitFrom);
                    return true;
                case KittenColors.SiyahBeyaz:
                    if (!FreeSpot(a.Pos, out a.habitAt)) return false;
                    return true;
                case KittenColors.UcRenkli:
                    var guest = GM.Orders.FirstGuest();
                    if (!guest) return false;
                    a.habitAt = Clamp(new Vector2(layer.InverseTransformPoint(guest.position).x, BoardController.CellPos(BoardController.PotCell).y));
                    return true;
                default: return false;
            }
        }

        /// <summary>It is there: what happens. False: somebody was faster, there is nothing to show any more.</summary>
        bool ShowHabit(KittenAgent a)
        {
            a.habitT = HabitShow;
            switch (a.color)
            {
                case KittenColors.Turuncu:
                    PutDown(a, a.habitTo);
                    StepAside(a);
                    return true;
                case KittenColors.Gri:
                    a.Face(-1);
                    a.Idle(HabitShow);
                    if (!B.FindFirst(d => Chains.IsStation(d.chain), out var pot)) return false;
                    var d0 = B.Get(pot);
                    if (d0.BrewReady) return false;
                    if (d0.Brewing)
                    {
                        d0.brewUntil -= TimeSpan.FromSeconds(Economy.HabitBrewSeconds).Ticks;
                        B.RefreshView(pot);
                        GM.MarkDirty();
                        Say(a, L.F("-{0} sn", Economy.HabitBrewSeconds), UIKit.Cream, ShelfWord);
                    }
                    else Say(a, L.T("Miyav?"), UIKit.Cream, ShelfWord);
                    Sfx.Play("paw", 1.3f, 0.6f);
                    return true;
                case KittenColors.Beyaz:
                    // the table may have changed on the way
                    if (!B.Apart(a.habitFrom, a.habitTo)) return false;
                    bool sel = B.Selected == a.habitFrom;
                    float way = Pull(a);
                    if (sel) B.Select(a.habitTo);
                    a.habitT = way + HabitShow;
                    Sfx.Play("paw", 1.3f, 0.6f);
                    GM.OnBoardChanged();
                    return true;
                case KittenColors.SiyahBeyaz:
                    a.Idle(TailTime + DizzyTime);
                    a.habitT = TailTime + DizzyTime;
                    if (Motion.Calm) return true;   // it only sits down and looks at its tail
                    a.tail = KittenAgent.Tail.Chase;
                    Sfx.Play("paw", 1.4f, 0.6f);
                    return true;
                case KittenColors.UcRenkli:
                    if (!GM.Orders.BringLuck()) return false;
                    a.Idle(HabitShow);
                    Say(a, L.F("+{0} altın", Economy.HabitLuck), UIKit.Cream, ShelfWord);
                    Sfx.Play("gift", 1.3f);
                    GM.MarkDirty();
                    return true;
                default: return false;
            }
        }

        /// <summary>The thing belongs to its new cell at once and slides there with the kitten beside it; it can be taken on the way.
        /// Returns the seconds it takes.</summary>
        float Pull(KittenAgent a)
        {
            Vector2 from = BoardController.CellPos(a.habitFrom), to = BoardController.CellPos(a.habitTo), beside = a.Pos - from;
            float time = Mathf.Max(0.3f, (to - from).magnitude / a.RunSpeed);
            B.MoveItem(a.habitFrom, a.habitTo, time);
            var item = B.ViewRect(a.habitTo);
            Tween.Run(time, t => { if (item) item.anchoredPosition = Vector2.Lerp(from, to, t); }, null, Tween.Key(item, "m"));   // as steadily as the kitten runs
            a.ChaseTo(to + beside);
            a.habitFrom = new Vector2Int(-1, -1);
            return time;
        }

        void ShowTick(KittenAgent a)
        {
            if (a.color == KittenColors.Beyaz && a.habitTo.x >= 0 && a.habitT <= HabitShow)
            {
                a.habitTo = new Vector2Int(-1, -1);   // they lie side by side: now it sits down and looks at them
                StepAside(a);
            }
            if (a.tail == KittenAgent.Tail.Chase && a.habitT <= DizzyTime)
            {
                a.tail = KittenAgent.Tail.Dizzy;
                Say(a, L.T("Miyav?"), UIKit.Orange);
            }
            if (a.habitT <= 0f) EndHabit(a);
        }

        /// <summary>From now on it is a kitten like the others. What it carries is left on the table.</summary>
        void EndHabit(KittenAgent a)
        {
            a.habit = KittenAgent.Habit.None;
            a.tail = KittenAgent.Tail.None;
            if (!string.IsNullOrEmpty(a.carryChain))
            {
                PutDown(a, BoardController.LocalToCellClamped(a.Pos));
                a.carryChain = null;   // no room anywhere: it takes its present home again
                a.SetCarry(null);
            }
            if (a.CanAct && !a.IsHeld) a.Idle(1f);
        }

        /// <summary>Off the things, so that they can be seen and taken.</summary>
        void StepAside(KittenAgent a) { if (FreeSpot(a.Pos, out var p)) a.WalkTo(p); }

        bool FreeSpot(Vector2 near, out Vector2 p)
        {
            bool ok = B.NearestEmpty(BoardController.LocalToCellClamped(near), out var c);
            p = ok ? BoardController.CellPos(c) : near;
            return ok;
        }

        /// <summary>While a kitten shows its habit, a touch on a thing below it belongs to the thing.</summary>
        public bool ThingUnder(Vector2 local) => B.Get(BoardController.LocalToCell(local)) != null;
    }
}
