using System.Collections.Generic;
using UnityEngine;

namespace KaraPati
{
    /// <summary>The next useful thing to do on the table: what Kara Pati shows when she is tapped. It only looks, it changes nothing.</summary>
    public struct NextJob
    {
        /// <summary>In this order: the first one that is possible counts.</summary>
        public enum Kind { Give, Potion, Merge, Brew, MergeAny, Source, TableFull, Rest }

        public Kind kind;
        public Vector2Int from, to;   // cells: what to drag and where to; for a single thing only "to"
        public string chain;          // Source: the kind of ingredient that is missing
        public RectTransform button;  // Give

        static readonly Vector2Int None = new Vector2Int(-1, -1);

        public static NextJob Find(GameManager gm)
        {
            var table = gm.Board;
            var job = new NextJob { from = None, to = None };
            job.button = gm.Orders.GiveNow();
            if (job.button) { job.kind = Kind.Give; return job; }

            bool room = table.EmptyCells().Count > 0;
            table.FindFirst(d => Chains.IsStation(d.chain), out var potCell);
            var pot = table.Get(potCell);
            if (room && pot != null && pot.BrewReady) { job.kind = Kind.Potion; job.to = potCell; return job; }

            // what the orders still miss; for a potion its two ingredients, and those that lie ready are kept for it
            gm.Orders.StillMissing(out var needs, out var potions);
            var kept = new HashSet<Vector2Int>();
            Vector2Int feed = None;
            bool potFree = pot != null && pot.brew == 0 && gm.PotLit;
            foreach (var r in potions)
            {
                if (pot != null && pot.brew == r.id) continue;   // it is cooking already
                string mix = pot?.mix ?? "";
                bool started = mix.Length > 0, ours = mix == Recipes.Key(r.aChain, r.aLevel) || mix == Recipes.Key(r.bChain, r.bLevel);
                for (int side = 0; side < 2; side++)
                {
                    string chain = side == 0 ? r.aChain : r.bChain;
                    int level = side == 0 ? r.aLevel : r.bLevel;
                    if (mix == Recipes.Key(chain, level)) continue;   // waits in the pot
                    if (table.FindSpare(chain, level, kept, out var c))
                    {
                        kept.Add(c);
                        if (feed == None && potFree && (!started || ours)) feed = c;
                    }
                    else needs.Add(new ReqSave { chain = chain, level = level });
                }
            }

            foreach (var n in needs)
                if (table.FindSparePair(n.chain, n.level - 1, kept, out job.from, out job.to)) { job.kind = Kind.Merge; return job; }
            if (feed != None) { job.kind = Kind.Brew; job.from = feed; job.to = potCell; return job; }
            if (table.FindSparePair(null, int.MaxValue, kept, out job.from, out job.to)) { job.kind = Kind.MergeAny; return job; }

            if (!room) { job.kind = Kind.TableFull; return job; }
            if (gm.Energy < 1) { job.kind = Kind.Rest; return job; }
            job.kind = Kind.Source;
            foreach (var n in needs)
            {
                string source = Chains.SourceOf(n.chain);
                if (!table.FindFirst(d => d.chain == source, out job.to)) continue;
                job.chain = n.chain;
                return job;
            }
            table.FindFirst(d => d.chain == Chains.Kazan, out job.to);
            job.chain = Chains.Ot;
            return job;
        }
    }
}
