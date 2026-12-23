namespace KaraPati
{
    /// <summary>
    /// The first hour of a new game: one new thing at a time. Which button joins after which repair, what the first
    /// customers want and what the first taps give. Only games that carry the flag follow it: a save without it
    /// (every game begun before this list existed) has all its buttons, always.
    /// </summary>
    public static class FirstSteps
    {
        public const string Flag = "ftue_v2";          // in the hints of a new game

        // number of finished repairs from which on each thing may come
        public const int PlayAt = 1;                   // "Dükkânı Aç" and the progress bar
        public const int KittensAt = 2;                // the first kitten, through the window that was just wiped
        public const int FireAt = 4;                   // the fire is lit in the story: the alchemy pot works
        public const int LowEnergy = 15;               // the "+" beside the energy
        public const int FewCells = 6;                 // the storage box

        /// <summary>The order in which the home screen's buttons come, one per visit.</summary>
        public static readonly string[] Order = { "clues", "friendbook", "daily", "event", "album", "chapters", "tower", "achievements", "usta", "gameroom" };

        public static int TasksFor(string id)
        {
            switch (id)
            {
                case "clues": return 3;
                case "friendbook": return 4;
                case "daily": return 5;
                case "event": case "album": return 6;
                case "chapters": case "tower": case "achievements": case "usta": return 8;   // the end of chapter 1
                default: return 0;
            }
        }

        /// <summary>What the first three customers want: the pair that lies ready, one tap on the basket, one on the pantry.</summary>
        public static readonly ReqSave[] Orders =
        {
            new ReqSave { chain = Chains.Ot, level = 2 },
            new ReqSave { chain = Chains.Mantar, level = 2 },
            new ReqSave { chain = Chains.Ag, level = 2 },
        };

        static readonly string[] basket = { Chains.Mantar, Chains.Ot, Chains.Ot }, pantry = { Chains.Ag, Chains.Kristal };

        /// <summary>What the first taps on a machine give (null: chance decides).</summary>
        public static string Drop(string machine, int tap)
        {
            var list = machine == Chains.Kazan ? basket : machine == Chains.Sandik ? pantry : null;
            return list != null && tap < list.Length ? list[tap] : null;
        }
    }
}
