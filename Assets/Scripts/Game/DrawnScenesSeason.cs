using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>Who stands in the scenes of chapters 10-12, and what they do when a task is finished.</summary>
    public static partial class DrawnScenes
    {
        delegate void Reaction(string task, Action<bool, bool> then);

        /// <summary>The names of the three pond frogs, left to right: also their pictures (pond_frog_NAME_closed / _open).</summary>
        public static readonly string[] PondFrogs = { "chubby", "tall", "spotted" };

        static Action<float> Frogs(RectTransform root, Func<string, Spot> find)
        {
            Action<float> all = null;
            for (int i = 0; i < PondFrogs.Length; i++)
                all += Breathe(Stand("Frog" + (i + 1), root, ProcArt.Room("pond_frog_" + PondFrogs[i] + "_closed"), find("frog" + (i + 1))), i * 1.1f);
            return all;
        }

        // ------------------------------------------------------------------ chapter 10
        static Action<float> Library(RectTransform root, Func<string, Spot> find, Dictionary<string, RectTransform> fx, Reaction react, out Image cat)
        {
            var owl = Stand("Owl", root, ProcArt.Customer("baykus", true), find("owl"));
            P("Desk", root, ProcArt.Room("library_desk"), Color.white, At(find("desk")), Size(find("desk")));   // he sits behind it
            var feri = Stand("Feri", root, ProcArt.Folk("feri_happy"), find("feri"));
            var prince = Stand("Prince", root, ProcArt.Customer("kurbaga", true), find("prince"));
            cat = Stand("KaraPati", root, ProcArt.SideCat(0, 4), find("cat"));

            // the page on the rug: torn, sewn, clean
            var page = P("Page", root, null, Color.white, At(find("page")), Size(find("page")));
            string[] steps = { "u_parca", "u_dikis", "u_is" }, looks = { "torn", "sewn", "clean" };
            var done = new bool[steps.Length];
            void Look()
            {
                int last = Array.LastIndexOf(done, true);
                page.gameObject.SetActive(last >= 0);
                if (last >= 0) page.sprite = ProcArt.Room("page_small_" + looks[last]);
            }
            for (int i = 0; i < steps.Length; i++)
            {
                int n = i;
                react(steps[i], (on, live) => { done[n] = on; Look(); if (live) Tween.Pop(page.transform, 0.3f); });
            }
            react("u_prens", (on, live) =>
            {
                if (!live) return;
                // it goes over to him, he looks at it, and back it goes
                var rt = page.rectTransform;
                Vector2 a = At(find("page")), b = At(find("u_prens")) + new Vector2(-86f, 70f);
                Sfx.Play("page");
                Tween.Run(1.5f, t =>
                {
                    if (!rt) return;
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t < 0.6f ? t / 0.32f : (1f - t) / 0.32f));
                    rt.anchoredPosition = Vector2.Lerp(a, b, k) + new Vector2(0f, Mathf.Sin(k * Mathf.PI) * 60f);
                    rt.localScale = Vector3.one * (1f + 0.35f * k);
                }, null, Tween.Key(rt, "m"));
                Tween.Run(0.55f, t => { }, () => { if (!prince) return; Tween.Punch(prince.transform, 0.14f, 0.4f); Sfx.Note("croak", 1f); });
            });
            return Breathe(owl, 0.4f) + Breathe(feri, 0.7f) + Breathe(prince, 1.9f);
        }

        // ------------------------------------------------------------------ chapter 11
        static Action<float> Pond(RectTransform root, Func<string, Spot> find, Dictionary<string, RectTransform> fx, Reaction react, out Image cat)
        {
            var feri = Stand("Feri", root, ProcArt.Folk("feri_happy"), find("feri"));
            var life = Frogs(root, find);
            var golge = Stand("Golge", root, ProcArt.GolgeHappy, find("golge"));
            var prince = Stand("Prince", root, ProcArt.Customer("kurbaga", true), find("prince"));
            cat = Stand("KaraPati", root, ProcArt.SideCat(0, 4), find("cat"));

            // the name over his door is text of the game, never part of the picture
            var sign = UIKit.TxtRaw("Sign", fx["g_ev"], L.T("Vırak"), 30, UIKit.Cream);
            sign.fontStyle = FontStyle.Bold;
            sign.rectTransform.At(At(find("sign")), Size(find("sign")));

            react("g_damla", (on, live) =>
            {
                if (!live) return;
                // the biggest magic of the season, and then: the same frog in the same place
                Vector2 at = prince.rectTransform.anchoredPosition + new Vector2(0f, 50f);
                Sfx.Play("levelup", 1.1f);
                Color[] light = { new Color(0.6f, 1f, 0.85f), new Color(1f, 0.85f, 0.5f), new Color(0.85f, 0.6f, 1f) };
                for (int i = 0; i < light.Length; i++)
                {
                    int n = i;
                    Tween.Run(0.01f + i * 0.22f, t => { }, () =>
                    {
                        if (!root) return;
                        HomeScreen.Shine(root, at, 520f + n * 160f, light[n], 0.7f);
                        FX.Burst(root, at, light[n], 16);
                    });
                }
                Tween.Run(0.45f, t => { }, () => { if (root) HomeScreen.Puff(root, at); });
            });
            return life + Breathe(feri, 0.7f) + Breathe(golge, 0f) + Breathe(prince, 1.9f);
        }

        // ------------------------------------------------------------------ chapter 12
        static readonly Vector2 DanceFloor = new Vector2(12f, -300f);

        static Action<float> Ballroom(RectTransform root, Func<string, Spot> find, Dictionary<string, RectTransform> fx, Reaction react, out Image cat)
        {
            // the clock runs again: its pendulum swings behind the glass
            P("ClockBox", fx["s_saat"], ProcArt.Room("ballroom_clockbox"), Color.white, new Vector2(-26f, -74f), new Vector2(36f, 114f));
            var hang = find("pendulum");
            var pendulum = P("Pendulum", fx["s_saat"], ProcArt.Room("ballroom_pendulum"), Color.white, Vector2.zero, Size(hang)).rectTransform;
            pendulum.pivot = new Vector2(0.5f, 1f - 4f / 142f);
            pendulum.anchoredPosition = At(hang);

            var countess = Stand("Countess", root, ProcArt.Customer("kontes", true), find("kontes"));
            var prince = Stand("Prince", root, ProcArt.Customer("kurbaga", false), find("prince"));
            var feri = Stand("Feri", root, ProcArt.Folk("feri_happy"), find("feri"));
            var life = Frogs(root, find);
            var kp = cat = Stand("KaraPati", root, ProcArt.SideCat(0, 4), find("cat"));
            react("s_tac", (on, live) =>
            {
                prince.sprite = ProcArt.Customer("kurbaga", on);
                if (live) Tween.Punch(prince.transform, 0.12f, 0.35f);
            });

            bool dance = false;
            float since = 0f, last = 0f;
            react("s_vals", (on, live) =>
            {
                dance = on;
                since = live ? 0f : 10f;
                if (!on)
                {
                    countess.rectTransform.anchoredPosition = Feet(find("kontes"));
                    prince.rectTransform.anchoredPosition = Feet(find("prince"));
                    countess.rectTransform.localEulerAngles = prince.rectTransform.localEulerAngles = Vector3.zero;
                }
                if (!live) return;
                HomeScreen.Shine(root, At(find("chandelier")) + new Vector2(0f, 20f), 760f, new Color(1f, 0.85f, 0.5f), 2.4f);
                // the glasses play the waltz once more
                var tune = TaskActions.Get("s_vals").tune;
                float[] pitch = { 1f, 1.2599f, 1.4983f };
                for (int i = 0; i < tune.Length; i++)
                {
                    int n = i;
                    Tween.Run(0.1f + i * 0.45f, t => { }, () => { if (root && root.gameObject.activeInHierarchy) Sfx.Note("glass", pitch[tune[n]]); });
                }
            });
            life += t =>
            {
                float dt = Mathf.Clamp(t - last, 0f, 0.1f);
                last = t;
                pendulum.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * 3.1f) * 6f);
                if (!dance) return;
                since += dt;
                float k = Mathf.SmoothStep(0f, 1f, since / 0.8f), turn = t * 1.5f;   // they walk to the middle, then sway hand in hand, side by side: neither hides the other's face
                Vector2 round = new Vector2(62f, Mathf.Sin(turn) * 12f), sway = new Vector2(Mathf.Sin(turn * 2f) * 6f, 0f), hop = sway + new Vector2(0f, Mathf.Abs(Mathf.Sin(t * 5f)) * 14f);
                countess.rectTransform.anchoredPosition = Vector2.Lerp(Feet(find("kontes")), DanceFloor - round + hop, k);
                prince.rectTransform.anchoredPosition = Vector2.Lerp(Feet(find("prince")), DanceFloor + round + hop, k);
                float tilt = Mathf.Sin(turn * 2f) * 5f * k;
                countess.rectTransform.localEulerAngles = prince.rectTransform.localEulerAngles = new Vector3(0f, 0f, -tilt);
                feri.rectTransform.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * 2.5f) * 3f);
                kp.rectTransform.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * 2.5f + 1f) * 3f);
            };
            return life + Breathe(countess, 0.3f) + Breathe(prince, 1.9f) + Breathe(feri, 0.7f);
        }
    }
}
