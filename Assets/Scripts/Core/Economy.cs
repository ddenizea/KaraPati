using System;
using UnityEngine;

namespace KaraPati
{
    /// <summary>
    /// The numbers of the balance in one place (Docs/DengeSayilari.md): energy, Paw Seals, the first five orders of a day,
    /// bowls, the Night Basket, the Big Wish, and what the seals of an older save are worth. The prices of the
    /// repairs stand with the repairs in <see cref="Story"/>.
    /// </summary>
    public static class Economy
    {
        // energy
        public const int EnergyStart = 100, EnergyPerLevel = 8, EnergyCap = 200;
        public static int MaxEnergy(int level) => Mathf.Min(EnergyCap, EnergyStart + (level - 1) * EnergyPerLevel);

        // seals of an order
        static readonly int[] seals = { 1, 1, 2, 3, 5, 8 };   // ingredient level 1..6
        public const int PotionExtra = 1, MagicExtra = 1, BestFriendExtra = 1, CountessExtra = 2;
        public static int Seals(int level) => seals[Mathf.Clamp(level, 1, seals.Length) - 1];

        /// <summary>A potion pays what its two ingredients pay, and one more. Magic inside it gives nothing extra.</summary>
        public static int PotionSeals(Recipe r) => r == null ? 1 : Seals(r.aLevel) + Seals(r.bLevel) + PotionExtra;

        /// <summary>Work in an item, counted in level 1 ingredients.</summary>
        public static int Units(int level) => 1 << (level - 1);

        // the first five orders of a day
        public const int FiveOrders = 5, FiveSeals = 6, FiveFromTask = 16;

        // what customers ask for
        public const float HardChance = 0.12f;     // one level 6 item
        public const int HardFrom = 24;            // orders served before the first hard one
        public const int NormalUnits = 24;         // an ordinary order is never more work than this

        // Kara Pati's bowls: both empty, both filled
        public const int BowlEnergy = 20, BowlsPerDay = 2;

        // the Night Basket
        public const int NightMinutes = 30, NightMax = 6, NightLevel = 2, NightFromTask = 32, NightFreeCells = 8;

        /// <summary>How often the Master brings something a waiting customer needs.</summary>
        public const float ScentChance = 0.6f;

        // what a visiting kitten likes to do: gold more for the first order (calico), seconds less for the potion (grey)
        public const int HabitLuck = 5, HabitBrewSeconds = 5;
        // the Big Wish
        public const int WishUnits = 128, WishSeals = 60, WishFrom = 20, WishGap = 10, WishBasket = 3;

        /// <summary>What the repairs cost before the balance pass.</summary>
        static readonly int[] oldCost =
        {
            1, 2, 2, 3, 2, 3, 3, 4,
            2, 2, 3, 3, 4, 3, 3, 5,
            3, 3, 4, 3, 4, 4, 5, 5,
            3, 4, 4, 4, 5, 4, 5, 6,
            4, 4, 5, 5, 5, 5, 6, 6,
            4, 5, 5, 6, 6, 6, 7, 8,
            5, 5, 6, 6, 6, 7, 7, 8,
            5, 6, 6, 7, 7, 7, 8, 8,
            5, 6, 7, 7, 8, 8, 8, 9,
            6, 6, 7, 7, 7, 7, 8, 8,
            6, 7, 7, 7, 8, 8, 8, 9,
            7, 7, 8, 8, 8, 8, 9, 9,
        };

        /// <summary>The seals of a save from before the new prices: they still pay for the same repairs as before.</summary>
        public static int Convert(int seals, int tasksDone)
        {
            int left = seals, sum = 0, i = tasksDone;
            while (i < oldCost.Length && left >= oldCost[i]) { left -= oldCost[i]; sum += Story.TaskAt(i).cost; i++; }
            sum += i < oldCost.Length ? (left * Story.TaskAt(i).cost + oldCost[i] - 1) / oldCost[i] : left;
            return Mathf.Max(seals, sum);
        }

        /// <summary>How many ingredients the cats found between two moments (UTC ticks).</summary>
        public static int NightItems(long from, long now)
        {
            long n = (now - from) / TimeSpan.FromMinutes(NightMinutes).Ticks;
            return n <= 0 ? 0 : (int)Math.Min(NightMax, n);
        }
    }
}
