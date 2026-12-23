using UnityEngine;

namespace KaraPati
{
    /// <summary>
    /// How the four big moments of the table feel: one place each. Curves, sounds, sparkles and vibration are set here and
    /// nowhere else; the game only says what happened. Everything is only shown: the table and the purse have already
    /// changed before a picture moves, so nothing here ever makes the player wait. Ask <see cref="Motion.Calm"/> before
    /// adding a shake: the tweens are already calm by themselves.
    /// </summary>
    public static class Feel
    {
        // ------------------------------------------------------------------ times in seconds, sizes as a part of the picture
        // merging: happens hundreds of times, so it is over after a quarter of a second at most
        public const float MergeMeet = 0.08f;                    // the dropped one slips into its twin
        const float MergeTime = 0.2f, MergeTimeHigh = 0.25f;     // the new one swells up and settles
        const float MergeFrom = 0.8f, MergeFromCalm = 0.94f;
        const float MergePeak = 1.1f, MergePeakHigh = 1.15f;
        const float MergeSquash = 0.09f;                         // wider and flatter, then the other way round
        const float MergeRise = 0.45f;                           // this part of the time it grows, the rest it settles
        const int HighLevel = 4, MagicLevel = 6;
        const int Sparks = 4, SparksHigh = 7, SparksCalm = 3;
        const float SparkTime = 0.4f, SparkWay = 78f, SparkWayHigh = 104f, SparkWayCalm = 46f, SparkSize = 30f;
        const float GlowTime = 0.3f, GlowSize = 210f, GlowSizeHigh = 270f, GlowAlpha = 0.6f;
        const float CircleTime = 0.5f, CircleSize = 236f, CircleTurn = 70f, CircleAlpha = 0.9f;   // the magic circle of the highest level
        // serving
        public const float GiveFly = 0.38f, GiveArc = 80f, GiveShrink = 0.42f;   // the things fly to the customer
        const float TakeSwell = 0.1f, TakeSwellHard = 0.15f, TakeTime = 0.22f;   // the customer has them
        const int SparksHard = 8;
        const float PayWait = 0.4f, PayGap = 0.05f, PayFly = 0.42f;              // coins and seals fly to their counters
        const float PayArc = -80f, PaySpread = 46f, PaySize = 26f, PaySizeEnd = 52f;   // they come up from below, not across the number; small at first: they do not hide the happy face
        const int Coins = 3, CoinsHard = 5, Seals = 3;
        public const float CounterSwell = 0.15f, CounterTime = 0.18f;            // a counter gets something
        // refusing
        const float RefuseSwell = 0.06f, RefuseTime = 0.2f;
        const float LackSwell = 0.15f, LackTime = 0.5f;          // the picture of what is missing, twice: "this one!"
        const int LackTimes = 2;
        public const float SlideBack = 0.15f;
        const float NoTurn = 7f, NoTime = 0.3f, NoSwellCalm = 0.04f;             // the thing shakes its head: degrees
        // vibration in milliseconds; 0: none (how often at most: Vibration.Gap)
        const int BuzzMerge = 12, BuzzMergeHigh = 20, BuzzServed = 20, BuzzHard = 28, BuzzWish = 40;

        // ------------------------------------------------------------------ sounds: a second one for a moment goes in here
        const float MergePitch = 0.85f, MergePitchStep = 0.1f;   // higher merges sound brighter
        static void SoundMerged(int level) => Sfx.Play("pop", MergePitch + MergePitchStep * level);
        static void SoundServed(bool hard) => Sfx.Play("coin");
        static void SoundWish() => Sfx.Play("levelup");
        static void SoundRefused() => Sfx.Play("error");

        static readonly Color Warm = new Color(1f, 0.9f, 0.55f), Candle = new Color(1f, 0.8f, 0.36f);   // blue or white light would only make the pale cells dirty

        // ------------------------------------------------------------------ the moments
        /// <summary>Two things became one. <paramref name="made"/> already lies at <paramref name="at"/> and can be used.
        /// <paramref name="byCat"/>: a cat did it, the hand of the player feels nothing.</summary>
        public static void Merged(BoardController table, Vector2Int at, ItemData made, bool byCat = false)
        {
            bool high = made.level >= HighLevel, calm = Motion.Calm;
            var view = table.ViewAt(at);
            if (view) Grow(view.Icon, high);
            SoundMerged(made.level);
            if (!byCat) Vibration.Pulse(high ? BuzzMergeHigh : BuzzMerge);

            var color = ProcArt.ChainColor(made.chain);
            var pos = BoardController.CellPos(at);
            table.Glow.Play(new FeelFx.Shot { sprite = ProcArt.GlowSprite, color = Fade(Candle, GlowAlpha), from = pos, to = pos,
                size = GlowSize * 0.6f, sizeEnd = high ? GlowSizeHigh : GlowSize, time = GlowTime, fade = true });
            if (made.level >= MagicLevel)
                table.Glow.Play(new FeelFx.Shot { sprite = ProcArt.MagicCircle, color = Fade(color, CircleAlpha), from = pos, to = pos,
                    size = CircleSize * (calm ? 1f : 0.5f), sizeEnd = CircleSize, turn = calm ? 0f : CircleTurn, time = CircleTime, fade = true });
            Burst(table.Sparks, pos, color, high ? SparksHigh : Sparks, high ? SparkWayHigh : SparkWay);
        }

