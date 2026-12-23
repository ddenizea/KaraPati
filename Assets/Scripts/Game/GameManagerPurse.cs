using UnityEngine;

namespace KaraPati
{
    /// <summary>Coins and seals on their way to the counters at the top. They are in the purse (and in the save) from the first
    /// moment; only the number on the screen waits for the picture.</summary>
    public partial class GameManager
    {
        int goldComing, sealsComing;

        /// <summary>The layer over the counters on which they fly.</summary>
        public FeelFx PurseFx { get; private set; }

        int ShownGold => Mathf.Max(0, Gold - goldComing);
        int ShownStamps => Mathf.Max(0, Stamps - sealsComing);

        void BuildPurse()
        {
            PurseFx = FeelFx.Make("Purse", Root);
            PurseFx.Landed += PaidIn;
        }

        /// <summary>The place of a counter's picture, on that layer.</summary>
        public Vector2 CounterAt(bool seals)
        {
            var icon = seals ? stampIcon : goldIcon;
            return Root.InverseTransformPoint(icon.TransformPoint(icon.rect.center));
        }

        public void PayFlies(in FeelFx.Shot piece)
        {
            if (piece.seals) sealsComing += piece.amount; else goldComing += piece.amount;
            PurseFx.Play(piece);
        }

        void PaidIn(FeelFx.Shot piece)
        {
            if (piece.seals) sealsComing -= piece.amount; else goldComing -= piece.amount;
            RefreshHud();
            Feel.Paid(piece, piece.seals ? stampIcon : goldIcon);
        }
    }
}
