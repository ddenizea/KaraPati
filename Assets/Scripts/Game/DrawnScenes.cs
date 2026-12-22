using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// Chapters 2-6 from drawn pictures: the "before" room with one soft-edged patch of the "after" room per story task.
    /// Tools/scene-cut/cut.js makes the pictures and Rooms/NAME_cuts.json, which says where every patch, target and
    /// glow goes. Build returns null when a scene has no pictures; the caller then uses the old code shapes.
    /// </summary>
    public static class DrawnScenes
    {
        [Serializable] class Cut { public string id; public float x, y, w, h, tx, ty; }
        [Serializable] class Spot { public string id; public float x, y, w, h; }
        [Serializable] class Cuts { public Cut[] patches; public Spot[] spots; }

        static readonly string[] names = { "", "cellar", "garden", "town", "ktower", "realm" };
        static readonly Vector2 SceneSize = new Vector2(1020f, 940f);

        class Glow { public Image img; public float alpha, speed, phase; }

        static Image P(string name, Transform parent, Sprite s, Color c, Vector2 pos, Vector2 size)
        {
            var img = UIKit.ScenePart(name, parent, s, c, size);
            img.rectTransform.At(pos, size);
            return img;
        }

        public static ChapterScene Build(int chapter, RectTransform root, Action<Image> catHook)
        {
            string name = names[chapter];
            var bg = ProcArt.Room(name + "_bg");
            var text = Resources.Load<TextAsset>("Rooms/" + name + "_cuts");
            if (!bg || !text) return null;
            var cuts = JsonUtility.FromJson<Cuts>(text.text);
            foreach (var c in cuts.patches) if (!ProcArt.Room(name + "_" + c.id)) return null;

            var cs = new ChapterScene { root = root };
            var pulses = new List<Glow>();
            var fx = new Dictionary<string, RectTransform>();   // lights and small moving things that belong to a finished task

            P("Bg", root, bg, Color.white, Vector2.zero, SceneSize);
            var patches = cs.patches;
            foreach (var c in cuts.patches)
                patches[c.id] = P("Patch_" + c.id, root, ProcArt.Room(name + "_" + c.id), Color.white, new Vector2(c.x, c.y), new Vector2(c.w, c.h));
            foreach (var c in cuts.patches)
            {
                var group = UIKit.Rect("Fx_" + c.id, root).At(Vector2.zero, SceneSize);
                fx[c.id] = group;
                // the game bursts stars at the target; the patch itself must not move, its edges would show
                cs.targets[c.id] = UIKit.Rect("Target_" + c.id, root).At(new Vector2(c.tx, c.ty), new Vector2(10f, 10f));
                var patch = patches[c.id];
                bool known = false, shown = false;
                cs.apply[c.id] = on =>
                {
                    if (known && on == shown) return;
                    bool fade = known && on && !cs.byHand && root.gameObject.activeInHierarchy;
                    known = true;
                    shown = on;
                    patch.gameObject.SetActive(on);
                    group.gameObject.SetActive(on);
                    patch.color = fade ? new Color(1f, 1f, 1f, 0f) : Color.white;
                    if (fade) Tween.Run(0.5f, t => { if (patch) patch.color = new Color(1f, 1f, 1f, t); });
                };
            }

            IEnumerable<Spot> Spots(string id) { foreach (var s in cuts.spots) if (s.id == id) yield return s; }
            void Pulse(string task, string spot, Color c, float speed)
            {
                foreach (var s in Spots(spot))
                    pulses.Add(new Glow { img = P("Glow", fx[task], ProcArt.GlowSprite, c, new Vector2(s.x, s.y), new Vector2(s.w, s.h)), alpha = c.a, speed = speed, phase = pulses.Count * 1.7f });
            }
            foreach (var g in cuts.spots) if (g.w <= 0f) Debug.LogWarning(name + "_cuts: spot without a size: " + g.id);

            Action<float> life = null;
            switch (chapter)
            {
                case 1:
                    cs.dimColor = new Color(0.02f, 0.01f, 0.05f, 1f);
                    Pulse("kapi", "door", new Color(1f, 0.8f, 0.4f, 0.14f), 1.2f);
                    Pulse("mum", "candle", new Color(1f, 0.75f, 0.35f, 0.34f), 6f);
                    Pulse("zincir", "chest", new Color(1f, 0.85f, 0.4f, 0.16f), 1.6f);
                    Pulse("daire", "circle", new Color(0.75f, 0.45f, 1f, 0.3f), 1.8f);
                    Pulse("ayna", "mirror", new Color(0.8f, 0.6f, 1f, 0.1f), 1.3f);
                    break;
                case 2:
                    cs.dimColor = new Color(0.02f, 0.03f, 0.12f, 1f);
                    Pulse("b_fener", "lantern", new Color(1f, 0.85f, 0.4f, 0.34f), 2.2f);
                    Pulse("b_kadran", "dial", new Color(1f, 0.9f, 0.5f, 0.34f), 1.5f);
                    Pulse("b_kadran", "moon", new Color(1f, 0.95f, 0.7f, 0.22f), 0.9f);
                    life = Fireflies(fx["b_fener"]) + Eyes(fx["b_fener"], Spots("eyes"));
                    break;
                case 3:
                    cs.dimColor = new Color(0.06f, 0.03f, 0.1f, 1f);
                    Pulse("k_lamba", "lamp", new Color(1f, 0.8f, 0.4f, 0.34f), 1.7f);
                    Pulse("k_ev", "window", new Color(1f, 0.85f, 0.45f, 0.2f), 1.1f);
                    Pulse("k_saat", "clock", new Color(1f, 0.95f, 0.7f, 0.18f), 1.3f);
                    Pulse("k_can", "bell", new Color(1f, 0.85f, 0.4f, 0.4f), 2.4f);
                    life = Residents(root, Spots("ghost"));
                    break;
                case 4:
                    cs.dimColor = new Color(0.02f, 0.02f, 0.08f, 1f);
                    Pulse("t_kure", "ball", new Color(0.65f, 0.65f, 1f, 0.36f), 1.5f);
                    Pulse("t_kazan", "pot", new Color(0.85f, 0.45f, 1f, 0.24f), 2f);
                    Pulse("t_kazan", "fire", new Color(1f, 0.65f, 0.25f, 0.3f), 6f);
                    Pulse("t_pencere", "moon", new Color(1f, 0.95f, 0.7f, 0.26f), 1f);
                    Pulse("t_gecit", "portal", new Color(0.8f, 0.4f, 1f, 0.34f), 2.5f);
                    life = Bubbles(fx["t_kazan"], Spots("bubble"));
                    break;
                default:
                    cs.dimColor = new Color(0.08f, 0.02f, 0.12f, 1f);
                    Pulse("d_fener", "lamp", new Color(1f, 0.6f, 0.9f, 0.34f), 1.9f);
                    Pulse("d_ayna", "mirror", new Color(0.85f, 0.75f, 1f, 0.24f), 1.3f);
                    Pulse("d_yol", "paw", new Color(0.6f, 0.9f, 1f, 0.3f), 1.6f);
                    Pulse("d_eve", "ring", new Color(1f, 0.8f, 0.7f, 0.07f), 1.4f);
                    life = Golge(cs, root, id => { foreach (var s in cuts.spots) if (s.id == id) return s; return null; });
                    break;
            }

            foreach (var s in Spots("cat"))
            {
                var cat = P("KaraPati", root, ProcArt.SideCat(0, 4), Color.white, new Vector2(s.x, s.y), new Vector2(s.w, s.h));
                catHook(cat);
            }
            // the pictures are night scenes already: only a light veil that lifts task by task
            cs.dimMax = 0.24f;
            cs.dimMin = 0f;
            cs.dim = UIKit.ImgArt("Dim", root, ProcArt.Rounded, new Color(0f, 0f, 0f, 0f), true);
            cs.dim.rectTransform.At(Vector2.zero, SceneSize);

            cs.tick = t =>
            {
                for (int i = 0; i < pulses.Count; i++)
                {
                    var g = pulses[i];
                    if (!g.img.gameObject.activeInHierarchy) continue;
                    var c = g.img.color;
                    c.a = g.alpha * (1f + 0.3f * Mathf.Sin(t * g.speed + g.phase));
                    g.img.color = c;
                }
                life?.Invoke(t);
            };
            return cs;
        }

        // ---------- small life ----------
        /// <summary>Gölge on his throne: worried at first, up on the cushion once he has it, asleep when the story ends.</summary>
        static Action<float> Golge(ChapterScene cs, RectTransform root, Func<string, Spot> find)
        {
            Spot seat = find("golge"), cushion = find("golge_cushion"), bed = find("golge_sleep");
            if (seat == null || cushion == null || bed == null) return null;   // the room's picture already shows him
            var img = P("Golge", root, ProcArt.Golge(false), ChapterScenes.GolgeTint(false), Vector2.zero, new Vector2(seat.w, seat.h));
            var rt = img.rectTransform;
            rt.pivot = new Vector2(0.5f, 0f);
            cs.golge = img;
            bool onCushion = false, asleep = false;
            void Place()
            {
                var s = asleep ? bed : onCushion ? cushion : seat;
                img.sprite = ProcArt.Golge(asleep);
                img.color = ChapterScenes.GolgeTint(onCushion);
                rt.sizeDelta = new Vector2(s.w, s.h);
                rt.anchoredPosition = new Vector2(s.x, s.y - s.h * 0.5f);
            }
            cs.apply["d_yastik"] += on => { onCushion = on; Place(); };
            cs.apply["d_eve"] += on => { asleep = on; Place(); };
            return t => rt.localScale = new Vector3(1f, 1f + Mathf.Sin(t * 1.5f) * 0.012f, 1f);   // he breathes
        }

        static Action<float> Fireflies(RectTransform parent)
        {
            var flies = new RectTransform[10];
            for (int i = 0; i < flies.Length; i++)
                flies[i] = P("Fly", parent, ProcArt.GlowSprite, new Color(0.9f, 1f, 0.5f, 0.95f), Vector2.zero, new Vector2(34f, 34f)).rectTransform;
            return t =>
            {
                for (int i = 0; i < flies.Length; i++)
                    flies[i].anchoredPosition = new Vector2(-330f + i * 74f + Mathf.Sin(t * 0.8f + i) * 30f, -60f + (i * 5 % 7) * 40f + Mathf.Sin(t * 1.3f + i * 2f) * 20f);
            };
        }

        static Action<float> Eyes(RectTransform parent, IEnumerable<Spot> spots)
        {
            Action<float> all = null;
            foreach (var s in spots)
            {
                var eyes = UIKit.Rect("Eyes", parent).At(new Vector2(s.x, s.y), new Vector2(s.w, s.h));
                P("EyeL", eyes, ProcArt.Circle, new Color(1f, 0.85f, 0.2f), new Vector2(-s.w * 0.5f, 0f), new Vector2(18f, 14f));
                P("EyeR", eyes, ProcArt.Circle, new Color(1f, 0.85f, 0.2f), new Vector2(s.w * 0.5f, 0f), new Vector2(18f, 14f));
                all += t => eyes.localScale = new Vector3(1f, Mathf.Repeat(t, 4f) < 0.15f ? 0.1f : 1f, 1f);
            }
            return all;
        }

        static Action<float> Residents(RectTransform parent, IEnumerable<Spot> spots)
        {
            Action<float> all = null;
            int n = 0;
            foreach (var s in spots)
            {
                int i = n++;
                float drift = s.w * 0.22f;
                var home = new Vector2(s.x, s.y);
                var g = P("Resident", parent, ProcArt.Ghost(i * 3 % 8), new Color(1f, 1f, 1f, 0.7f), home, new Vector2(s.w, s.h)).rectTransform;
                all += t => g.anchoredPosition = home + new Vector2(Mathf.Sin(t * 0.5f + i * 2f) * drift, Mathf.Sin(t * 1.4f + i) * 9f);
            }
            return all;
        }

        static Action<float> Bubbles(RectTransform parent, IEnumerable<Spot> spots)
        {
            Action<float> all = null;
            foreach (var s in spots)
            {
                var home = new Vector2(s.x, s.y);
                float w = s.w, h = s.h;
                var dots = new Image[4];
                for (int i = 0; i < dots.Length; i++)
                    dots[i] = P("Bubble", parent, ProcArt.RoundInk, new Color(0.88f, 0.5f, 1f), home, new Vector2(10f + i * 3f, 10f + i * 3f));
                all += t =>
                {
                    for (int i = 0; i < dots.Length; i++)
                    {
                        float k = Mathf.Repeat(t * 0.35f + i * 0.27f, 1f);
                        dots[i].rectTransform.anchoredPosition = home + new Vector2((i - 1.5f) * w * 0.25f + Mathf.Sin(t * 3f + i) * 5f, k * h);
                        dots[i].color = new Color(0.88f, 0.5f, 1f, Mathf.Clamp01((1f - k) * 3f));
                    }
                };
            }
            return all;
        }
    }
}
