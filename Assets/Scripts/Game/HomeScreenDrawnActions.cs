using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// The hands-on tasks of chapters 2-12. Every task has its finished picture (the patch of DrawnScenes); the action
    /// brings it out: under the finger (rub, trace), around a touched place, or as a whole at the end.
    /// Loose pieces and close-ups are cut from our own scene pictures by Tools/scene-cut/pieces.js.
    /// </summary>
    public partial class HomeScreen
    {
        void SetDrawnStage(string id, TaskActionDef def, ActionStage s)
        {
            var cs = extra[view];
            if (!cs.patches.TryGetValue(id, out var patch)) { SetSeasonStage(id, def, s); return; }   // no picture changes

            // right above the still hidden patch, so later things (cat, lights, veil) stay in front of it
            var rt = UIKit.Rect("Reveal", patch.transform.parent);
            rt.SetSiblingIndex(patch.transform.GetSiblingIndex() + 1);
            rt.At(patch.rectTransform.anchoredPosition, patch.rectTransform.sizeDelta);
            var reveal = rt.gameObject.AddComponent<RubCover>();
            reveal.Show(patch.sprite, true);
            s.reveal = reveal;
            leave = () => { if (reveal) Destroy(reveal.gameObject); };

            s.outro = 0.7f;
            s.onDone = () => reveal.OpenAll(0.4f);
            if (def.open != Vector2.zero)
                s.onStep = (i, n) =>
                {
                    Vector2 mid = def.openAt != null ? def.openAt[i] : def.spots[i];
                    Tween.Run(0.35f, t => { if (reveal) reveal.Open(mid, def.open * t, def.soft); });
                };
            if (def.pieces != null)
            {
                s.pieces = new Image[def.pieces.Length];
                for (int i = 0; i < s.pieces.Length; i++)
                    s.pieces[i] = Part("Piece", s.play, PieceArt(def.pieces[i]), Color.white, def.from[i] + new Vector2(0f, 40f), def.sizes[i]);
                GhostsAside(patch.transform.parent, def);
            }

            switch (id)
            {
                case "kapi": case "d_kafes": StageKey(s, def, patch); break;
                case "kavanoz": StageJars(s, patch); break;
                case "zincir": StageChains(s, def); break;
                case "b_cesme": StageValve(s, def, patch); break;
                case "b_fener": StageFireflies(s, def); break;
                case "b_kadran": StageDial(s, def); break;
                case "k_cesme": StageSearch(s, "bubble"); break;
                case "k_ev": s.onStep = (i, n) => Shine(s.play, def.spots[i], 260f, new Color(1f, 0.85f, 0.45f)); break;
                case "k_saat": StageClock(s, patch); break;
                case "t_kitap": StageBooks(s, def); break;
                case "t_harita": StageMap(s, patch); break;
                case "t_teleskop": StageTelescope(s, patch); break;
                case "t_kure": StageBall(s, def); break;
                case "t_kazan": StagePotions(s, def); break;
                case "t_gecit": StageGate(s, def); break;
                case "d_ayna": StageShards(s, def); break;
                case "d_yastik": StageCushion(s); break;
                case "d_yumak": StageYarn(s, def); break;
                case "l_tabela": StageSign(s, def, patch); break;
                case "l_tekne": StageLoad(s, def); break;
                case "l_postane": StageSearch(s, "stamp"); break;
                case "y_pusula": StageCompass(s, def, patch); break;
                case "y_defter": StageLog(s); break;
                case "y_durbun": StageSpyglass(s, def); break;
                case "y_sandik": StagePostChest(s, def); break;
                case "f_foto": StagePhoto(s); break;
                case "f_lamba": StageSearch(s, "ready"); break;
                case "f_yak": StageLamp(s, def); break;
                default: SetSeasonPatchStage(id, def, s, patch); break;
            }
        }

        /// <summary>A light that swells and goes out again.</summary>
        public static void Shine(Transform layer, Vector2 at, float size, Color c, float dur = 0.8f)
        {
            var img = Part("Shine", layer, ProcArt.GlowSprite, Color.clear, at, new Vector2(size, size));
            Tween.Run(dur, t => { if (img) img.color = new Color(c.r, c.g, c.b, Mathf.Sin(t * Mathf.PI) * 0.75f); }, () => { if (img) Destroy(img.gameObject); });
        }

        static void Wait(float seconds, System.Action then) => Tween.Run(seconds, t => { }, then);

        /// <summary>From a to b in a bow.</summary>
        static void Hop(RectTransform rt, Vector2 a, Vector2 b, float high, float dur, System.Action then = null) =>
            Tween.Run(dur, t =>
            {
                if (rt) rt.anchoredPosition = Vector2.Lerp(a, b, t) + new Vector2(0f, Mathf.Sin(t * Mathf.PI) * high);
            }, () => { if (rt) then?.Invoke(); }, Tween.Key(rt, "m"));

        /// <summary>A part of the scene seen close up. It grows out of its place in the scene.</summary>
        static RectTransform CloseUp(ActionStage s, Vector2 place, out Image dark)
        {
            var veil = Part("Dark", s.play, null, Color.clear, Vector2.zero, new Vector2(1020f, 940f));
            dark = veil;
            var rt = UIKit.Rect("CloseUp", s.play).At(place, Vector2.zero);
            rt.localScale = Vector3.one * 0.2f;
            Sfx.Play("whoosh", 1.1f, 0.6f);
            Tween.Run(0.35f, t =>
            {
                if (!rt) return;
                float e = Tween.OutCubic(t);
                rt.anchoredPosition = Vector2.Lerp(place, Vector2.zero, e);
                rt.localScale = Vector3.one * Mathf.Lerp(0.2f, 1f, e);
                veil.color = new Color(0.05f, 0.02f, 0.06f, 0.6f * t);
            }, null, Tween.Key(rt, "m"));
            return rt;
        }

        /// <summary>The brass ring around a round view of 480.</summary>
        static void LensRim(RectTransform view)
        {
            var ink = new Color(0.2f, 0.07f, 0.06f);
            Part("RimOut", view, ProcArt.Circle, ink, Vector2.zero, new Vector2(582f, 582f));
            Part("Rim", view, ProcArt.Circle, new Color(0.93f, 0.62f, 0.2f), Vector2.zero, new Vector2(564f, 564f));
            Part("RimLight", view, ProcArt.Circle, new Color(1f, 0.8f, 0.42f), Vector2.zero, new Vector2(534f, 534f));
            Part("RimIn", view, ProcArt.Circle, ink, Vector2.zero, new Vector2(498f, 498f));
        }

        static void CloseUpBack(RectTransform rt, Vector2 place, Image dark)
        {
            Tween.Run(0.35f, t =>
            {
                if (!rt) return;
                float e = Tween.OutCubic(t);
                rt.anchoredPosition = Vector2.Lerp(Vector2.zero, place, e);
                rt.localScale = Vector3.one * Mathf.Lerp(1f, 0.2f, e);
                dark.color = new Color(0.05f, 0.02f, 0.06f, 0.6f * (1f - t));
            }, () => { if (rt) rt.gameObject.SetActive(false); }, Tween.Key(rt, "m"));
        }

        // ------------------------------------------------------------------ chapter 2
        void StageKey(ActionStage s, TaskActionDef def, Image patch)
        {
            var hole = patch.transform.parent.Find("Lock");   // the cellar door has its own little lock
            var plate = hole ? Keep(hole).GetComponent<Image>() : null;
            var key = Part("Key", s.play, ProcArt.Room("drawer_key"), Color.white, def.spots[0], new Vector2(84f, 84f));
            key.rectTransform.pivot = new Vector2(0.2f, 0.2f);   // its bit sits in the lock, the rest turns around that
            key.rectTransform.anchoredPosition = def.spots[0];
            Tween.Pop(key.transform, 0.3f);
            float turned = 0f;
            s.onTurn = d => { turned += d; if (key) key.rectTransform.localEulerAngles = new Vector3(0f, 0f, turned); };
            var open = s.onDone;
            s.outro = 1f;
            s.onDone = () =>
            {
                Sfx.Play("stamp", 1.2f);
                Tween.Run(0.25f, t => { if (key) key.color = new Color(1f, 1f, 1f, 1f - t); });
                Wait(0.2f, () => { open(); if (plate) FadeOut(plate, 0.3f); });
            };
        }

        void StageJars(ActionStage s, Image patch)
        {
            // the boards hang crooked; as soon as a jar is picked up they swing level (the first one laid here ends up on top)
            var top = Under(patch, "cellar_shelftop", new Vector2(276.2f, 228.1f), new Vector2(211.2f, 71.3f)).rectTransform;
            var low = Under(patch, "cellar_shelfbottom", new Vector2(275.3f, 139.6f), new Vector2(209.4f, 79.4f)).rectTransform;
            Under(patch, "cellar_shelfwall", new Vector2(282.5f, 183.4f), new Vector2(240.1f, 194.1f));
            bool level = false;
            s.onGrab = () =>
            {
                if (level) return;
                level = true;
                Sfx.Play("stamp", 0.9f);
                Level(top, new Vector2(268f, 236.9f), -5.8f);
                Level(low, new Vector2(268.1f, 129.2f), -7.9f);
                FX.Burst(s.play, new Vector2(276f, 200f), new Color(0.9f, 0.82f, 0.72f), 8);
            };
            static void Level(RectTransform rt, Vector2 to, float turn)
            {
                Vector2 from = rt.anchoredPosition;
                Tween.Run(0.35f, t =>
                {
                    if (!rt) return;
                    float e = Tween.OutBack(t);
                    rt.anchoredPosition = Vector2.LerpUnclamped(from, to, e);
                    rt.localEulerAngles = new Vector3(0f, 0f, turn * e);
                });
            }

            // every jar has a friend standing next to it, which jumps up after it: six jars on the floor, six on the shelves
            string[] friends = { "cellar_jar2", "cellar_jar6", "cellar_jar4" };
            Vector2[] floor = { new Vector2(20f, -360f), new Vector2(172f, -362.5f), new Vector2(322f, -358.5f) };
            Vector2[] shelf = { new Vector2(267.5f, 282f), new Vector2(325f, 171.5f), new Vector2(215.5f, 175.5f) };
            Vector2[] sizes = { new Vector2(51f, 60f), new Vector2(56f, 55f), new Vector2(57f, 63f) };
            var jars = new RectTransform[friends.Length];
            for (int i = 0; i < jars.Length; i++)
                jars[i] = Part("Jar", s.play, ProcArt.Room(friends[i]), Color.white, floor[i], sizes[i]).rectTransform;
            s.onStep = (i, n) =>
            {
                jars[i].SetAsLastSibling();
                Hop(jars[i], floor[i], shelf[i], 70f, 0.45f, () => Sfx.Play("pop", 1.2f));
            };
            s.outro = 1.1f;
            var open = s.onDone;
            s.onDone = () => Wait(0.5f, open);
        }

        /// <summary>Little ghosts that float where the loose pieces lie go away while the player works.</summary>
        void GhostsAside(Transform scene, TaskActionDef def)
        {
            var gone = new System.Collections.Generic.List<Image>();
            foreach (Transform t in scene)
            {
                if (t.name != "Resident") continue;
                Vector2 at = ((RectTransform)t).anchoredPosition;
                foreach (var f in def.from)
                    if ((f - at).sqrMagnitude < 190f * 190f) { gone.Add(t.GetComponent<Image>()); break; }
            }
            if (gone.Count == 0) return;
            void Fade(float from, float to) => Tween.Run(0.3f, t => { foreach (var g in gone) if (g) g.color = new Color(1f, 1f, 1f, Mathf.Lerp(from, to, t)); });
            float seen = gone[0].color.a;
            Fade(seen, 0f);
            var tidy = leave;
            leave = () => { tidy(); Fade(0f, seen); };
        }

        void StageChains(ActionStage s, TaskActionDef def)
        {
            // the chest without its chains is a drawing of its own; a puff hides the moment they change places
            var chest = Part("Chest", s.play, ProcArt.Room("cellar_chestclosed"), Color.clear, new Vector2(-239.2f, -177.4f), new Vector2(164f, 140.5f));
            var chain = Part("Chain", s.play, ProcArt.Room("cellar_chain"), Color.clear, new Vector2(-239f, -172f), new Vector2(184f, 68f));
            chain.rectTransform.localEulerAngles = new Vector3(0f, 0f, 34f);
            var open = s.onDone;
            s.outro = 1f;
            void Shake(float side)
            {
                var rt = chest.rectTransform;
                Tween.Run(0.35f, t =>
                {
                    if (!rt) return;
                    float k = Mathf.Sin(t * Mathf.PI);   // only ever bigger than the picture under it
                    rt.localScale = Vector3.one * (1f + 0.07f * k);
                    rt.localEulerAngles = new Vector3(0f, 0f, side * Mathf.Sin(t * Mathf.PI * 3f) * 1.6f * k * Motion.Sway);
                }, null, Tween.Key(rt, "s"));
            }
            s.onStep = (i, n) =>
            {
                Sfx.Play("stamp", 0.9f + i * 0.25f, 0.5f);
                if (i == 0)
                {
                    Puff(s.play, chest.rectTransform.anchoredPosition);
                    Wait(0.12f, () => { if (chest) { chest.color = Color.white; chain.color = Color.white; Shake(1f); DropChain(s.play, -34f, -1f); } });
                }
                else if (i == 1)
                {
                    Shake(-1f);
                    chain.gameObject.SetActive(false);
                    DropChain(s.play, 34f, 1f);
                }
                else Shake(1f);
            };
            s.onDone = () => Wait(0.35f, () =>
            {
                Sfx.Play("whoosh", 1.2f);
                Puff(s.play, new Vector2(-240f, -165f));
                Tween.Run(0.25f, t => { if (chest) chest.color = new Color(1f, 1f, 1f, 1f - t); });
                Shine(s.play, new Vector2(-243f, -150f), 360f, new Color(1f, 0.85f, 0.45f));
                open();
            });
        }

        /// <summary>A little cloud of dust that covers something for a moment.</summary>
        public static void Puff(RectTransform layer, Vector2 at)
        {
            for (int i = 0; i < 9; i++)
            {
                float a = i * 0.7f;
                Vector2 from = at + (i == 0 ? Vector2.zero : new Vector2(Mathf.Cos(a) * 62f, Mathf.Sin(a) * 46f));
                Vector2 to = at + (from - at) * 1.5f;
                var img = Part("Puff", layer, ProcArt.GlowSprite, Color.clear, from, new Vector2(150f, 150f));
                Tween.Run(0.6f, t =>
                {
                    if (!img) return;
                    img.rectTransform.anchoredPosition = Vector2.Lerp(from, to, t);
                    img.color = new Color(0.93f, 0.87f, 0.95f, t < 0.15f ? t / 0.15f : 1f - (t - 0.15f) / 0.85f);
                }, () => { if (img) Destroy(img.gameObject); });
            }
        }

        static void DropChain(RectTransform layer, float turn, float side)
        {
            var img = Part("Chain", layer, ProcArt.Room("cellar_chain"), Color.white, new Vector2(-239f, -172f), new Vector2(184f, 68f));
            var rt = img.rectTransform;
            var a = rt.anchoredPosition;
            Tween.Run(0.7f, t =>
            {
                if (!rt) return;
                rt.anchoredPosition = a + new Vector2(side * 90f * t, 70f * t - 210f * t * t);
                rt.localEulerAngles = new Vector3(0f, 0f, turn - side * 60f * t);
                img.color = new Color(1f, 1f, 1f, Mathf.Clamp01((1f - t) * 3f));
            }, () => { if (rt) Destroy(rt.gameObject); });
        }

        // ------------------------------------------------------------------ chapter 3
        void StageValve(ActionStage s, TaskActionDef def, Image patch)
        {
            var there = patch.transform.parent.Find("Valve");
            var valve = there ? Keep(there) : Part("Valve", s.play, ProcArt.Gear, Color.white, def.spots[0], new Vector2(64f, 64f)).rectTransform;
            float turned = 0f;
            s.onTurn = d => { turned += d; if (valve) valve.localEulerAngles = new Vector3(0f, 0f, turned); };
            s.outro = 1.2f;
            Vector2 mid = patch.rectTransform.anchoredPosition, half = patch.rectTransform.sizeDelta * 0.5f;
            var reveal = s.reveal;
            s.onDone = () =>
            {
                // the water runs from the top bowl down
                Sfx.Play("bubble", 0.9f);
                float a = turned, b = Mathf.Round(turned / 360f) * 360f;   // home again, as the scene shows it
                Tween.Run(0.3f, t => { if (valve) valve.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(a, b, t)); });
                Tween.Run(0.9f, t => { if (reveal) reveal.Open(mid + new Vector2(0f, half.y * (1f - t)), new Vector2(half.x + 20f, (half.y + 20f) * t)); });
            };
        }

        void StageFireflies(ActionStage s, TaskActionDef def)
        {
            var flies = new RectTransform[def.spots.Length];
            var yellow = new Color(0.95f, 1f, 0.5f);
            for (int i = 0; i < flies.Length; i++)
            {
                flies[i] = DrawnScenes.Firefly(s.play, def.spots[i], 76f);
                var rt = flies[i];
                var home = def.spots[i];
                float phase = i * 1.7f;
                // they dance on the spot until they are called
                Tween.Run(600f, t => { if (rt) Fly(rt, home + new Vector2(Mathf.Sin(t * 900f + phase) * 24f, Mathf.Sin(t * 1350f + phase) * 14f)); }, null, Tween.Key(rt, "m"));
            }
            // it looks where it flies
            static void Fly(RectTransform rt, Vector2 to)
            {
                float dx = to.x - rt.anchoredPosition.x;
                if (Mathf.Abs(dx) > 0.05f) rt.localScale = new Vector3(dx < 0f ? -1f : 1f, 1f, 1f);
                rt.anchoredPosition = to;
            }
            var tidy = leave;
            leave = () => { tidy(); foreach (var f in flies) if (f) Tween.Stop(Tween.Key(f, "m")); };
            var open = s.onStep;
            s.outro = 1.2f;
            var all = s.onDone;
            s.onStep = (i, n) =>
            {
                var rt = flies[i];
                rt.localScale = new Vector3(def.openAt[i].x < rt.anchoredPosition.x ? -1f : 1f, 1f, 1f);
                Hop(rt, rt.anchoredPosition, def.openAt[i] - new Vector2(0f, 6f), 60f, 0.5f, () =>
                {
                    if (!action) return;
                    open(i, n);
                    Shine(s.play, def.openAt[i], 200f, yellow);
                    Sfx.Play("bubble", 1.1f + i * 0.08f, 0.7f);
                    rt.gameObject.SetActive(false);
                });
            };
            s.onDone = () => Wait(0.7f, all);
        }

        void StageDial(ActionStage s, TaskActionDef def)
        {
            // a ray of light on the dial instead of a hand; it has to point at the full moon
            Vector2 mid = def.spots[0], moon = new Vector2(271f, 297f);
            float turned = def.start, r = def.size.x * 0.42f;
            var ray = Part("Ray", s.play, ProcArt.GlowSprite, new Color(1f, 0.93f, 0.6f, 0.95f), mid, new Vector2(r * 1.25f, 74f)).rectTransform;
            void Aim(float len)
            {
                if (!ray) return;
                float a = turned * Mathf.Deg2Rad;
                ray.anchoredPosition = mid + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * len * 0.45f;
                ray.sizeDelta = new Vector2(len * 1.25f, 74f);
                ray.localEulerAngles = new Vector3(0f, 0f, turned);
            }
            Aim(r);
            s.onTurn = d => { turned += d; Aim(r); };
            var open = s.onDone;
            s.outro = 1.3f;
            s.onDone = () =>
            {
                float far = (moon - mid).magnitude;
                Tween.Run(0.45f, t => Aim(Mathf.Lerp(r, far, t)), () =>
                {
                    if (!ray) return;
                    Shine(s.play, moon, 420f, new Color(1f, 0.95f, 0.7f));
                    open();
                    var img = ray.GetComponent<Image>();
                    Tween.Run(0.6f, t => { if (img) img.color = new Color(1f, 0.93f, 0.6f, 0.95f * (1f - t)); });
                });
            };
        }

        // ------------------------------------------------------------------ chapter 4
        /// <summary>A place searched from close up: it closes again, and the scene shows what the finds were good for.</summary>
        void StageSearch(ActionStage s, string sound)
        {
            var find = (FindAction)action;
            var all = s.onDone;
            s.outro = 1.7f;
            s.onDone = () => Wait(0.65f, () =>
            {
                if (action != find) return;
                find.Close();
                Wait(0.3f, () => { if (action != find) return; Sfx.Play(sound, 0.9f); all(); });
            });
        }

        void StageClock(ActionStage s, Image patch)
        {
            Vector2 place = patch.rectTransform.anchoredPosition;
            var view = CloseUp(s, place, out var dark);
            Part("Face", view, ProcArt.Room("town_clock"), Color.white, Vector2.zero, new Vector2(500f, 500f));
            RectTransform Hand(string name, string art, float wide, float tall)
            {
                var h = Part(name, view, ProcArt.Room(art), Color.white, Vector2.zero, new Vector2(wide, tall)).rectTransform;
                h.pivot = new Vector2(0.5f, 40f / 240f);   // the pin
                h.anchoredPosition = Vector2.zero;
                return h;
            }
            RectTransform hour = Hand("Hour", "town_hour", 84f, 170f), minute = Hand("Minute", "town_minute", 70f, 258f);
            void Show(float k)   // from twenty past eight, as the broken clock stood, to twelve
            {
                if (!hour) return;
                hour.localEulerAngles = new Vector3(0f, 0f, -Mathf.Lerp(250f, 360f, k));
                minute.localEulerAngles = new Vector3(0f, 0f, -Mathf.Lerp(120f, 1440f, k));
            }
            Show(0f);
            s.onProgress = Show;
            var open = s.onDone;
            s.outro = 1.5f;
            s.onDone = () =>
            {
                Tween.Punch(view, 0.06f, 0.35f);
                Wait(0.6f, () => { if (!view) return; open(); CloseUpBack(view, place, dark); });
            };
        }

        // ------------------------------------------------------------------ chapter 5
        void StageBooks(ActionStage s, TaskActionDef def)
        {
            var open = s.onDone;
            s.outro = 1.6f;
            s.onDone = () =>
            {
                open();
                // the last book slips out by itself
                var book = Part("Book", s.play, ProcArt.WitchItem("w_kitap"), Color.white, def.spots[2], new Vector2(200f, 200f));
                var rt = book.rectTransform;
                rt.localScale = Vector3.zero;
                Vector2 to = new Vector2(120f, 40f);
                Shine(s.play, to, 480f, new Color(1f, 0.9f, 0.55f), 1.5f);
                rt.SetAsLastSibling();
                Tween.Run(0.6f, t =>
                {
                    if (!rt) return;
                    rt.anchoredPosition = Vector2.Lerp(def.spots[2], to, Tween.OutCubic(t));
                    rt.localScale = Vector3.one * Mathf.LerpUnclamped(0.2f, 1f, Tween.OutBack(t));
                    rt.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * Mathf.PI * 2f) * 8f * Motion.Sway);
                });
                Sfx.Play("page", 0.9f);
            };
        }

        void StageMap(ActionStage s, Image patch)
        {
            Vector2 place = patch.rectTransform.anchoredPosition, size = new Vector2(670f, 725f);
            var view = CloseUp(s, place, out var dark);
            Part("Blank", view, ProcArt.Room("ktower_mapblank"), Color.white, Vector2.zero, size);
            var near = UIKit.Rect("Map", view).At(Vector2.zero, size).gameObject.AddComponent<RubCover>();
            near.Show(ProcArt.Room("ktower_map"), true);
            var open = s.onDone;
            s.reveal = near;
            s.outro = 1.7f;
            s.onDone = () =>
            {
                near.OpenAll(0.3f);
                Shine(s.play, Vector2.zero, 700f, new Color(1f, 0.9f, 0.5f));
                Wait(0.8f, () => { if (!view) return; open(); CloseUpBack(view, place, dark); });
            };
        }

        void StageTelescope(ActionStage s, Image patch)
        {
            Vector2 place = new Vector2(134f, -32f);   // the front lens
            var view = CloseUp(s, place, out var dark);
            var size = new Vector2(480f, 480f);
            LensRim(view);
            Part("Blur", view, ProcArt.Room("ktower_viewblur"), Color.white, Vector2.zero, size);
            var sharp = Part("Sharp", view, ProcArt.Room("ktower_view"), Color.clear, Vector2.zero, size);
            s.onProgress = k => { if (sharp) sharp.color = new Color(1f, 1f, 1f, k * k); };
            var open = s.onDone;
            s.outro = 2f;
            s.onDone = () =>
            {
                Tween.Punch(view, 0.05f, 0.35f);
                Wait(1.1f, () => { if (!view) return; open(); CloseUpBack(view, place, dark); });
            };
        }

        void StageBall(ActionStage s, TaskActionDef def)
        {
            var open = s.onDone;
            s.outro = 2f;
            s.onDone = () =>
            {
                open();
                // he is seen in the ball for a moment
                Vector2 mid = def.spots[0] + new Vector2(0f, 2f);
                Shine(s.play, mid, 260f, new Color(0.75f, 0.7f, 1f), 1.9f);
                var img = Part("Golge", s.play, ProcArt.Golge(false), Color.clear, mid - new Vector2(0f, 3f), new Vector2(54f, 54f));
                Tween.Run(0.9f, t => { if (img) img.color = new Color(1f, 1f, 1f, t * 0.95f); });
                Sfx.Play("meow", 0.6f, 0.5f);
            };
        }

        void StagePotions(ActionStage s, TaskActionDef def)
        {
            var bottles = new RectTransform[3];
            for (int i = 0; i < 3; i++)
            {
                bottles[i] = Part("Potion", s.play, ProcArt.Bottle(i), Color.white, def.spots[i], new Vector2(104f, 104f)).rectTransform;
                Tween.Pop(bottles[i], 0.3f + i * 0.08f);
            }
            Vector2 mouth = new Vector2(16f, -72f);
            var brew = Part("Brew", s.play, ProcArt.GlowSprite, Color.clear, mouth, new Vector2(170f, 70f));
            int poured = 0;
            s.onStep = (i, n) =>
            {
                var rt = bottles[i];
                Tween.Stop(Tween.Key(rt, "s"));
                rt.localScale = Vector3.one;
                rt.SetAsLastSibling();
                Vector2 above = mouth + new Vector2(-52f, 112f);
                Hop(rt, rt.anchoredPosition, above, 60f, 0.35f, () =>
                {
                    Tween.Run(0.2f, t => { if (rt) rt.localEulerAngles = new Vector3(0f, 0f, -115f * t); }, () =>
                    {
                        if (!rt) return;
                        var drop = Part("Drop", s.play, ProcArt.Room("bubble"), new Color(0.8f, 0.45f, 1f), mouth, new Vector2(34f, 34f));
                        var d = drop.rectTransform;
                        Vector2 a = above + new Vector2(50f, -26f);
                        Tween.Run(0.25f, t => { if (d) d.anchoredPosition = Vector2.Lerp(a, mouth, t * t); }, () =>
                        {
                            if (d) Destroy(d.gameObject);
                            if (!brew) return;
                            poured++;
                            brew.color = new Color(0.85f, 0.45f, 1f, poured * 0.27f);
                            FX.Burst(s.play, mouth, new Color(0.88f, 0.5f, 1f), 6);
                            Sfx.Play("bubble", 0.8f + poured * 0.12f);
                        });
                        var img = rt.GetComponent<Image>();
                        Tween.Run(0.4f, t => { if (img) img.color = new Color(1f, 1f, 1f, Mathf.Clamp01(2f - 2f * t)); });
                    });
                });
            };
            var open = s.onDone;
            s.outro = 1.7f;
            s.onDone = () => Wait(0.95f, () => { if (!brew) return; brew.color = Color.clear; Sfx.Play("brew"); open(); });
        }

        void StageGate(ActionStage s, TaskActionDef def)
        {
            var open = s.onDone;
            s.outro = 1.6f;
            s.onDone = () =>
            {
                // her paw seals it
                open();
                Vector2 mid = new Vector2(0f, -290f);
                var paw = Part("Seal", s.play, ProcArt.PawPrint, new Color(1f, 0.88f, 1f), mid, new Vector2(170f, 139f));
                var line = paw.gameObject.AddComponent<Outline>();
                line.effectColor = new Color(0.3f, 0.06f, 0.42f, 0.95f);
                line.effectDistance = new Vector2(5f, -5f);
                Tween.Run(0.3f, t => { if (paw) paw.transform.localScale = Vector3.one * Mathf.Lerp(2.4f, 1f, t * t); }, () =>
                {
                    if (!paw) return;
                    Sfx.Play("stamp", 0.8f);
                    Shine(s.play, mid, 520f, new Color(0.85f, 0.5f, 1f));
                    Tween.Run(1f, t => { if (paw) paw.color = new Color(1f, 0.88f, 1f, Mathf.Clamp01(3f - 3f * t)); });
                });
            };
        }

        // ------------------------------------------------------------------ chapter 6
        void StageShards(ActionStage s, TaskActionDef def)
        {
            // glass on a pale ground: a dark line around every piece
            foreach (var shard in s.pieces)
            {
                var line = shard.gameObject.AddComponent<Outline>();
                line.effectColor = new Color(0.27f, 0.07f, 0.35f, 0.9f);
                line.effectDistance = new Vector2(3.5f, 3.5f);
            }
            var open = s.onStep;
            s.onStep = (i, n) =>
            {
                // the piece melts into its mirror, and the whole glass is well again
                open(i, n);
                var p = s.pieces[i];
                Destroy(p.GetComponent<Outline>());
                Shine(s.play, def.openAt[i], 260f, new Color(0.95f, 0.85f, 1f));
                Wait(0.3f, () => Tween.Run(0.25f, t => { if (p) p.color = new Color(1f, 1f, 1f, 1f - t); }));
            };
        }

        void StageCushion(ActionStage s)
        {
            var golge = extra[view].golge;
            var open = s.onDone;
            s.outro = 1.6f;
            if (!golge) return;
            var g = Keep(golge);
            var piece = s.pieces[0].rectTransform;
            s.onDone = () =>
            {
                // he sniffs at it, it goes under him, and he sits down on it
                Tween.Punch(g, 0.06f, 0.3f);
                Wait(0.35f, () =>
                {
                    if (!g || !piece) return;
                    Vector2 a = g.anchoredPosition;
                    Hop(g, a, a + new Vector2(0f, 14.2f), 70f, 0.5f, () =>
                    {
                        golge.color = ChapterScenes.GolgeTint(true);
                        Tween.Punch(g, 0.07f, 0.3f);
                        Sfx.Play("meow", 0.6f, 0.5f);
                        for (int i = 0; i < 2; i++) Heart(s.play, a + new Vector2(-50f + i * 100f, 250f));
                    });
                    Hop(piece, piece.anchoredPosition, new Vector2(252.6f, -158f), 0f, 0.25f, () => { open(); Tween.Run(0.2f, t => { if (piece) piece.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f - t); }); });
                });
            };
        }

        void StageYarn(ActionStage s, TaskActionDef def)
        {
            var golge = extra[view].golge;
            var ball = Part("Yarn", s.play, ProcArt.Room("realm_yarn"), Color.white, def.spots[0], new Vector2(101f, 72f)).rectTransform;
            Vector2 last = new Vector2(110.5f, -280f);
            float roll = 0f;
            void Bounce(Vector2 to, float high)
            {
                float from = roll;
                float side = to.x > ball.anchoredPosition.x ? -1f : 1f;
                roll += side * 360f;
                Hop(ball, ball.anchoredPosition, to, high, 0.45f, () => { Tween.Punch(ball, 0.12f, 0.2f); Sfx.Play("paw", 1.2f, 0.5f); });
                Tween.Run(0.45f, t => { if (ball) ball.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(from, from + side * 360f, t)); }, null, Tween.Key(ball, "r"));
            }
            ball.anchoredPosition = new Vector2(-190f, -290f);
            Bounce(def.spots[0], 120f);   // Kara Pati throws it over
            var all = s.onDone;
            s.outro = 1.9f;
            if (!golge) { s.onStep = (i, n) => Bounce(i < 2 ? def.spots[i + 1] : last, 130f); return; }

            var g = Keep(golge);
            Vector2 seat = g.anchoredPosition;
            // where he lands: just where the ball has been, and at last on it
            Vector2[] land = { new Vector2(150f, -300f), new Vector2(260f, -315f), new Vector2(205f, -300f) };
            s.onStep = (i, n) =>
            {
                Bounce(i < 2 ? def.spots[i + 1] : last, 130f);
                Hop(g, g.anchoredPosition, land[i], 110f, 0.5f, () => { Tween.Punch(g, 0.08f, 0.25f); Sfx.Play("paw", 0.6f); });
            };
            s.onDone = () =>
            {
                Wait(0.6f, () =>
                {
                    if (!g || !action) return;
                    all();
                    golge.sprite = ProcArt.GolgeHappy;   // so long since anybody played with him
                    Sfx.Play("meow", 0.6f, 0.6f);
                    for (int i = 0; i < 3; i++) Heart(s.play, land[2] + new Vector2(-60f + i * 60f, 180f));
                });
                Wait(1.25f, () => { if (g && action) Hop(g, g.anchoredPosition, seat, 90f, 0.45f); });
            };
        }
    }
}
