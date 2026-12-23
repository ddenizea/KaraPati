using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// Chapters 2-12 from drawn pictures: the "before" room with one soft-edged patch of the "after" room per story task.
    /// Tools/scene-cut/cut.js makes the pictures and Rooms/NAME_cuts.json, which says where every patch, target and
    /// glow goes. Build returns null when a scene has no pictures; the caller then uses the old code shapes.
    /// </summary>
    public static partial class DrawnScenes
    {
        [Serializable] class Cut { public string id; public float x, y, w, h, tx, ty; }
        [Serializable] class Spot { public string id; public float x, y, w, h; }
        [Serializable] class Cuts { public Cut[] patches; public Spot[] spots; }

        static readonly string[] names = { "", "cellar", "garden", "town", "ktower", "realm", "harbor", "wreck", "lighthouse", "library", "pond", "ballroom" };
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

            var cs = new ChapterScene { root = root, drawn = true };
            var pulses = new List<Glow>();
            var fx = new Dictionary<string, RectTransform>();   // lights and small moving things that belong to a finished task

            P("Bg", root, bg, Color.white, Vector2.zero, SceneSize);
            var patches = cs.patches;
            foreach (var c in cuts.patches)
                patches[c.id] = P("Patch_" + c.id, root, ProcArt.Room(name + "_" + c.id), Color.white, new Vector2(c.x, c.y), new Vector2(c.w, c.h));
            // tasks that bring somebody or some light instead of a changed picture
            var places = new List<Cut>(cuts.patches);
            foreach (var task in Story.Chapters[chapter].tasks)
                if (!patches.ContainsKey(task.id))
                    foreach (var s in cuts.spots) if (s.id == task.id) places.Add(new Cut { id = s.id, tx = s.x, ty = s.y });
            foreach (var c in places)
            {
                var group = UIKit.Rect("Fx_" + c.id, root).At(Vector2.zero, SceneSize);
                fx[c.id] = group;
                // the game bursts stars at the target; the patch itself must not move, its edges would show
                cs.targets[c.id] = UIKit.Rect("Target_" + c.id, root).At(new Vector2(c.tx, c.ty), new Vector2(10f, 10f));
                patches.TryGetValue(c.id, out var patch);
                bool known = false, shown = false;
                cs.apply[c.id] = on =>
                {
                    if (known && on == shown) return;
                    bool fade = known && on && !cs.byHand && root.gameObject.activeInHierarchy;
                    known = true;
                    shown = on;
                    group.gameObject.SetActive(on);
                    if (!patch) return;
                    patch.gameObject.SetActive(on);
                    patch.color = fade ? new Color(1f, 1f, 1f, 0f) : Color.white;
                    if (fade) Tween.Run(0.5f, t => { if (patch) patch.color = new Color(1f, 1f, 1f, t); });
                };
            }

            // what else a finished task changes; "live": it was finished just now, the player is looking
            void React(string task, Action<bool, bool> then)
            {
                bool known = false, shown = false;
                cs.apply[task] += on =>
                {
                    if (known && on == shown) return;
                    bool live = known && on && root.gameObject.activeInHierarchy;
                    known = true;
                    shown = on;
                    then(on, live);
                };
            }

            IEnumerable<Spot> Spots(string id) { foreach (var s in cuts.spots) if (s.id == id) yield return s; }
            void Pulse(string task, string spot, Color c, float speed)
            {
                foreach (var s in Spots(spot))
                    pulses.Add(new Glow { img = P("Glow", fx[task], ProcArt.GlowSprite, c, new Vector2(s.x, s.y), new Vector2(s.w, s.h)), alpha = c.a, speed = speed, phase = pulses.Count * 1.7f });
            }
            Spot One(string id) { foreach (var s in cuts.spots) if (s.id == id) return s; return null; }
            Image cat = null;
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
                    if (One("lock") != null)
                    {
                        var keyhole = P("Lock", root, ProcArt.Room("cellar_lock"), Color.white, At(One("lock")), Size(One("lock")));
                        React("kapi", (on, live) => keyhole.gameObject.SetActive(!on));   // the door stands open, its lock is out of sight
                    }
                    break;
                case 2:
                    cs.dimColor = new Color(0.02f, 0.03f, 0.12f, 1f);
                    Pulse("b_fener", "lantern", new Color(1f, 0.85f, 0.4f, 0.34f), 2.2f);
                    Pulse("b_kadran", "dial", new Color(1f, 0.9f, 0.5f, 0.34f), 1.5f);
                    Pulse("b_kadran", "moon", new Color(1f, 0.95f, 0.7f, 0.22f), 0.9f);
                    if (One("valve") != null)
                    {
                        // the tap on the basin: a plate, and the wheel on its middle
                        Vector2 hub = At(One("valve"));
                        float wheel = One("valve").w;
                        P("Plate", root, ProcArt.Room("garden_valveplate"), Color.white, hub, new Vector2(wheel, wheel) * 1.15f);
                        P("Valve", root, ProcArt.Room("garden_valve"), Color.white, hub, new Vector2(wheel, wheel));
                    }
                    life = Fireflies(fx["b_fener"]) + Eyes(fx["b_fener"], Spots("eyes"));
                    break;
                case 3:
                    cs.dimColor = new Color(0.06f, 0.03f, 0.1f, 1f);
                    Pulse("k_lamba", "lamp", new Color(1f, 0.8f, 0.4f, 0.34f), 1.7f);
                    Pulse("k_ev", "window", new Color(1f, 0.85f, 0.45f, 0.2f), 1.1f);
                    Pulse("k_saat", "clock", new Color(1f, 0.95f, 0.7f, 0.08f), 1.3f);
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
                    life = Bubbles(fx["t_kazan"], Spots("bubble"), new Color(0.88f, 0.5f, 1f));
                    break;
                case 5:
                    cs.dimColor = new Color(0.08f, 0.02f, 0.12f, 1f);
                    Pulse("d_fener", "lamp", new Color(1f, 0.6f, 0.9f, 0.34f), 1.9f);
                    Pulse("d_ayna", "mirror", new Color(0.85f, 0.75f, 1f, 0.24f), 1.3f);
                    Pulse("d_yol", "paw", new Color(0.6f, 0.9f, 1f, 0.3f), 1.6f);
                    Pulse("d_eve", "ring", new Color(1f, 0.8f, 0.7f, 0.07f), 1.4f);
                    life = Golge(cs, root, One);
                    break;
                case 6:
                {
                    cs.dimColor = new Color(0.03f, 0.02f, 0.12f, 1f);
                    life = Fog(root, Spots("fog"), out _);
                    Pulse("l_fener", "lantern", new Color(1f, 0.85f, 0.4f, 0.3f), 1.8f);
                    Pulse("l_cam", "window", new Color(1f, 0.85f, 0.45f, 0.2f), 1.1f);
                    var pus = Stand("Pus", root, ProcArt.Customer("pus", false), One("pus"));
                    var golge = Stand("Golge", root, ProcArt.GolgeHappy, One("golge"));
                    cat = Stand("KaraPati", root, ProcArt.SideCat(0, 4), One("cat"));
                    life += Hover(pus, One("pus")) + Breathe(golge, 0f);
                    var crew = new[] { pus, golge, cat };
                    React("l_halat", (on, live) =>
                    {
                        foreach (var c in crew) c.gameObject.SetActive(!on);   // they are at sea
                        if (live) SailAway(root);
                    });
                    break;
                }
                case 7:
                {
                    cs.dimColor = new Color(0.03f, 0.02f, 0.12f, 1f);
                    life = Fog(root, Spots("fog"), out _);
                    Pulse("y_sandik", "chest", new Color(1f, 0.85f, 0.4f, 0.1f), 1.5f);
                    Pulse("y_taslar", "stone", new Color(0.55f, 0.95f, 1f, 0.24f), 1.7f);
                    var pus = Stand("Pus", root, ProcArt.Customer("pus", false), One("pus"));
                    var golge = Stand("Golge", root, ProcArt.Golge(false), One("golge"));
                    cat = Stand("KaraPati", root, ProcArt.SideCat(0, 4), One("cat"));
                    life += Hover(pus, One("pus")) + Breathe(golge, 0f);
                    React("y_sandik", (on, live) => golge.sprite = on ? ProcArt.Golge(false) : ProcArt.GolgeHappy);   // a letter that never arrived: that he knows
                    for (int i = 1; i <= 2; i++)
                    {
                        // the lost crew: there from the whistle on
                        var sailor = Stand("Crew" + i, fx["y_duduk"], ProcArt.Folk("crew_" + i), One("crew_" + i));
                        life += Breathe(sailor, i * 1.3f);
                        float late = i * 0.35f;
                        React("y_duduk", (on, live) =>
                        {
                            if (!live) return;
                            sailor.color = Color.clear;
                            Tween.Run(late, t => { }, () =>
                            {
                                if (!sailor) return;
                                Sfx.Play("pop", 0.9f + late);
                                FX.Burst(root, sailor.rectTransform.anchoredPosition + new Vector2(0f, 40f), new Color(0.85f, 0.92f, 1f), 9);
                                Tween.Run(0.6f, t => { if (sailor) sailor.color = new Color(1f, 1f, 1f, t); });
                            });
                        });
                    }
                    React("y_duduk", (on, live) => { if (live) { Sfx.Play("ready", 1.7f, 0.8f); Tween.Punch(pus.transform, 0.12f, 0.4f); } });
                    break;
                }
                case 8:
                {
                    cs.dimColor = new Color(0.03f, 0.02f, 0.1f, 1f);
                    life = Fog(root, Spots("fog"), out var fog);
                    Pulse("f_yak", "lamp", new Color(1f, 0.85f, 0.45f, 0.26f), 1.6f);
                    var feri = Stand("Feri", root, ProcArt.Folk("feri_sad"), One("feri"));
                    var golge = Stand("Golge", root, ProcArt.Golge(false), One("golge"));
                    cat = Stand("KaraPati", root, ProcArt.SideCat(0, 4), One("cat"));
                    life += Breathe(feri, 0.7f) + Breathe(golge, 0f);
                    var kp = cat;
                    React("f_basamak", (on, live) =>
                    {
                        // the stairs are whole: up they go
                        Climb(kp, One(on ? "cat_up" : "cat"), live, 0.15f);
                        Climb(golge, One(on ? "golge_up" : "golge"), live, 0.45f);
                    });
                    React("f_mektup", (on, live) =>
                    {
                        void Smile()
                        {
                            if (feri) feri.sprite = ProcArt.Folk(on ? "feri_happy" : "feri_sad");
                            if (golge) golge.sprite = on ? ProcArt.GolgeHappy : ProcArt.Golge(false);
                        }
                        if (!live) { Smile(); return; }
                        GiveLetter(root, kp.rectTransform.anchoredPosition + new Vector2(10f, 40f), cs.targets["f_mektup"], patches["f_mektup"], () =>
                        {
                            Smile();
                            if (!feri) return;
                            Tween.Punch(feri.transform, 0.1f, 0.35f);
                            for (int i = 0; i < 3; i++) HomeScreen.Heart(root, feri.rectTransform.anchoredPosition + new Vector2(-45f + i * 45f, 110f));
                        });
                    });
                    // the light over the sea; harbour and wreck lie to the left of the lighthouse
                    var beam = Beam(fx["f_isik"], One("f_isik"));
                    life += t => beam.color = BeamColor(0.62f + 0.06f * Mathf.Sin(t * 1.4f));
                    var boat = UIKit.Rect("Visitor", fx["f_isik"]).At(Vector2.zero, SceneSize);
                    foreach (var art in new[] { "harbor_boatrings", "harbor_boatempty" }) P("Boat", boat, ProcArt.Room(art), Color.white, At(One("boat")), Size(One("boat")));
                    Stand("Witch", boat, ProcArt.Witch, One("witch"));   // she stands in it, behind its side
                    P("BoatFront", boat, ProcArt.Room("harbor_boatfront"), Color.white, At(One("boat")), Size(One("boat")));
                    float away = 0f;
                    life += t => boat.anchoredPosition = new Vector2(-away, Mathf.Sin(t * 1.3f) * 2.5f);
                    React("f_isik", (on, live) =>
                    {
                        away = 0f;
                        void Clear(float k) { foreach (var f in fog) if (f) f.localScale = Vector3.one * k; }
                        if (!live) { Clear(on ? 0f : 1f); return; }
                        // the fog opens where the light falls, and then somebody comes rowing
                        Tween.Run(1.6f, t => Clear(1f - Mathf.SmoothStep(0f, 1f, t)));
                        away = 260f;
                        Tween.Run(1f, t => { }, () => Tween.Run(2.4f, t => away = 260f * (1f - Tween.OutCubic(t))));
                    });
                    break;
                }
                case 9:
                    cs.dimColor = new Color(0.04f, 0.02f, 0.08f, 1f);
                    Pulse("u_lamba", "lamp", new Color(1f, 0.82f, 0.42f, 0.24f), 1.7f);
                    life = Library(root, One, fx, React, out cat);
                    break;
                case 10:
                    cs.dimColor = new Color(0.02f, 0.03f, 0.12f, 1f);
                    Pulse("g_nilufer", "lily", new Color(1f, 0.8f, 0.5f, 0.24f), 1.5f);
                    Pulse("g_malzeme", "fire", new Color(1f, 0.65f, 0.25f, 0.3f), 6f);
                    Pulse("g_kazan", "pot", new Color(0.5f, 1f, 0.85f, 0.26f), 2f);
                    Pulse("g_ev", "door", new Color(1f, 0.85f, 0.45f, 0.14f), 1.3f);
                    life = Bubbles(fx["g_malzeme"], Spots("bubble"), new Color(0.6f, 1f, 0.88f)) + Pond(root, One, fx, React, out cat);
                    break;
                case 11:
                    cs.dimColor = new Color(0.05f, 0.02f, 0.06f, 1f);
                    Pulse("s_avize", "flame", new Color(1f, 0.8f, 0.4f, 0.32f), 5f);
                    life = Ballroom(root, One, fx, React, out cat);
                    break;
            }

            var home = One("cat");
            if (!cat && home != null) cat = P("KaraPati", root, ProcArt.SideCat(0, 4), Color.white, At(home), Size(home));
            if (cat) catHook(cat);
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

        static Vector2 At(Spot s) => new Vector2(s.x, s.y);
        static Vector2 Size(Spot s) => new Vector2(s.w, s.h);

        // ---------- the travellers of chapters 7-9 ----------
        /// <summary>Somebody standing in the scene: the pivot is where the feet are.</summary>
        static Image Stand(string name, Transform parent, Sprite s, Spot at)
        {
            var img = P(name, parent, s, Color.white, Vector2.zero, Size(at));
            img.rectTransform.pivot = new Vector2(0.5f, 0f);
            img.rectTransform.anchoredPosition = Feet(at);
            return img;
        }

        static Vector2 Feet(Spot s) => new Vector2(s.x, s.y - s.h * 0.5f);

        static Action<float> Breathe(Image who, float phase) => t =>
            who.rectTransform.localScale = new Vector3(1f, 1f + Mathf.Sin(t * 1.5f + phase) * 0.012f, 1f);

        static Action<float> Hover(Image who, Spot at) => t =>
            who.rectTransform.anchoredPosition = Feet(at) + new Vector2(Mathf.Sin(t * 0.6f) * 7f, Mathf.Sin(t * 1.4f) * 6f);

        /// <summary>Soft banks of fog that drift over the water.</summary>
        static Action<float> Fog(RectTransform root, IEnumerable<Spot> spots, out List<RectTransform> banks)
        {
            var all = new List<RectTransform>();
            var homes = new List<Vector2>();
            foreach (var s in spots)
            {
                homes.Add(At(s));
                all.Add(P("Fog", root, ProcArt.GlowSprite, new Color(0.8f, 0.72f, 0.95f, 0.34f), At(s), Size(s)).rectTransform);
            }
            banks = all;
            return t => { for (int i = 0; i < all.Count; i++) all[i].anchoredPosition = homes[i] + new Vector2(Mathf.Sin(t * 0.25f + i * 1.9f) * 26f, Mathf.Sin(t * 0.4f + i) * 5f); };
        }

        static void Climb(Image who, Spot to, bool live, float wait)
        {
            var rt = who.rectTransform;
            Vector2 a = rt.anchoredPosition, b = Feet(to);
            if (!live) { rt.anchoredPosition = b; return; }
            Tween.Run(wait, t => { }, () =>
            {
                if (rt) Sfx.Play("scurry", 1f, 0.5f);
                // away through the hatch, and out of it one floor up
                Tween.Run(0.25f, t => { if (who) who.color = new Color(1f, 1f, 1f, 1f - t); }, () =>
                {
                    if (!rt) return;
                    rt.anchoredPosition = b;
                    Tween.Run(0.25f, t => { if (who) who.color = new Color(1f, 1f, 1f, t); });
                    Tween.Punch(rt, 0.1f, 0.3f);
                });
            });
        }

        /// <summary>The boat with the three friends leaves the harbour to the right, where the lighthouse is.</summary>
        static void SailAway(RectTransform root)
        {
            // from back to front: rings on the water, the ghost over the far side (left of the mast), boat, cats, the near side
            var size = new Vector2(342.3f, 276.6f);
            var boat = UIKit.Rect("Sailing", root).At(new Vector2(288.7f, -199.1f), size);
            void Layer(string art) => P(art, boat, ProcArt.Room(art), Color.white, Vector2.zero, size);
            void Aboard(string name, Sprite s, float x, float y, float size)
            {
                var rt = P(name, boat, s, Color.white, Vector2.zero, new Vector2(size, size)).rectTransform;
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(x, y);
            }
            Layer("harbor_boatrings");
            Aboard("Pus", ProcArt.Customer("pus", false), -88f, -33f, 78f);
            Layer("harbor_boat");
            Aboard("KaraPati", ProcArt.SideCat(0, 4), 30f, -77f, 78f);
            Aboard("Golge", ProcArt.GolgeHappy, 95f, -63f, 104f);
            Layer("harbor_boatfront");
            var fade = boat.gameObject.AddComponent<CanvasGroup>();
            Vector2 from = boat.anchoredPosition;
            Sfx.Play("whoosh", 0.8f, 0.7f);
            Tween.Run(4.2f, t =>
            {
                if (!boat) return;
                float k = Mathf.Clamp01((t - 0.18f) / 0.82f);
                boat.anchoredPosition = from + new Vector2(420f * k * k, Mathf.Sin(t * 14f) * 3f);
                boat.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * 10f) * 1.2f);
                fade.alpha = Mathf.Clamp01((1f - t) * 5f);
            }, () => { if (boat) UnityEngine.Object.Destroy(boat.gameObject); });
        }

        /// <summary>The old letter goes from Kara Pati to the table; only when it lies there does the picture show it.</summary>
        static void GiveLetter(RectTransform root, Vector2 from, Transform table, Image patch, Action then)
        {
            var img = P("Letter", root, ProcArt.Room("letter_witch"), Color.white, from, new Vector2(74f, 74f));
            var rt = img.rectTransform;
            Vector2 to = ((RectTransform)table).anchoredPosition;
            patch.gameObject.SetActive(false);
            Sfx.Play("page");
            Tween.Run(0.8f, t =>
            {
                if (!rt) return;
                rt.anchoredPosition = Vector2.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t)) + new Vector2(0f, Mathf.Sin(t * Mathf.PI) * 80f);
                rt.localScale = Vector3.one * (0.6f + Mathf.Sin(t * Mathf.PI) * 0.7f);
            }, () =>
            {
                if (rt) UnityEngine.Object.Destroy(rt.gameObject);
                if (!patch) return;
                patch.gameObject.SetActive(true);
                patch.color = Color.white;
                then();
            });
        }

        public const float BeamAim = -170f;   // to the left and a little down, to the harbour
        /// <summary>Warm all the way: pale light over the blue night turns grey.</summary>
        public static Color BeamColor(float a) => new Color(1f, 0.8f, 0.42f, a);
        /// <summary>The ray of the big lamp; it starts in the lamp and turns around it.</summary>
        public static Image Beam(Transform parent, Vector2 lamp)
        {
            var img = P("Beam", parent, ProcArt.Room("light_beam"), BeamColor(0.5f), lamp, new Vector2(660f, 261f));
            img.rectTransform.pivot = new Vector2(0f, 0.5f);
            img.rectTransform.anchoredPosition = lamp;
            img.rectTransform.localEulerAngles = new Vector3(0f, 0f, BeamAim);
            return img;
        }

        static Image Beam(Transform parent, Spot lamp) => Beam(parent, At(lamp));

        // ---------- small life ----------
        /// <summary>Gölge on his throne: worried at first, up on the cushion once he has it, smiling after the yarn game, asleep when the story ends.</summary>
        static Action<float> Golge(ChapterScene cs, RectTransform root, Func<string, Spot> find)
        {
            Spot seat = find("golge"), cushion = find("golge_cushion"), bed = find("golge_sleep");
            if (seat == null || cushion == null || bed == null) return null;   // the room's picture already shows him
            var img = P("Golge", root, ProcArt.Golge(false), ChapterScenes.GolgeTint(false), Vector2.zero, new Vector2(seat.w, seat.h));
            var rt = img.rectTransform;
            rt.pivot = new Vector2(0.5f, 0f);
            cs.golge = img;
            bool onCushion = false, happy = false, asleep = false;
            void Place()
            {
                var s = asleep ? bed : onCushion ? cushion : seat;
                img.sprite = happy && !asleep ? ProcArt.GolgeHappy : ProcArt.Golge(asleep);
                img.color = ChapterScenes.GolgeTint(onCushion);
                rt.sizeDelta = new Vector2(s.w, s.h);
                rt.anchoredPosition = new Vector2(s.x, s.y - s.h * 0.5f);
            }
            cs.apply["d_yastik"] += on => { onCushion = on; Place(); };
            cs.apply["d_yumak"] += on => { happy = on; Place(); };
            cs.apply["d_eve"] += on => { asleep = on; Place(); };
            return t => rt.localScale = new Vector3(1f, 1f + Mathf.Sin(t * 1.5f) * 0.012f, 1f);   // he breathes
        }

        static Action<float> Fireflies(RectTransform parent)
        {
            var flies = new RectTransform[10];
            for (int i = 0; i < flies.Length; i++)
                flies[i] = Firefly(parent, Vector2.zero, 34f);
            return t =>
            {
                // low over the hedge and the flowers, never up in the sky
                for (int i = 0; i < flies.Length; i++)
                {
                    flies[i].anchoredPosition = new Vector2(-340f + i * 76f + Mathf.Sin(t * 0.8f + i) * 30f, -265f + (i * 5 % 7) * 26f + Mathf.Sin(t * 1.3f + i * 2f) * 16f);
                    flies[i].localScale = new Vector3(Mathf.Cos(t * 0.8f + i) < 0f ? -1f : 1f, 1f, 1f);
                }
            };
        }

        /// <summary>A little firefly looking to the right, with a soft light around its tail.</summary>
        public static RectTransform Firefly(Transform parent, Vector2 at, float size)
        {
            var art = ProcArt.Room("firefly");
            var rt = P("Fly", parent, art ? art : ProcArt.GlowSprite, art ? Color.white : new Color(0.9f, 1f, 0.5f, 0.95f), at, new Vector2(size, size)).rectTransform;
            if (art) P("Tail", rt, ProcArt.GlowSprite, new Color(0.92f, 1f, 0.45f, 0.75f), new Vector2(-size * 0.28f, -size * 0.14f), new Vector2(size * 1.1f, size * 1.1f));
            return rt;
        }

        static Action<float> Eyes(RectTransform parent, IEnumerable<Spot> spots)
        {
            Action<float> all = null;
            foreach (var s in spots)
            {
                var eyes = P("Eyes", parent, ProcArt.Room("garden_eyes"), Color.white, At(s), new Vector2(62f, 20f)).rectTransform;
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

        static Action<float> Bubbles(RectTransform parent, IEnumerable<Spot> spots, Color tint)
        {
            Action<float> all = null;
            foreach (var s in spots)
            {
                var home = new Vector2(s.x, s.y);
                float w = s.w, h = s.h;
                var dots = new Image[4];
                for (int i = 0; i < dots.Length; i++)
                    dots[i] = P("Bubble", parent, ProcArt.Room("bubble"), tint, home, new Vector2(16f + i * 4f, 16f + i * 4f));
                all += t =>
                {
                    for (int i = 0; i < dots.Length; i++)
                    {
                        float k = Mathf.Repeat(t * 0.35f + i * 0.27f, 1f);
                        dots[i].rectTransform.anchoredPosition = home + new Vector2((i - 1.5f) * w * 0.25f + Mathf.Sin(t * 3f + i) * 5f, k * h);
                        dots[i].color = new Color(tint.r, tint.g, tint.b, Mathf.Clamp01((1f - k) * 3f));
                    }
                };
            }
            return all;
        }
    }
}
