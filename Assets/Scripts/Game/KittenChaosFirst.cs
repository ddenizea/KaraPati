using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace KaraPati
{
    /// <summary>
    /// The first kittens of a new game only help: each brings an ingredient a customer is waiting for and lays it beside
    /// its twin. No pushing, no napping, no star kitten until the first Apprentice is born; then the usual mischief begins.
    /// </summary>
    public partial class KittenChaos
    {
        const float FirstWait = 1.6f;      // after the player is back at the table, so that it arrives within three seconds
        const float SecondWait = 30f;
        const float NextWait = 60f;        // one was given away: another one comes
        const float HelpWait = 1.2f;       // the first Apprentice looks around, then it helps

        public bool FirstLessons => GM.Ftue && !GM.Seen("first_cirak");

        float firstT = -1f, hintT;
        KittenAgent firstHelper;
        float helpT;

        /// <summary>The player opened the table.</summary>
        public void EnterBoard() { if (GM.Stat("first_kit") == 0) firstT = FirstWait; else if (firstT < 0f) firstT = SecondWait; }

        void FirstTick(float dt)
        {
            foreach (var a in agents)
                if (a && a.IsWild && !string.IsNullOrEmpty(a.carryChain) && a.state == KittenAgent.State.Idle && !a.IsHeld) { Bring(a); break; }

            if (GM.TasksDone < FirstSteps.KittensAt || GM.Tut.Teaching) return;
            int inHouse = FindHouse(out var hc) ? B.Get(hc).cats : 0;
            if (WildCount + inHouse < HouseSlots)
            {
                firstT -= dt;
                if (firstT > 0f || B.AnyHeld) return;
                SpawnHelper();
                firstT = GM.Stat("first_kit") < 2 ? SecondWait : NextWait;
                return;
            }

            // both are here: the paw shows the way into the house, then to the house itself
            hintT -= dt;
            if (hintT > 0f || GM.Tut.HintActive || GM.Tut.HintSkipped) return;
            hintT = 0.8f;
            var view = B.ViewAt(hc);
            if (!view) return;
            if (inHouse >= HouseSlots) { GM.Tut.TapHint(view.rt, L.T("Kedi Evi'ne dokun: iki yavru bir Çırak olsun!"), () => !FirstLessons); return; }
            foreach (var a in agents)
                if (a && a.IsWild && !a.IsGone && string.IsNullOrEmpty(a.carryChain) && a.state != KittenAgent.State.Entering)
                {
                    GM.Tut.CatHint(a, view.rt, L.T("Yavruyu Kedi Evi'ne sürükle. İki yavru bir Çırak olur!"), () => !FirstLessons);
                    return;
                }
        }

        void SpawnHelper()
        {
            var h = Half;
            float side = Random.value < 0.5f ? -1f : 1f, y = Random.Range(-h.y * 0.4f, h.y * 0.6f);
            var a = Create(1, new Vector2(side * (h.x + 200f), y - 80f), KittenColors.Pick());
            a.carryChain = WantedChain(out _);
            a.carryLevel = 1;
            a.SetCarry(ProcArt.Item(a.carryChain, a.carryLevel));
            a.JumpIn(a.Pos, new Vector2(side * (h.x - 30f), y));
            GM.KittenHintShown = true;
            GM.AddStat("first_kit");
            Sfx.Play("paw", 1.15f, 0.8f);
            GM.GiveSticker("c_yavru", false);
            GM.MarkDirty();
        }

        /// <summary>A chain one of the waiting customers wants, best one that already has a level 1 item on the table (its cell in mate).</summary>
        string WantedChain(out Vector2Int mate)
        {
            mate = new Vector2Int(-1, -1);
            var wanted = GM.Orders.WantedChains();
            foreach (var chain in wanted) if (FindMate(chain, 1, out mate)) return chain;
            return wanted.Count > 0 ? wanted[0] : Chains.RandomIngredient();
        }

        bool FindMate(string chain, int level, out Vector2Int cell) =>
            B.FindFirst(d => d.chain == chain && d.level == level && !d.Locked && !d.nap && !d.bubble, out cell);

        /// <summary>It carries its ingredient to a free cell beside the twin; on a full table it waits for one.</summary>
        void Bring(KittenAgent a)
        {
            var near = FindMate(a.carryChain, a.carryLevel, out var mate) ? mate : BoardController.LocalToCellClamped(a.Pos);
            if (!B.NearestEmpty(near, out var e)) { a.Idle(1f); return; }
            a.WalkTo(BoardController.CellPos(e), () => PutDown(a, e));
        }

        void PutDown(KittenAgent a, Vector2Int cell)
        {
            if (!a || string.IsNullOrEmpty(a.carryChain)) return;
            var item = new ItemData(a.carryChain, a.carryLevel);
            if (B.Get(cell) != null && !B.NearestEmpty(cell, out cell))
            {
                if (GM.Storage.Count >= GM.StorageSlots) return;   // it keeps it and tries again
                GM.Storage.Add(item);
            }
            else B.SpawnFromPos(a.Pos, cell, item);
            a.carryChain = null;
            a.SetCarry(null);
            Say(a, L.T("Miyav!"), UIKit.Orange);
            Sfx.Play("paw", 1.25f, 0.8f);
            GM.OnBoardChanged();
        }

        /// <summary>The first Apprentice is born: it helps by itself, once. From now on kittens are kittens.</summary>
        void FirstApprentice(KittenAgent c)
        {
            GM.FirstTime("first_cirak");
            spawnTimer = Random.Range(SpawnMin, SpawnMax);
            firstHelper = c;
            helpT = HelpWait;
            GM.Toast(L.T("Çırak sana yardım eder!"), UIKit.Orange, 4f);
        }

        void HelpTick(float dt)
        {
            if (!firstHelper) return;
            helpT -= dt;
            if (helpT > 0f || !firstHelper.CanAct || firstHelper.IsHeld) return;
            string chain = WantedChain(out var mate);
            if (!B.NearestEmpty(mate.x >= 0 ? mate : BoardController.LocalToCellClamped(firstHelper.Pos), out var e)) return;   // waits for a free cell
            B.SpawnFromPos(firstHelper.Pos, e, new ItemData(chain, 1));
            Tween.Punch(firstHelper.rt, 0.2f, 0.3f);
            Say(firstHelper, L.T("Miyav!"), UIKit.Orange);
            firstHelper.cd = ApprenticeCooldown;
            firstHelper = null;
            Sfx.Play("paw", 1f);
            GM.OnBoardChanged();
        }
    }
}