        /// <summary>An order was given; <paramref name="gold"/> and <paramref name="seals"/> go into the purse in the same moment
        /// (its happy hop is a pose of the order panel). <paramref name="customer"/>: the one who got it.</summary>
        public static void Served(RectTransform customer, bool hard, int gold, int seals)
        {
            Vibration.Pulse(hard ? BuzzHard : BuzzServed);
            var gm = GameManager.I;
            var at = (Vector2)gm.Root.InverseTransformPoint(customer.position);
            Tween.Run(GiveFly, _ => { }, () => Took(customer, at, hard));
            if (Motion.Calm) { SoundServed(hard); return; }   // the counters answer at once
            Pay(gm, at, false, gold, Mathf.Min(gold, hard ? CoinsHard : Coins), hard);
            Pay(gm, at, true, seals, Mathf.Min(seals, Seals), hard);
        }

        /// <summary>A coin or a seal has reached its counter.</summary>
        public static void Paid(in FeelFx.Shot piece, RectTransform icon)
        {
            if (piece.first) SoundServed(piece.hard);
            Counted(icon);
        }

        /// <summary>A Big Wish came true.</summary>
        public static void WishDone()
        {
            SoundWish();
            Vibration.Pulse(BuzzWish);
        }

        /// <summary>Something cannot be done: no money, no energy, not open yet. <paramref name="what"/>: what was touched, if it should answer.</summary>
        public static void NotAllowed(Transform what = null)
        {
            SoundRefused();
            if (what) Tween.Punch(what, RefuseSwell, RefuseTime);
        }

        /// <summary>There is not enough of something: its picture at the top answers.</summary>
        public static void Missing(RectTransform icon)
        {
            SoundRefused();
            Tween.Swell(icon, LackSwell, LackTimes, LackTime);
        }

        /// <summary>A thing was dropped where it cannot go and slides back to its place. Silent: the line at the bottom says why.</summary>
        public static void NotHere(RectTransform item)
        {
            var view = item ? item.GetComponent<ItemView>() : null;
            if (!view) return;
            var icon = view.Icon;
            if (Motion.Calm) { Tween.Punch(icon, NoSwellCalm, NoTime); return; }
            Tween.Run(NoTime, t => { if (icon) icon.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * Mathf.PI * 4f) * NoTurn * (1f - t)); }, null, Tween.Key(icon, "r"));
        }

        /// <summary>A number in the purse went up.</summary>
        public static void Counted(RectTransform icon)
        {
            if (icon) Tween.Punch(icon, CounterSwell, CounterTime);
        }

        // ------------------------------------------------------------------ parts
        /// <summary>Swells up a little too far, squashed like dough, and settles. Only the picture: the thing itself can be taken at once.</summary>
        static void Grow(RectTransform icon, bool high)
        {
            float peak = high ? MergePeakHigh : MergePeak;
            bool calm = Motion.Calm;
            Tween.Run(high ? MergeTimeHigh : MergeTime, t =>
            {
                if (!icon) return;
                if (calm) { icon.localScale = Vector3.one * Mathf.Lerp(MergeFromCalm, 1f, Tween.OutCubic(t)); return; }
                float s = t < MergeRise ? Mathf.Lerp(MergeFrom, peak, Tween.OutCubic(t / MergeRise)) : Mathf.Lerp(peak, 1f, Mathf.SmoothStep(0f, 1f, (t - MergeRise) / (1f - MergeRise)));
                float q = Mathf.Sin(t * Mathf.PI * 2f) * (1f - t) * MergeSquash;
                icon.localScale = new Vector3(s * (1f + q), s * (1f - q), 1f);
            }, null, Tween.Key(icon, "s"));
        }

        static void Burst(FeelFx layer, Vector2 pos, Color color, int count, float way)
        {
            bool calm = Motion.Calm;   // a few that glow near the place and do not whirl
            if (calm) { count = Mathf.Min(count, SparksCalm); way = SparkWayCalm; }
            float turn = Random.value * Mathf.PI;
            for (int i = 0; i < count; i++)
            {
                float a = turn + i * Mathf.PI * 2f / count + Random.Range(-0.25f, 0.25f);
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float size = SparkSize * Random.Range(0.8f, 1.25f);
                layer.Play(new FeelFx.Shot { sprite = ProcArt.Sparkle, color = color, from = pos + dir * (way * 0.35f), to = pos + dir * (way * Random.Range(0.85f, 1.15f)),
                    size = size, sizeEnd = size * 0.35f, turn = calm ? 0f : 120f, time = SparkTime * Random.Range(0.85f, 1f), fade = true });
            }
        }

        static void Took(RectTransform customer, Vector2 at, bool hard)
        {
            if (customer) Tween.Punch(customer, hard ? TakeSwellHard : TakeSwell, TakeTime);
            if (hard && GameManager.I) Burst(GameManager.I.PurseFx, at, Warm, SparksHard, SparkWayHigh);
        }

        /// <summary>So many pictures carry this amount from the customer to its counter, each its part.</summary>
        static void Pay(GameManager gm, Vector2 from, bool seals, int amount, int pieces, bool hard)
        {
            for (int i = 0; i < pieces; i++)
            {
                float side = pieces > 1 ? i / (pieces - 1f) - 0.5f : 0f;
                gm.PayFlies(new FeelFx.Shot { sprite = seals ? ProcArt.Stamp : ProcArt.Coin, color = Color.white, from = from + new Vector2(side * PaySpread * 2f, 0f), to = gm.CounterAt(seals),
                    size = PaySize, sizeEnd = PaySizeEnd, arc = PayArc, ease = true, wait = PayWait + (seals ? i + 1 : i) * PayGap, time = PayFly,
                    seals = seals, first = !seals && i == 0, hard = hard, amount = amount * (i + 1) / pieces - amount * i / pieces });
            }
        }

        static Color Fade(Color c, float alpha) { c.a = alpha; return c; }
    }
}
