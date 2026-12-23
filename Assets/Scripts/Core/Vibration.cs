using System;
using UnityEngine;

namespace KaraPati
{
    /// <summary>
    /// Very short buzzes, on from the start, with a switch of their own in the settings (kept on this device). Only
    /// <see cref="Feel"/> asks for one. Android only: a browser and a computer have nothing to shake with, there the switch
    /// is not even shown.
    /// </summary>
    public static class Vibration
    {
        const string PrefKey = "karapati_vibration_on";
        /// <summary>At least so many seconds from one buzz to the next: never more than four in a second.</summary>
        public const float Gap = 0.25f;

        public static bool On { get; private set; } = true;
        static float last = float.NegativeInfinity;

#if UNITY_EDITOR
        /// <summary>The tests put a pretended phone in here; it gets the milliseconds.</summary>
        public static Action<int> Pretend;
        public static bool Can => Pretend != null;
        static void Buzz(int ms) => Pretend(ms);
#elif UNITY_ANDROID
        static bool looked;
        static AndroidJavaObject motor;   // null: this device has none

        /// <summary>Is there something in this device that can vibrate?</summary>
        public static bool Can { get { Look(); return motor != null; } }

        static void Look()
        {
            if (looked) return;
            looked = true;
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    var found = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    if (found != null && found.Call<bool>("hasVibrator")) motor = found;
                }
            }
            catch (Exception) { motor = null; }
        }

        static void Buzz(int ms)
        {
            // VibrationEffect needs Android 8 (API 26), which is the oldest one the game runs on
            try
            {
                using (var effects = new AndroidJavaClass("android.os.VibrationEffect"))
                using (var effect = effects.CallStatic<AndroidJavaObject>("createOneShot", (long)ms, -1))
                    motor.Call("vibrate", effect);
            }
            catch (Exception)
            {
                motor = null;   // it does not work here: quiet from now on
            }
        }

        /// <summary>Never called. Unity puts the permission VIBRATE into the Android manifest because this stands here; a buzz
        /// of its own lasts half a second, far too long for a merge.</summary>
        [UnityEngine.Scripting.Preserve]
        static void AsksForPermission() => Handheld.Vibrate();
#else
        public static bool Can => false;
        static void Buzz(int ms) { }
#endif

        /// <summary>Read at every start of the game.</summary>
        public static void Load() => On = Prefs.GetInt(PrefKey, 1) == 1;

        public static void SetOn(bool on)
        {
            On = on;
            Prefs.SetInt(PrefKey, on ? 1 : 0);
            Prefs.Save();
        }

        /// <summary>One buzz, unless it is switched off or the last one was only just now.</summary>
        public static void Pulse(int ms)
        {
            if (!On || ms <= 0 || !Can) return;
            float now = Time.unscaledTime;
            if (now >= last && now - last < Gap) return;   // the clock starts again with every start of the game, in the editor this number stays
            last = now;
            Buzz(ms);
        }
    }
}
