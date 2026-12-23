using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>The merge grid (the witch's table): data model, item views, moving, merging and spawning.
    /// Cats are not part of the grid; they walk around on their own layer above the items.</summary>
    public class BoardController : MonoBehaviour, IPointerClickHandler
    {
        public const int Cols = 7, Rows = 9;
        public const float CS = 140f;

        // The top row is the wooden counter: the alchemy pot, the cat house and the Master's cushion live there.
        // Items are only placed on the rows below it (a 7x8 table).
        public static readonly Vector2Int PotCell = new Vector2Int(0, 0), HouseCell = new Vector2Int(3, 0), CushionCell = new Vector2Int(6, 0);
        /// <summary>The Mini Apprentice's toy ball sits on the counter between the house and the cushion.</summary>
        public static Vector2 ToyPos => CellPos(4, 0) + new Vector2(-6f, -20f);
        public RectTransform CushionRect { get; private set; }
        public Image ToyBall { get; private set; }
        public static bool Playable(Vector2Int c) => InBounds(c) && c.y > 0;

        readonly ItemData[,] data = new ItemData[Cols, Rows];
        readonly ItemView[,] views = new ItemView[Cols, Rows];

        RectTransform grid, itemsLayer, catsLayer, fxLayer;
        /// <summary>The light under the things, and the sparkles over everything (see <see cref="Feel"/>).</summary>
        public FeelFx Glow { get; private set; }
        public FeelFx Sparks { get; private set; }
        Image selector;
        public Vector2Int Selected { get; private set; } = new Vector2Int(-1, -1);
        public bool Ready { get; private set; }
        public RectTransform CatsLayer => catsLayer;
        public RectTransform FxLayer => fxLayer;
        /// <summary>The shelf over the table, under everything that stands or walks on it (the Big Wish hangs there).</summary>
        public WishBadge AddWishBadge() => WishBadge.Make(grid, itemsLayer.GetSiblingIndex());

        GameManager GM => GameManager.I;

        // ---------------------------------------------------------------- build
        public void Build(RectTransform area)
        {
            var catcher = area.gameObject.AddComponent<Image>();
            catcher.color = new Color(0, 0, 0, 0);

            // the wooden table the grid sits on
            var table = UIKit.Img("Table", area, ProcArt.Rounded, Theme.Table, true);
            table.rectTransform.At(new Vector2(0f, -6f), new Vector2(Cols * CS + 56f, Rows * CS + 56f));
            var tableTop = UIKit.Img("TableTop", area, ProcArt.Rounded, Theme.TableTop, true);
            tableTop.rectTransform.At(Vector2.zero, new Vector2(Cols * CS + 40f, Rows * CS + 40f));
            var cloth = UIKit.Img("Cloth", area, ProcArt.Rounded, Theme.Cloth, true);
            cloth.rectTransform.At(Vector2.zero, new Vector2(Cols * CS + 14f, Rows * CS + 14f));

            grid = UIKit.Rect("Grid", area).At(Vector2.zero, new Vector2(Cols * CS, Rows * CS));

            var cA = Theme.CellA;    // cells in the theme colours
            var cB = Theme.CellB;
            for (int r = 1; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
            {
                var cell = UIKit.Img("Cell", grid, ProcArt.Rounded, ((c + r) % 2 == 0) ? cA : cB, true);
                cell.rectTransform.At(CellPos(c, r), new Vector2(CS - 8f, CS - 8f));
            }
            BuildCounter();

            selector = UIKit.Img("Selector", grid, ProcArt.Frame, UIKit.Orange, true);
            selector.rectTransform.sizeDelta = new Vector2(CS + 2f, CS + 2f);
            selector.gameObject.SetActive(false);

            Glow = FeelFx.Make("Glow", grid);
            itemsLayer = UIKit.Rect("Items", grid).At(Vector2.zero, grid.sizeDelta);
            catsLayer = UIKit.Rect("Cats", grid).At(Vector2.zero, grid.sizeDelta);
            fxLayer = UIKit.Rect("FX", grid).At(Vector2.zero, grid.sizeDelta);
            Sparks = FeelFx.Make("Sparks", fxLayer);
            Ready = true;
        }

        void BuildCounter()
        {
            // a wooden shelf across the top row, with a darker front edge
            var mid = CellPos(Cols / 2, 0);
            var plank = UIKit.ImgArt("Counter", grid, ProcArt.BoardShelf, Color.white, true);
            plank.pixelsPerUnitMultiplier = 1.45f;   // a thinner front edge, so everything stands above it
            plank.rectTransform.At(mid + new Vector2(0f, -6f), new Vector2(Cols * CS - 6f, 134f));
            // soft shadows under the pot and the house, and the Master's cushion
            foreach (var c in new[] { PotCell, HouseCell })
            {
                var mat = UIKit.ImgArt("Mat", grid, ProcArt.Circle, new Color(0.25f, 0.13f, 0.06f, 0.28f));
                mat.rectTransform.At(CellPos(c) + new Vector2(0f, -40f), new Vector2(112f, 16f));
            }
            var cush = UIKit.ImgArt("Cushion", grid, ProcArt.Room("master_cushion"), Color.white);
            cush.rectTransform.At(CellPos(CushionCell) + new Vector2(-2f, -18f), new Vector2(126f, 60f));
            CushionRect = cush.rectTransform;
            // the Mini Apprentice's toy: a little red ball on a small rug
            var rug = UIKit.ImgArt("Rug", grid, ProcArt.Room("shop_rug"), Color.white);
            rug.rectTransform.At(ToyPos + new Vector2(4f, 0f), new Vector2(124f, 58f));
            ToyBall = UIKit.Img("ToyBall", grid, ProcArt.ToyBall, Color.white);
            ToyBall.rectTransform.At(ToyPos, new Vector2(46f, 46f));
        }

        // ---------------------------------------------------------------- geometry
        public static Vector2 CellPos(int c, int r) => new Vector2((c - (Cols - 1) / 2f) * CS, ((Rows - 1) / 2f - r) * CS);
        public static Vector2 CellPos(Vector2Int c) => CellPos(c.x, c.y);
        public static bool InBounds(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < Cols && c.y < Rows;

        public static Vector2Int LocalToCell(Vector2 lp) =>
            new Vector2Int(Mathf.FloorToInt(lp.x / CS + Cols / 2f), Mathf.FloorToInt(Rows / 2f - lp.y / CS));

        public static Vector2Int LocalToCellClamped(Vector2 lp)
        {
            var c = LocalToCell(lp);
            return new Vector2Int(Mathf.Clamp(c.x, 0, Cols - 1), Mathf.Clamp(c.y, 0, Rows - 1));
        }

        public bool ScreenToCell(Vector2 screen, out Vector2Int cell)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(grid, screen, UIKit.CameraOf(grid), out var lp);
            cell = LocalToCell(lp);
            return InBounds(cell);
        }

        // ---------------------------------------------------------------- queries
        public RectTransform ViewRect(Vector2Int c) { var v = ViewAt(c); return v ? v.rt : null; }

        /// <summary>Tapping an item makes the machine it comes from wiggle, so you know where to get more.</summary>
        public void PulseSource(string chain, Vector2Int from)
        {
            string src = Chains.SourceOf(chain);
            if (string.IsNullOrEmpty(src) || !FindFirst(d => d.chain == src, out var g) || g == from) return;
            var gv = ViewAt(g);
            if (gv) Tween.Punch(gv.rt, 0.18f, 0.35f);
            FX.Burst(fxLayer, CellPos(g), new Color(1f, 0.85f, 0.4f), 5);
        }

        public bool FindFirst(System.Func<ItemData, bool> pred, out Vector2Int cell)
        {
            foreach (var c in AllCells())
            {
                var d = data[c.x, c.y];
                if (d != null && pred(d)) { cell = c; return true; }
            }
            cell = new Vector2Int(-1, -1);
            return false;
        }

        /// <summary>Two equal, free ingredients that can be merged (for the tutorial).</summary>
        public bool FindPair(out Vector2Int a, out Vector2Int b)
        {
            foreach (var c1 in AllCells())
            {
                var d1 = data[c1.x, c1.y];
                if (d1 == null || d1.Locked || !Chains.IsIngredient(d1.chain) || d1.level >= Chains.MaxLevel(d1.chain)) continue;
                foreach (var c2 in AllCells())
                {
                    if (c2 == c1) continue;
                    var d2 = data[c2.x, c2.y];
                    if (d2 != null && !d2.Locked && d2.chain == d1.chain && d2.level == d1.level) { a = c1; b = c2; return true; }
                }
            }
            a = b = new Vector2Int(-1, -1);
            return false;
        }

        /// <summary>Free for a suggestion: no order waits for it and it is not kept for something else.</summary>
        bool Spare(Vector2Int c, HashSet<Vector2Int> kept)
        {
            var d = data[c.x, c.y];
            return d != null && !d.Locked && Chains.IsIngredient(d.chain) && !IsNeeded(c) && !kept.Contains(c) && !IsDragging(c);
        }

        public bool FindSpare(string chain, int level, HashSet<Vector2Int> kept, out Vector2Int cell)
        {
            foreach (var c in AllCells())
                if (Spare(c, kept) && data[c.x, c.y].chain == chain && data[c.x, c.y].level == level) { cell = c; return true; }
            cell = new Vector2Int(-1, -1);
            return false;
        }

        /// <summary>The highest pair of this kind (null: of any kind) up to this level that may be merged.</summary>
        public bool FindSparePair(string chain, int maxLevel, HashSet<Vector2Int> kept, out Vector2Int a, out Vector2Int b)
        {
            a = b = new Vector2Int(-1, -1);
            var seen = new Dictionary<(string, int), Vector2Int>();
            int best = 0;
            foreach (var c in AllCells())
            {
                if (!Spare(c, kept)) continue;
                var d = data[c.x, c.y];
                if ((chain != null && d.chain != chain) || d.level > maxLevel || d.level >= Chains.MaxLevel(d.chain) || d.level <= best) continue;
                if (!seen.TryGetValue((d.chain, d.level), out var other)) { seen[(d.chain, d.level)] = c; continue; }
                a = c; b = other;
                best = d.level;
            }
            return best > 0;
        }

        /// <summary>Two twins that nobody waits for and that do not lie side by side yet: the first one could go to the free
        /// cell `to` beside the other. Of several the shortest way.</summary>
        public bool FindApartPair(out Vector2Int from, out Vector2Int to)
        {
            from = to = new Vector2Int(-1, -1);
            int best = int.MaxValue;
            foreach (var a in AllCells())
            {
                if (!Playable(a) || !Spare(a, nobody)) continue;
                foreach (var b in AllCells())
                {
                    if (a == b || !Playable(b) || !Twins(a, b) || (a - b).sqrMagnitude <= 1) continue;
                    foreach (var side in sides)
                    {
                        int way = (b + side - a).sqrMagnitude;
                        if (way < best && Playable(b + side) && data[b.x + side.x, b.y + side.y] == null) { from = a; to = b + side; best = way; }
                    }
                }
            }
            return best < int.MaxValue;
        }

        /// <summary>Still true for the two cells found by FindApartPair?</summary>
        public bool Apart(Vector2Int from, Vector2Int to)
        {
            if (!Spare(from, nobody) || !Playable(to) || Get(to) != null) return false;
            foreach (var side in sides) if (InBounds(to + side) && to + side != from && Twins(from, to + side)) return true;
            return false;
        }

        static readonly Vector2Int[] sides = { Vector2Int.left, Vector2Int.right, Vector2Int.down, Vector2Int.up };
        static readonly HashSet<Vector2Int> nobody = new HashSet<Vector2Int>();

        bool Twins(Vector2Int a, Vector2Int b)
        {
            if (!Spare(b, nobody)) return false;
            var x = data[a.x, a.y];
            var y = data[b.x, b.y];
            return x.chain == y.chain && x.level == y.level && x.level < Chains.MaxLevel(x.chain);
        }

        /// <summary>An ingredient on the table that the pot would accept right now.</summary>
        public bool FindPotIngredient(ItemData pot, out Vector2Int cell)
        {
            cell = new Vector2Int(-1, -1);
            if (pot == null || pot.brew > 0) return false;
            int done = GM.TasksDone;
            bool hasMix = Recipes.ParseKey(pot.mix, out var mc, out var ml);
            foreach (var c in AllCells())
            {
                var d = data[c.x, c.y];
                if (d == null || d.Locked || !Chains.IsIngredient(d.chain)) continue;
                bool ok = hasMix ? Recipes.Match(mc, ml, d.chain, d.level, done) != null : Recipes.AnyUses(d.chain, d.level, done);
                if (ok) { cell = c; return true; }
            }
            return false;
        }
        public ItemData Get(Vector2Int c) => InBounds(c) ? data[c.x, c.y] : null;
        public ItemView ViewAt(Vector2Int c) => InBounds(c) ? views[c.x, c.y] : null;
        public bool IsDragging(Vector2Int c) { var v = ViewAt(c); return v != null && v.IsHeld; }

        /// <summary>True while the player is touching or dragging any item or cat.</summary>
        public bool AnyHeld
        {
            get
            {
                foreach (var v in views) if (v && v.IsHeld) return true;   // asked often: makes no garbage
                return GM.Cats != null && GM.Cats.AnyHeld;
            }
        }

        public IEnumerable<Vector2Int> AllCells()
        {
            for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                yield return new Vector2Int(c, r);
        }

        public List<Vector2Int> Cells(System.Func<ItemData, bool> pred)
        {
            var list = new List<Vector2Int>();
            foreach (var c in AllCells())
            {
                var d = data[c.x, c.y];
                if (d != null && pred(d) && !IsDragging(c)) list.Add(c);
            }
            return list;
        }

        public List<Vector2Int> EmptyCells()
        {
            var list = new List<Vector2Int>();
            foreach (var c in AllCells()) if (data[c.x, c.y] == null && Playable(c)) list.Add(c);
            return list;
        }

        public bool NearestEmpty(Vector2Int from, out Vector2Int best)
        {
            best = new Vector2Int(-1, -1);
            float bestD = float.MaxValue;
            foreach (var c in AllCells())
            {
                if (data[c.x, c.y] != null || !Playable(c)) continue;   // never onto the counter
                float d = (c - from).sqrMagnitude + Random.value * 0.1f;
                if (d < bestD) { bestD = d; best = c; }
            }
            return best.x >= 0;
        }

        /// <summary>A random free cell of the table (false when it is full).</summary>
        public bool RandomEmpty(out Vector2Int cell)
        {
            cell = new Vector2Int(-1, -1);
            int seen = 0;
            foreach (var c in AllCells())
                if (data[c.x, c.y] == null && Playable(c) && Random.Range(0, ++seen) == 0) cell = c;   // each free cell is equally likely
            return seen > 0;
        }

        /// <summary>Greedy match of order requirements against free (non-napping) items.</summary>
        public bool TryCollect(List<ReqSave> reqs, List<Vector2Int> outCells, List<bool> perReq)
        {
            var used = new HashSet<Vector2Int>();
            bool all = true;
            foreach (var req in reqs)
            {
                bool found = false;
                foreach (var c in AllCells())
                {
                    var d = data[c.x, c.y];
                    if (d == null || d.Locked || d.chain != req.chain || d.level != req.level) continue;
                    if (used.Contains(c) || IsDragging(c)) continue;
                    used.Add(c);
                    outCells?.Add(c);
                    found = true;
                    break;
                }
                perReq?.Add(found);
                all &= found;
            }
            return all;
        }

        HashSet<Vector2Int> neededCells = new HashSet<Vector2Int>();
        /// <summary>A waiting customer asks for the item here (it wears the green tick).</summary>
        public bool IsNeeded(Vector2Int c) => neededCells.Contains(c);

        public void MarkNeeded(HashSet<Vector2Int> cells)
        {
            neededCells = cells;
            foreach (var c in AllCells())
            {
                var v = views[c.x, c.y];
                if (v) v.SetNeeded(cells.Contains(c));
            }
        }

        // ---------------------------------------------------------------- mutation
        public ItemView Set(Vector2Int c, ItemData d, bool pop = false)
        {
            if (views[c.x, c.y]) Destroy(views[c.x, c.y].gameObject);
            views[c.x, c.y] = null;
            data[c.x, c.y] = d;
            if (d == null) return null;

            GM.Discover(d.chain, d.level);
            var rt = UIKit.Rect("Item", itemsLayer);
            var v = rt.gameObject.AddComponent<ItemView>();
            v.Init(this, c, d);
            rt.anchoredPosition = CellPos(c);
            views[c.x, c.y] = v;
            if (pop) Tween.Pop(rt);
            return v;
        }

        public void ClearAll()
        {
            foreach (var c in AllCells()) Set(c, null);
            HideSelector();
        }

        public void RefreshView(Vector2Int c)
        {
            var v = ViewAt(c);
            if (v) v.Refresh();
        }

        public void MoveItem(Vector2Int from, Vector2Int to, float dur, bool spin = false)
        {
            var d = data[from.x, from.y];
            var v = views[from.x, from.y];
            data[to.x, to.y] = d; views[to.x, to.y] = v;
            data[from.x, from.y] = null; views[from.x, from.y] = null;
            if (!v) return;
            v.cell = to;
            Tween.Move(v.rt, CellPos(to), dur);
            if (spin) Tween.Spin(v.rt, dur);
        }

        void Swap(Vector2Int a, Vector2Int b)
        {
            var da = data[a.x, a.y]; var va = views[a.x, a.y];
            var db = data[b.x, b.y]; var vb = views[b.x, b.y];
            data[a.x, a.y] = db; views[a.x, a.y] = vb;
            data[b.x, b.y] = da; views[b.x, b.y] = va;
            if (va) { va.cell = b; Tween.Move(va.rt, CellPos(b), 0.12f); }
            if (vb) { vb.cell = a; Tween.Move(vb.rt, CellPos(a), 0.18f); }
        }

        /// <summary>Spawn an item that flies from a board-local position into the destination cell.</summary>
        public void SpawnFromPos(Vector2 from, Vector2Int dst, ItemData item)
        {
            var v = Set(dst, item);
            v.rt.anchoredPosition = from;
            v.rt.localScale = Vector3.one * 0.3f;
            Tween.Move(v.rt, CellPos(dst), 0.3f);
            var tr = v.rt;
            Tween.Run(0.3f, t => { if (tr) tr.localScale = Vector3.one * Mathf.LerpUnclamped(0.3f, 1f, Tween.OutBack(t)); }, null, Tween.Key(tr, "s"));
        }

        public void SpawnFrom(Vector2Int src, Vector2Int dst, ItemData item) => SpawnFromPos(CellPos(src), dst, item);

        /// <summary>Remove an item, flying it to a world position (e.g. an order card).</summary>
        public void FlyAway(Vector2Int c, Vector3 worldTarget)
        {
            var v = views[c.x, c.y];
            data[c.x, c.y] = null; views[c.x, c.y] = null;
            if (Selected == c) Select(new Vector2Int(-1, -1));
            if (!v) return;
            v.Retire(Feel.GiveFly);
            var rt = v.rt;
            rt.SetParent(GM.Root, true);
            Vector3 from = rt.position;
            Tween.Run(Feel.GiveFly, t =>
            {
                if (!rt) return;
                float e = t * t * (3f - 2f * t);
                rt.position = Vector3.Lerp(from, worldTarget, e) + Vector3.up * Mathf.Sin(t * Mathf.PI) * Feel.GiveArc * GM.Root.lossyScale.y;
                rt.localScale = Vector3.one * Mathf.Lerp(1f, Feel.GiveShrink, e * e);   // small only when it is nearly there: one sees what is given
            }, () => { if (rt) Destroy(rt.gameObject); });
        }

        public void Remove(Vector2Int c) => RemoveWithShrink(c);

        void RemoveWithShrink(Vector2Int c)
        {
            var v = views[c.x, c.y];
            data[c.x, c.y] = null; views[c.x, c.y] = null;
            if (!v) return;
            v.Retire(0.2f);
            var tr = v.rt;
            Tween.Run(0.2f, t => { if (tr) tr.localScale = Vector3.one * (1f - t); }, () => { if (tr) Destroy(tr.gameObject); }, Tween.Key(tr, "s"));
        }

        // ---------------------------------------------------------------- selection
        public void Select(Vector2Int c)
        {
            Selected = c;
            var d = Get(c);
            if (d == null)
            {
                selector.gameObject.SetActive(false);
                GM.ShowInfo(null);
                return;
            }
            selector.gameObject.SetActive(true);
            selector.rectTransform.anchoredPosition = CellPos(c);
            GM.ShowInfo(d);
        }

        public void HideSelector()
        {
            Selected = new Vector2Int(-1, -1);
            if (selector) selector.gameObject.SetActive(false);
        }

        public void RefreshSelection()
        {
            if (Get(Selected) != null) Select(Selected);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (!e.dragging) Select(new Vector2Int(-1, -1));
        }

        /// <summary>Ghost bubbles may be dragged around the table (not a sleeping-kitten item or one the Mini Apprentice reserved).</summary>
        public static bool CanMoveBubble(ItemData d) => d != null && d.bubble && !d.nap && !d.reserved;

        // ---------------------------------------------------------------- input
        /// <summary>It cannot stay where it was dropped.</summary>
        void SlideBack(ItemView v, Vector2Int home)
        {
            Tween.Move(v.rt, CellPos(home), Feel.SlideBack);
            Feel.NotHere(v.rt);
        }

        public void OnItemDropped(ItemView v, Vector2 screen)
        {
            var from = v.cell;
            var a = data[from.x, from.y];
            if (a != null && !a.Locked && GM.IsOverStorage(screen))
            {
                if (!GM.TryStore(from)) SlideBack(v, from);
                return;
            }
            if (a != null && !a.Locked && GM.WishDrop(from, screen)) return;
            bool movable = a != null && (!a.Locked || CanMoveBubble(a));
            if (!movable || !ScreenToCell(screen, out var to))
            {
                SlideBack(v, from);
                return;
            }
            if (to == from)
            {
                Tween.Move(v.rt, CellPos(from), Feel.SlideBack);   // put down where it was: nothing to answer
                return;
            }
            if (a.bubble)
            {
                // a ghost bubble can be moved around (to a free cell, or swapping places), but not merged or used yet
                var bt = data[to.x, to.y];
                if (Playable(to) && (bt == null || (!bt.Locked && !Chains.IsStation(bt.chain) && !Chains.IsHouse(bt.chain))))
                {
                    if (bt == null) MoveItem(from, to, 0.08f); else Swap(from, to);
                    Select(to);
                    GM.OnBoardChanged();
                }
                else SlideBack(v, from);
                return;
            }
            // the counter: only the pot takes things (ingredients), nothing is put down there
            if (!Playable(to))
            {
                var tb = data[to.x, to.y];
                if (tb != null && Chains.IsStation(tb.chain) && Chains.IsIngredient(a.chain) && !tb.nap) { DropIntoPot(from, to); return; }
                SlideBack(v, from);
                if (tb == null) GM.Toast(L.T("Tezgaha eşya konmaz. Kazana malzeme atabilirsin."));
                return;
            }

            var b = data[to.x, to.y];
            if (b == null)
            {
                MoveItem(from, to, 0.08f);
                Select(to);
                GM.OnBoardChanged();
                return;
            }
            if (Chains.IsStation(b.chain) && Chains.IsIngredient(a.chain) && !b.nap)
            {
                DropIntoPot(from, to);
                return;
            }
            if (Chains.IsStation(b.chain) || Chains.IsHouse(b.chain) || Chains.IsStation(a.chain) || Chains.IsHouse(a.chain))
            {
                SlideBack(v, from);   // the pot and the house stay where they are
                return;
            }
            if (b.Locked)
            {
                SlideBack(v, from);
                GM.Toast(b.reserved ? L.T("Minik Çırak bunu kazana taşıyacak.") : b.bubble ? L.T("Önce baloncuğu aç! (Seçip alttaki düğmeye bas.)") : L.T("Orada bir yavru uyuyor! Önce dokunup okşa."));
                return;
            }
            if (a.chain == b.chain && a.level == b.level && Chains.IsIngredient(a.chain))
            {
                if (a.level < Chains.MaxLevel(a.chain)) { Merge(from, to); return; }
                GM.Toast(L.F("{0} zaten en üst seviyede!", a.Name));
            }
            Swap(from, to);
            Select(to);
            GM.OnBoardChanged();
        }

        public void OnItemClicked(ItemView v)
        {
            var c = v.cell;
            var d = data[c.x, c.y];
            if (d == null) return;
            if (d.nap) { GM.Cats.PetAt(c); return; }
            if (d.bubble) { Tween.Punch(v.rt, 0.12f, 0.25f); return; }
            if (Chains.IsGenerator(d.chain)) { UseGenerator(c); return; }
            if (Chains.IsStation(d.chain)) { TapPot(c); return; }
            if (Chains.IsHouse(d.chain)) { Tween.Punch(v.rt, 0.1f, 0.2f); GM.Cats.TapHouse(c); return; }
            Tween.Punch(v.rt, 0.1f, 0.2f);
            PulseSource(d.chain, c);
        }

        void UseGenerator(Vector2Int c)
        {
            var gen = data[c.x, c.y];
            var v = ViewAt(c);
            if (!NearestEmpty(c, out var e))
            {
                GM.Toast(L.T("Masa dolu! Birleştir ya da sat."));
                if (v) Tween.Punch(v.rt, 0.08f, 0.2f);
                return;
            }
            if (!GM.TrySpendEnergy(1)) return;
            int level = Generators.Roll(GM.GeneratorLevel(gen.chain));
            if (v) Tween.Punch(v.rt, 0.15f, 0.25f);
            Sfx.Play("spawn", level > 1 ? 1.25f : 1f);
            string drop = null;
            if (GM.Ftue && (drop = FirstSteps.Drop(gen.chain, GM.Stat("drop_" + gen.chain))) != null) { GM.AddStat("drop_" + gen.chain); level = 1; }   // the first taps give what the first customers want
            SpawnFrom(c, e, new ItemData(drop ?? GeneratorDrop(gen.chain), level) { own = Economy.Units(level) });
            GM.AddStat("tap");
            GM.FirstSec("first_tap_sec");
            // the Kara Kazan sometimes bubbles over: a second thing for free
            if (gen.chain == Chains.KaraKazan && Random.value < Generators.KaraKazanDouble && NearestEmpty(c, out var e2))
            {
                int extra = Generators.Roll(GM.GeneratorLevel(gen.chain));
                SpawnFrom(c, e2, new ItemData(GeneratorDrop(gen.chain), extra) { own = Economy.Units(extra) });
            }
            GM.OnBoardChanged();
            GM.Tut?.Notify("spawn");
        }

        /// <summary>Which ingredient a machine gives: Garden Basket catnip/fish, Pantry milk/yarn, Kara Kazan magic.</summary>
        static string GeneratorDrop(string gen)
        {
            if (gen == Chains.Kazan) return Random.value < 0.5f ? Chains.Ot : Chains.Mantar;
            if (gen == Chains.Sandik) return Random.value < 0.5f ? Chains.Kristal : Chains.Ag;
            return Chains.Sihir;
        }

        /// <summary>The star Mini Apprentice set the item it carried onto its twin at `to`: they merge there.</summary>
        public bool MergeCarriedInto(Vector2Int to, ItemData carried)
        {
            var t = Get(to);
            if (carried == null || t == null || t.Locked || t.nap || t.bubble || t.chain != carried.chain || t.level != carried.level) return false;
            if (t.level >= Chains.MaxLevel(t.chain)) return false;
            var tv = views[to.x, to.y];
            data[to.x, to.y] = null; views[to.x, to.y] = null;
            if (tv) Destroy(tv.gameObject);
            var nd = new ItemData(carried.chain, carried.level + 1) { own = carried.own + t.own };
            Set(to, nd);
            Feel.Merged(this, to, nd, true);
            GM.AddStat("merge");
            GM.OnBoardChanged();
            return true;
        }

        /// <summary>The star Mini Apprentice taps a cauldron or chest (costs the player's energy). False if it can't.</summary>
        public bool BotUseGenerator(Vector2Int c)
        {
            var gen = Get(c);
            if (gen == null || !Chains.IsGenerator(gen.chain) || !NearestEmpty(c, out _) || GM.Energy < 1) return false;
            UseGenerator(c);
            return true;
        }

        /// <summary>The star Mini Apprentice takes a finished potion out of the pot. False if there is no room.</summary>
        public bool BotCollectPotion(Vector2Int c)
        {
            var pot = Get(c);
            if (pot == null || !Chains.IsStation(pot.chain) || !pot.BrewReady || !NearestEmpty(c, out _)) return false;
            CollectPotion(c);
            return true;
        }

        /// <summary>The dropped one is no thing any more, only a picture that slips into its twin.</summary>
        static void SlipInto(ItemView v, Vector2Int to)
        {
            if (!v) return;
            if (Motion.Calm) { Destroy(v.gameObject); return; }
            v.Retire(Feel.MergeMeet);
            var rt = v.rt;
            rt.SetAsLastSibling();
            Vector2 a = rt.anchoredPosition, b = CellPos(to);
            Tween.Run(Feel.MergeMeet, t =>
            {
                if (!rt) return;
                rt.anchoredPosition = Vector2.Lerp(a, b, t);
                rt.localScale = Vector3.one * Mathf.Lerp(1f, 0.7f, t);
                v.Alpha = 1f - t * t;
            }, () => { if (rt) Destroy(rt.gameObject); }, Tween.Key(rt, "m"));
        }

        void Merge(Vector2Int from, Vector2Int to)
        {
            var a = data[from.x, from.y];
            var fv = views[from.x, from.y];
            data[from.x, from.y] = null; views[from.x, from.y] = null;

            var nd = new ItemData(a.chain, a.level + 1) { own = a.own + data[to.x, to.y].own };
            Set(to, nd);
            SlipInto(fv, to);
            Feel.Merged(this, to, nd);
            Select(to);
            TrySpawnBubble(to, nd);
            GM.AddStat("merge");
            if (nd.level == Chains.MaxLevel(nd.chain))
                GM.Toast(L.F("Harika! {0} - en üst seviye!", nd.Name), UIKit.Orange);
            GM.FirstSec("first_merge_sec");
            GM.OnBoardChanged();
            GM.Tut?.Notify("merge");
        }

        public void SellSelected()
        {
            var c = Selected;
            var d = Get(c);
            if (d == null || d.Locked) return;
            int price;
            if (Chains.IsIngredient(d.chain)) price = d.level;
            else if (Chains.IsPotion(d.chain)) price = PotionSellPrice(d.level);
            else return;
            GM.AddGold(price);
            Sfx.Play("coin", 0.9f, 0.6f);
            GM.Toast(L.F("{0} satıldı: +{1} altın", d.Name, price));
            RemoveWithShrink(c);
            Select(new Vector2Int(-1, -1));
            GM.OnBoardChanged();
        }

        // ---------------------------------------------------------------- alchemy cauldron
        public static int PotionSellPrice(int id) { var r = Recipes.Get(id); return r == null ? 1 : r.Gold / 4; }

        void ConsumeInto(Vector2Int from, Vector2Int pot)
        {
            var v = views[from.x, from.y];
            data[from.x, from.y] = null; views[from.x, from.y] = null;
            if (Selected == from) HideSelector();
            if (!v) return;
            v.Retire(0.22f);
            var tr = v.rt;
            tr.SetParent(itemsLayer, true);
            Tween.Move(tr, CellPos(pot) + new Vector2(0f, 20f), 0.18f);
            Tween.Run(0.22f, t => { if (tr) tr.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.2f, t); }, () => { if (tr) Destroy(tr.gameObject); }, Tween.Key(tr, "s"));
        }

        void DropIntoPot(Vector2Int from, Vector2Int potCell)
        {
            var a = data[from.x, from.y];
            var pot = data[potCell.x, potCell.y];
            var v = views[from.x, from.y];
            int done = GM.TasksDone;
            if (!GM.PotLit)
            {
                SlideBack(v, from);
                GM.PotIsCold();
                return;
            }
            if (pot.brew > 0)
            {
                SlideBack(v, from);
                GM.Toast(pot.BrewReady ? L.T("İksir hazır! Önce kazana dokunup al.") : L.T("Kazan kaynıyor, biraz bekle."));
                return;
            }
            if (string.IsNullOrEmpty(pot.mix))
            {
                if (!Recipes.AnyUses(a.chain, a.level, done))
                {
                    SlideBack(v, from);
                    GM.Toast(L.F("{0} hiçbir tarifte yok. Kazanı seçip 'Tarifler'e bak.", a.Name));
                    return;
                }
                pot.mix = Recipes.Key(a.chain, a.level);
                pot.own = a.own;
                Sfx.Play("spawn", 0.8f);
                ConsumeInto(from, potCell);
                var partners = Recipes.PartnersOf(a.chain, a.level, done);
                var names = new List<string>();
                foreach (var r in partners)
                {
                    bool isA = r.aChain == a.chain && r.aLevel == a.level;
                    names.Add(Chains.Name(isA ? r.bChain : r.aChain, isA ? r.bLevel : r.aLevel));
                }
                GM.Toast(L.F("Kazana {0} girdi. Şimdi ekle: {1}", a.Name, string.Join(L.T(" ya da "), names)), new Color(0.85f, 0.7f, 1f), 4f);
            }
            else
            {
                Recipes.ParseKey(pot.mix, out var mc, out var ml);
                var r = Recipes.Match(mc, ml, a.chain, a.level, done);
                if (r == null)
                {
                    SlideBack(v, from);
                    GM.Toast(L.F("Bu ikisi karışmaz! {0} için başka bir eş lazım.", Chains.Name(mc, ml)));
                    return;
                }
                pot.mix = "";
                pot.brew = r.id;
                pot.brewUntil = System.DateTime.UtcNow.Ticks + System.TimeSpan.FromSeconds(r.seconds).Ticks;
                pot.readyNotified = false;
                Sfx.Play("brew");
                ConsumeInto(from, potCell);
                FX.Burst(fxLayer, CellPos(potCell), ProcArt.PotionColor(r.id), 12);
                GM.Toast(L.F("{0} kaynamaya başladı! ({1} sn)", r.Name, r.seconds), new Color(0.85f, 0.7f, 1f));
            }
            RefreshView(potCell);
            var pv = ViewAt(potCell);
            if (pv) Tween.Punch(pv.rt, 0.15f, 0.3f);
            Select(potCell);
            GM.OnBoardChanged();
            GM.Tut?.Notify("pot");
        }

        /// <summary>
        /// Put an ingredient that is not on the table (the Mini Apprentice carried it) into the pot.
        /// First one waits in the pot, the matching second one starts the brew. False if the pot can't take it.
        /// </summary>
        public bool FeedPot(Vector2Int potCell, string chain, int level, int own = 0)
        {
            var pot = Get(potCell);
            if (pot == null || !Chains.IsStation(pot.chain) || pot.brew > 0) return false;
            int done = GM.TasksDone;
            if (string.IsNullOrEmpty(pot.mix))
            {
                if (!Recipes.AnyUses(chain, level, done)) return false;
                pot.mix = Recipes.Key(chain, level);
                pot.own = own;
                Sfx.Play("spawn", 0.8f);
            }
            else
            {
                Recipes.ParseKey(pot.mix, out var mc, out var ml);
                var r = Recipes.Match(mc, ml, chain, level, done);
                if (r == null) return false;
                pot.mix = "";
                pot.brew = r.id;
                pot.brewUntil = System.DateTime.UtcNow.Ticks + System.TimeSpan.FromSeconds(r.seconds).Ticks;
                pot.readyNotified = false;
                Sfx.Play("brew");
                FX.Burst(fxLayer, CellPos(potCell), ProcArt.PotionColor(r.id), 12);
                GM.Toast(L.F("Minik Çırak malzemeleri koydu: {0} kaynamaya başladı! ({1} sn)", r.Name, r.seconds), new Color(0.85f, 0.7f, 1f));
            }
            RefreshView(potCell);
            var pv = ViewAt(potCell);
            if (pv) Tween.Punch(pv.rt, 0.15f, 0.3f);
            GM.OnBoardChanged();
            return true;
        }

        void TapPot(Vector2Int c)
        {
            var pot = data[c.x, c.y];
            var v = ViewAt(c);
            if (pot.BrewReady) { CollectPotion(c); return; }
            if (!GM.PotLit) { if (v) Tween.Punch(v.rt, 0.06f, 0.2f); GM.PotIsCold(); return; }
            if (v) Tween.Punch(v.rt, 0.1f, 0.2f);
            if (pot.brew == 0 && string.IsNullOrEmpty(pot.mix)) GM.Toast(L.T("Kazana iki malzeme sürükle, iksir kaynasın! Tarifler için kazanı seç."));
        }

        void CollectPotion(Vector2Int c)
        {
            var pot = data[c.x, c.y];
            if (!NearestEmpty(c, out var e)) { GM.Toast(L.T("Masa dolu! İksire yer aç.")); return; }
            var r = Recipes.Get(pot.brew);
            pot.brew = 0;
            pot.brewUntil = 0;
            pot.readyNotified = false;
            SpawnFrom(c, e, new ItemData(Chains.Iksir, r != null ? r.id : 1));
            GM.AddStat("potion");
            Sfx.Play("pop", 1.3f);
            FX.Burst(fxLayer, CellPos(e), ProcArt.PotionColor(r != null ? r.id : 1), 12);
            RefreshView(c);
            Select(e);
            GM.OnBoardChanged();
        }

        /// <summary>Info-panel button for the selected cauldron.</summary>
        public void PotAction()
        {
            var c = Selected;
            var pot = Get(c);
            if (pot == null || !Chains.IsStation(pot.chain)) return;
            if (pot.BrewReady) { CollectPotion(c); return; }
            if (pot.Brewing)
            {
                int price = Recipes.SkipPrice(pot.brewUntil - System.DateTime.UtcNow.Ticks);
                if (!GM.TrySpendGold(price)) return;
                pot.brewUntil = System.DateTime.UtcNow.Ticks;
                RefreshView(c);
                CollectPotion(c);
                return;
            }
            if (!string.IsNullOrEmpty(pot.mix))
            {
                // take the waiting ingredient back out
                if (!NearestEmpty(c, out var e)) { GM.Toast(L.T("Masa dolu!")); return; }
                Recipes.ParseKey(pot.mix, out var mc, out var ml);
                pot.mix = "";
                SpawnFrom(c, e, new ItemData(mc, ml) { own = pot.own });
                RefreshView(c);
                Select(c);
                GM.OnBoardChanged();
                return;
            }
            GM.OpenRecipes();
            GM.Tut?.Notify("recipes");
        }

        /// <summary>Older saves have no cauldron yet: put one on the counter.</summary>
        public void EnsurePot()
        {
            foreach (var d in AllCells()) if (data[d.x, d.y] != null && Chains.IsStation(data[d.x, d.y].chain)) return;
            if (data[PotCell.x, PotCell.y] != null) Evict(PotCell);
            if (data[PotCell.x, PotCell.y] == null) Set(PotCell, new ItemData(Chains.Simya, 1), true);
        }

        /// <summary>
        /// Saves from before the counter: move the pot and the house to their places on the counter and
        /// bring anything else that sat in the top row down onto the table (or the storage, or sell it).
        /// </summary>
        public void ArrangeCounter()
        {
            if (FindFirst(d => Chains.IsStation(d.chain), out var pc) && pc != PotCell) MoveToCounter(pc, PotCell);
            if (FindFirst(d => Chains.IsHouse(d.chain), out var hc) && hc != HouseCell) MoveToCounter(hc, HouseCell);
            for (int x = 0; x < Cols; x++)
            {
                var c = new Vector2Int(x, 0);
                var d = data[c.x, c.y];
                if (d == null) continue;
                if ((c == PotCell && Chains.IsStation(d.chain)) || (c == HouseCell && Chains.IsHouse(d.chain))) continue;
                Evict(c);
            }
        }

        void MoveToCounter(Vector2Int from, Vector2Int to)
        {
            if (data[to.x, to.y] != null) Evict(to);
            if (data[to.x, to.y] != null) return;   // could not make room (should not happen)
            MoveItem(from, to, 0.01f);
        }

        /// <summary>Clear a counter cell: its item goes to the nearest free table cell, else storage, else it is sold.</summary>
        public void Evict(Vector2Int c)
        {
            var d = data[c.x, c.y];
            if (d == null) return;
            d.nap = false;
            if (NearestEmpty(c, out var e)) { MoveItem(c, e, 0.01f); return; }
            if (Chains.IsSpecial(d.chain))
            {
                // a machine is never lost: an ingredient makes room for it (that one goes to storage or is sold)
                foreach (var t in AllCells())
                {
                    var td = data[t.x, t.y];
                    if (!Playable(t) || td == null || td.Locked || !Chains.IsIngredient(td.chain)) continue;
                    Set(t, null);
                    Stash(td);
                    MoveItem(c, t, 0.01f);
                    return;
                }
                return;   // nothing to swap with: leave it where it is
            }
            Set(c, null);
            if (!d.bubble) Stash(d);
        }

        void Stash(ItemData d)
        {
            if (GM.Storage.Count < GM.StorageSlots) GM.Storage.Add(new ItemData(d.chain, d.level) { own = d.own });
            else GM.AddGold(Chains.Value(d.level));
        }

        // ---------------------------------------------------------------- ghost bubbles
        float bubbleCheck;

        void TrySpawnBubble(Vector2Int from, ItemData merged)
        {
            if (!Chains.IsIngredient(merged.chain) || Random.value > Bubbles.Chance(merged.level)) return;
            if (!NearestEmpty(from, out var e)) return;
            var b = new ItemData(merged.chain, merged.level)
            {
                bubble = true,
                bubbleUntil = System.DateTime.UtcNow.Ticks + System.TimeSpan.FromSeconds(Bubbles.Seconds).Ticks
            };
            SpawnFromPos(CellPos(from), e, b);
            Sfx.Play("bubble");
            FX.Burst(fxLayer, CellPos(e), new Color(0.75f, 0.9f, 1f), 8);
            GM.Toast(L.F("Bir hayalet baloncuk belirdi! İçindeki {0} {1} sn boyunca senin olabilir.", b.Name, (int)Bubbles.Seconds), new Color(0.7f, 0.9f, 1f), 4f);
        }

        /// <summary>Test helper: force a bubble next to the middle of the table.</summary>
        public void DebugSpawnBubble()
        {
            TrySpawnBubbleForced(new Vector2Int(Cols / 2, Rows / 2), new ItemData(Chains.RandomIngredient(), 2));
        }

        void TrySpawnBubbleForced(Vector2Int from, ItemData merged)
        {
            if (!NearestEmpty(from, out var e)) return;
            var b = new ItemData(merged.chain, merged.level)
            {
                bubble = true,
                bubbleUntil = System.DateTime.UtcNow.Ticks + System.TimeSpan.FromSeconds(Bubbles.Seconds).Ticks
            };
            Set(e, b, true);
        }

        public void OpenBubble(Vector2Int c)
        {
            var d = Get(c);
            if (d == null || !d.bubble) return;
            if (!GM.TrySpendGold(Bubbles.Price(d.level))) return;
            d.bubble = false;
            Sfx.Play("bubble", 1.3f);
            RefreshView(c);
            var v = ViewAt(c);
            if (v) Tween.Pop(v.rt, 0.35f);
            FX.Burst(fxLayer, CellPos(c), new Color(0.75f, 0.9f, 1f), 12);
            GM.Toast(L.F("{0} baloncuktan çıktı!", d.Name));
            Select(c);
            GM.OnBoardChanged();
        }

        /// <summary>"Patlat": pop a ghost bubble right away to free its cell.</summary>
        public void PopBubble(Vector2Int c)
        {
            var d = Get(c);
            if (d == null || !d.bubble) return;
            FX.Burst(fxLayer, CellPos(c), new Color(0.75f, 0.9f, 1f), 10);
            Sfx.Play("bubble", 0.7f);
            RemoveWithShrink(c);
            Select(new Vector2Int(-1, -1));
            GM.Toast(L.T("Pof! Baloncuğu patlattın, yer açıldı."));
            GM.OnBoardChanged();
        }

        void Update()
        {
            if (!Ready) return;
            bubbleCheck -= Time.unscaledDeltaTime;
            if (bubbleCheck > 0f) return;
            bubbleCheck = 0.25f;
            long now = System.DateTime.UtcNow.Ticks;
            bool changed = false;
            foreach (var c in AllCells())
            {
                var pd = data[c.x, c.y];
                if (pd != null && pd.brew > 0 && !pd.readyNotified && pd.brewUntil <= now)
                {
                    pd.readyNotified = true;
                    Sfx.Play("ready");
                    RefreshView(c);
                    FX.Burst(fxLayer, CellPos(c), ProcArt.PotionColor(pd.brew), 10);
                    GM.Toast(L.F("{0} hazır! Kazana dokun.", Chains.Name(Chains.Iksir, pd.brew)), new Color(0.85f, 0.7f, 1f));
                }
            }
            foreach (var c in AllCells())
            {
                var d = data[c.x, c.y];
                if (d == null || !d.bubble || d.bubbleUntil > now) continue;
                FX.Burst(fxLayer, CellPos(c), new Color(0.75f, 0.9f, 1f), 10);
                bool sel = Selected == c;
                RemoveWithShrink(c);
                if (sel) Select(new Vector2Int(-1, -1));
                changed = true;
            }
            if (changed)
            {
                GM.Toast(L.T("Pof! Baloncuk uçup gitti."));
                Sfx.Play("bubble", 0.7f);
                GM.OnBoardChanged();
            }
            else
            {
                var sd = Get(Selected);
                if (sd != null && (sd.bubble || sd.brew > 0)) GM.ShowInfo(sd); // live countdown
            }
        }

        // ---------------------------------------------------------------- save
        public void WriteSave(List<CellSave> list)
        {
            list.Clear();
            foreach (var c in AllCells())
            {
                var d = data[c.x, c.y];
                if (d == null) continue;
                list.Add(new CellSave { x = c.x, y = c.y, chain = d.chain, level = d.level, nap = d.nap, cd = d.cd, bubble = d.bubble, bubbleUntil = d.bubbleUntil, mix = d.mix, brew = d.brew, brewUntil = d.brewUntil, cats = d.cats, catCols = d.catCols, own = d.own });
            }
        }

        public void ReadSave(List<CellSave> list)
        {
            ClearAll();
            foreach (var s in list)
            {
                var c = new Vector2Int(s.x, s.y);
                // cats used to live on the grid in the first prototype; they walk freely now
                if (!InBounds(c) || string.IsNullOrEmpty(s.chain) || s.chain == Chains.Kedi) continue;
                if (s.bubble && s.bubbleUntil <= System.DateTime.UtcNow.Ticks) continue; // popped while away
                var item = new ItemData(s.chain, s.level) { nap = s.nap, bubble = s.bubble, bubbleUntil = s.bubbleUntil, mix = s.mix ?? "", brew = s.brew, brewUntil = s.brewUntil, own = s.own, cats = s.cats, catCols = (s.catCols ?? "").PadRight(s.cats, '0') };   // houses from before colours: orange kittens
                item.readyNotified = item.BrewReady; // finished while away: no extra toast on load
                Set(c, item);
            }
        }
    }

    /// <summary>Little particle bursts made of sparkle images.</summary>
    public static class FX
    {
        const int CalmCount = 4;
        const float CalmWay = 0.45f;

        public static void Burst(RectTransform layer, Vector2 pos, Color color, int count = 7)
        {
            bool calm = Motion.Calm;   // a few that glow near the place and do not whirl
            if (calm) count = Mathf.Min(count, CalmCount);
            for (int i = 0; i < count; i++)
            {
                var img = UIKit.Img("Spark", layer, ProcArt.Sparkle, color);
                var rt = img.rectTransform;
                float size = Random.Range(22f, 40f);
                rt.At(pos, new Vector2(size, size));
                float ang = (i / (float)count) * Mathf.PI * 2f + Random.value * 0.5f;
                var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                float dist = Random.Range(70f, 120f) * (calm ? CalmWay : 1f);
                Tween.Run(Random.Range(0.4f, 0.6f), t =>
                {
                    if (!rt) return;
                    float e = Tween.OutCubic(t);
                    rt.anchoredPosition = pos + dir * dist * e;
                    rt.localScale = Vector3.one * (1f - t * 0.7f);
                    if (!calm) rt.localEulerAngles = new Vector3(0, 0, t * 180f);
                    var c = color; c.a = 1f - t; img.color = c;
                }, () => { if (rt) Object.Destroy(rt.gameObject); });
            }
        }
    }
}
