namespace KaraPati
{
    /// <summary>
    /// The setting "Reduce motion": off at first, kept on this device. When it is on, nothing shakes, springs or bobs;
    /// everything that tells the player something stays (a picture, a ring, a tick, a small swelling).
    /// </summary>
    public static class Motion
    {
        const string PrefKey = "karapati_calm_motion";

        public static bool Calm { get; private set; }

        /// <summary>Multiply what only sways, shakes or hops for fun with this: 1, or 0 when the player wants it calm.</summary>
        public static float Sway => Calm ? 0f : 1f;

        /// <summary>Read at every start of the game.</summary>
        public static void Load() => Calm = Prefs.GetInt(PrefKey, 0) == 1;

        public static void SetCalm(bool on)
        {
            Calm = on;
            Prefs.SetInt(PrefKey, on ? 1 : 0);
            Prefs.Save();
        }
    }
}
