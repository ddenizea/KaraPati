using UnityEngine;

namespace KaraPati
{
    /// <summary>
    /// How the four big moments of the table feel: one place each. Curves, sounds, sparkles and (later) vibration are set
    /// here and nowhere else; the game only says what happened. Ask <see cref="Motion.Calm"/> before adding a shake: the
    /// tweens and the sparkles are already calm by themselves.
    /// </summary>
    public static class Feel
    {
        // merging
        const float MergePitch = 0.85f, MergePitchStep = 0.1f;   // higher merges sound brighter
        const int Sparks = 7, SparksHigh = 12, HighLevel = 4;
        // refusing
        const float RefuseSwell = 0.06f, RefuseTime = 0.2f;

        /// <summary>Two things became one: by the player's hand or by a cat's. <paramref name="made"/> already lies at <paramref name="at"/>.</summary>
        public static void Merged(BoardController table, Vector2Int at, ItemData made)
        {
            var view = table.ViewRect(at);
            if (view) Tween.Pop(view);
            Sfx.Play("pop", MergePitch + MergePitchStep * made.level);
            FX.Burst(table.FxLayer, BoardController.CellPos(at), ProcArt.ChainColor(made.chain), made.level >= HighLevel ? SparksHigh : Sparks);
        }

        /// <summary>An order was given. <paramref name="customer"/>: the one who got it (its happy hop is a pose of the order panel).</summary>
        public static void Served(RectTransform customer, bool hard)
        {
            Sfx.Play("coin");
        }

        /// <summary>A Big Wish came true.</summary>
        public static void WishDone()
        {
            Sfx.Play("levelup");
        }

        /// <summary>Something cannot be done: no money, no energy, not open yet. <paramref name="what"/>: what was touched, if it should answer.</summary>
        public static void NotAllowed(Transform what = null)
        {
            Sfx.Play("error");
            if (what) Tween.Punch(what, RefuseSwell, RefuseTime);
        }

        /// <summary>A thing was dropped where it cannot go and slides back to its place. Silent: the line at the bottom says why.</summary>
        public static void NotHere(RectTransform item)
        {
        }
    }
}
