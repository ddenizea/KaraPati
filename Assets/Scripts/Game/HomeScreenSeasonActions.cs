using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>The hands-on tasks of chapters 10-12 (and the great lamp of chapter 9). See HomeScreenDrawnActions.</summary>
    public partial class HomeScreen
    {
        /// <summary>A loose piece: a picture in Rooms, or a thing from the table ("item_CHAIN_LEVEL").</summary>
        static Sprite PieceArt(string id) => id.StartsWith("item_") ? FindAction.Art(id.Substring(5)) : ProcArt.Room(id);

        /// <summary>Where a task of the open scene has its place.</summary>
        Vector2 TargetAt(string id) => ((RectTransform)extra[view].targets[id]).anchoredPosition;

        /// <summary>Tasks that change no picture of the scene.</summary>
        void SetSeasonStage(string id, TaskActionDef def, ActionStage s)
        {
            s.onDone = () => { };
            switch (id)
            {
                case "f_isik": StageLight(s, def); break;
                case "u_parca": case "s_vestiyer": StageSearch(s, "page"); break;
                case "u_dikis": StageSew(s, def); break;
                case "u_is": StageSoot(s, def); break;
                case "g_koro": StageChoir(s, def, "croak"); break;
                case "g_kazan": StageStir(s, def); break;
                case "g_damla": StageDrops(s, def); break;
                case "s_tac": StageCrown(s, def); break;
                case "s_vals": StageChoir(s, def, "glass"); break;
            }
        }

        /// <summary>Tasks with a finished picture that need more than that.</summary>
        void SetSeasonPatchStage(string id, TaskActionDef def, ActionStage s, Image patch)
        {
            var warm = new Color(1f, 0.85f, 0.45f);
            switch (id)
            {
                case "u_dolap": StageCabinet(s, def, patch); break;
                case "u_lamba": case "g_nilufer": case "s_avize": AlsoOnStep(s, i => Shine(s.play, def.openAt != null ? def.openAt[i] : def.spots[i], 240f, warm)); break;
                case "g_malzeme": StageBrew(s, def); break;
                case "s_saat": StageWind(s, def); break;
                case "s_oy": StageBallot(s, def); break;
            }
        }

        static void AlsoOnStep(ActionStage s, System.Action<int> then)
        {
            var before = s.onStep;
            s.onStep = (i, n) => { before?.Invoke(i, n); then(i); };
        }

        // ------------------------------------------------------------------ chapter 10
        void StageCabinet(ActionStage s, TaskActionDef def, Image patch)
        {
            Vector2 place = TargetAt("u_dolap");
            var view2 = CloseUp(s, place, out var dark);
            Part("Ring", view2, ProcArt.Room("library_dial_ring"), Color.white, Vector2.zero, new Vector2(640f, 640f));
            var disc = Part("Disc", view2, ProcArt.Room("library_dial_disc"), Color.white, Vector2.zero, new Vector2(640f, 640f)).rectTransform;
            float turned = def.start - 90f;   // its golden tip points up in the picture
            void Pose() { if (disc) disc.localEulerAngles = new Vector3(0f, 0f, turned); }
            Pose();
            float clicks = 0f;
            s.onTurn = d =>
            {
                turned += d;
                Pose();
                clicks += Mathf.Abs(d);
                if (clicks > 15f) { clicks = 0f; Sfx.Play("click", 1.4f, 0.6f); }
            };
            var open = s.onDone;
            s.outro = 1.5f;
            s.onDone = () =>
            {
                Sfx.Play("stamp", 1.2f);
                Tween.Punch(view2, 0.06f, 0.35f);
                Wait(0.45f, () => { if (view2) CloseUpBack(view2, place, dark); });
                Wait(0.75f, () => { if (!view2) return; Sfx.Play("whoosh", 0.9f); open(); });
            };
        }

        /// <summary>The page from chapter 10 seen close up, with its writing (text of the game, never part of the picture).</summary>
        RectTransform PageView(ActionStage s, string art, out Vector2 place, out Image dark)
        {
            place = TargetAt("u_dikis");
            var page = CloseUp(s, place, out dark);
            Part("Page", page, ProcArt.Room(art), Color.white, Vector2.zero, new Vector2(PageSize, PageSize));
            var head = UIKit.TxtRaw("Heading", page, L.T("Büyüler, 1. cilt"), 48, PageInk, TextAnchor.MiddleCenter, false);
            head.fontStyle = FontStyle.Bold;
            head.rectTransform.At(new Vector2(-114f, 240f), new Vector2(430f, 180f));
            return page;
        }
        const float PageSize = 860f;
        static readonly Color PageInk = new Color(0.36f, 0.18f, 0.09f);

        void StageSew(ActionStage s, TaskActionDef def)
        {
            var page = PageView(s, "page_joined", out var place, out var dark);
            // the sewn page comes out along the way of the finger: stitch by stitch
            var rt = UIKit.Rect("Sewn", page).At(Vector2.zero, new Vector2(PageSize, PageSize));
            var sewn = rt.gameObject.AddComponent<RubCover>();
            sewn.Show(ProcArt.Room("page_sewn"), true);
            page.Find("Heading").SetAsLastSibling();
            s.reveal = sewn;
            s.outro = 1.5f;
            s.onDone = () =>
            {
                sewn.OpenAll(0.3f);
                Shine(s.play, Vector2.zero, 900f, new Color(1f, 0.85f, 0.45f), 0.9f);
                Wait(1f, () => { if (page) CloseUpBack(page, place, dark); });
            };
        }

        void StageSoot(ActionStage s, TaskActionDef def)
        {
            var page = PageView(s, "page_sewn", out var place, out var dark);
            // the clean strip and the line written on it, both only where the soot is wiped away
            var rt = UIKit.Rect("Clean", page).At(new Vector2(-0.7f, -118.7f), new Vector2(680f, 104f));
            var clean = rt.gameObject.AddComponent<RubCover>();
            clean.Show(ProcArt.Room("page_line"), true);
            var line = UIKit.TxtRaw("Line", page, L.T("Feri... kurbağa... prens... gece yarısı."), 33, PageInk, TextAnchor.MiddleCenter, false);
            line.fontStyle = FontStyle.Bold;
            line.rectTransform.At(new Vector2(0f, -119f), new Vector2(660f, 80f));
            line.gameObject.AddComponent<WipedText>().under = clean;
            s.reveal = clean;
            s.onProgress = k => { if (line) line.SetVerticesDirty(); };
            s.outro = 2.6f;   // time to read it
            s.onDone = () =>
            {
                clean.OpenAll(0.3f);
                Tween.Run(0.45f, t => { if (line) line.SetVerticesDirty(); });
                Wait(2.1f, () => { if (page) CloseUpBack(page, place, dark); });
            };
        }

        // ------------------------------------------------------------------ chapters 11 and 12: the choir
        void StageChoir(ActionStage s, TaskActionDef def, string voice)
        {
            var root = extra[view].root;
            if (def.zoom > 0f) ComeNearer(s, def, root);
            var frogs = new Image[DrawnScenes.PondFrogs.Length];
            var home = new Vector2[frogs.Length];
            for (int i = 0; i < frogs.Length; i++)
            {
                frogs[i] = Keep(root.Find("Frog" + (i + 1))).GetComponent<Image>();
                home[i] = frogs[i].rectTransform.anchoredPosition;
            }
            s.voice = voice;
            s.onSing = i =>
            {
                var frog = frogs[i];
                if (!frog) return;
                string art = "pond_frog_" + DrawnScenes.PondFrogs[i];
                frog.sprite = ProcArt.Room(art + "_open");
                if (voice == "glass") Shine(s.play, home[i] + new Vector2(0f, -40f), 130f, new Color(0.7f, 0.92f, 1f), 0.4f);   // its glass rings with it
                Tween.Run(0.4f, t =>
                {
                    if (!frog || !action) return;
                    frog.rectTransform.anchoredPosition = home[i] + new Vector2(0f, Mathf.Sin(t * Mathf.PI) * 24f);
                    if (t > 0.8f) frog.sprite = ProcArt.Room(art + "_closed");
                }, null, Tween.Key(frog.rectTransform, "m"));
            };
            s.outro = 0.2f;   // the action itself adds the time for the last playing
        }

        /// <summary>The scene and the places to touch come nearer together, so that small neighbours are easy to hit.
        /// At the end, on skip and on leaving, the whole scene is seen again.</summary>
        void ComeNearer(ActionStage s, TaskActionDef def, RectTransform scene)
        {
            const string back = "scene_back";
            Tween.Stop(back);   // left and begun again at once
            void Pose(float k)
            {
                float z = Mathf.Lerp(1f, def.zoom, k);
                foreach (var rt in new[] { scene, s.play })
                {
                    if (!rt) continue;
                    rt.localScale = new Vector3(z, z, 1f);
                    rt.anchoredPosition = def.zoomAt * (1f - z);
                }
            }
            Pose(0f);
            float near = 0f;
            string way = Tween.Key(s.play, "zoom");
            Tween.Run(0.45f, t => { if (action) Pose(near = Tween.OutCubic(t)); }, null, way);
            s.onDone = () => Wait(s.outro - 0.5f, () =>
            {
                float a = near;
                Tween.Run(0.45f, t => { if (action) Pose(near = a * (1f - Mathf.SmoothStep(0f, 1f, t))); }, null, way);
            });
            leave = () =>
            {
                Tween.Stop(way);
                float a = near;
                if (a > 0f) Tween.Run(0.3f, t => Pose(a * (1f - Tween.OutCubic(t))), () => Pose(0f), back);
            };
        }

        // ------------------------------------------------------------------ chapter 11
        void StageBrew(ActionStage s, TaskActionDef def)
        {
            Vector2 mouth = new Vector2(344f, -262f);
            s.onStep = (i, n) =>
            {
                var p = s.pieces[i];
                Wait(0.16f, () =>
                {
                    if (!p) return;
                    // in it goes
                    Sfx.Play("bubble", 0.8f + n * 0.15f);
                    FX.Burst(s.play, mouth, new Color(0.6f, 1f, 0.88f), 9);
                    var rt = p.rectTransform;
                    Vector2 a = rt.anchoredPosition;
                    Tween.Run(0.3f, t =>
                    {
                        if (!rt) return;
                        rt.anchoredPosition = Vector2.Lerp(a, mouth, t);
                        rt.localScale = Vector3.one * (1f - 0.7f * t);
                        p.color = new Color(1f, 1f, 1f, Mathf.Clamp01((1f - t) * 2f));
                    }, null, Tween.Key(rt, "s"));
                });
            };
            var open = s.onDone;
            s.outro = 1.2f;
            s.onDone = () => Wait(0.45f, () =>
            {
                open();
                Sfx.Play("brew", 1.1f);
                Shine(s.play, mouth, 340f, new Color(0.6f, 1f, 0.88f), 0.7f);
            });
        }

        void StageStir(ActionStage s, TaskActionDef def)
        {
            Vector2 place = TargetAt("g_kazan");
            var pot = CloseUp(s, place, out var dark);
            Part("Pot", pot, ProcArt.Room("pond_cauldron"), Color.white, Vector2.zero, new Vector2(820f, 692f));
            var ladle = Part("Ladle", pot, ProcArt.Room("pond_ladle"), Color.white, Vector2.zero, new Vector2(120f, 400f)).rectTransform;
            ladle.pivot = new Vector2(0.5f, 0.16f);   // its bowl is what the finger leads
            var stir = (TurnAction)action;
            void Pose()
            {
                if (!ladle || !stir) return;
                Vector2 at = stir.Spot * 0.62f;
                ladle.anchoredPosition = at;
                ladle.localEulerAngles = new Vector3(0f, 0f, -at.x * 0.09f);
            }
            float drop = 0f;
            s.onProgress = k =>
            {
                Pose();
                if (k < drop) return;
                drop = k + 0.06f;
                FX.Burst(s.play, stir.Spot * 0.62f, new Color(0.7f, 1f, 0.9f), 3);
            };
            Wait(0.02f, Pose);   // the action is set up by then
            s.outro = 1.2f;
            s.onDone = () =>
            {
                Sfx.Play("brew", 1.2f);
                Shine(s.play, Vector2.zero, 800f, new Color(0.6f, 1f, 0.88f), 0.8f);
                Wait(0.75f, () => { if (pot) CloseUpBack(pot, place, dark); });
            };
        }

        void StageDrops(ActionStage s, TaskActionDef def)
        {
            Vector2 head = def.spots[0] + new Vector2(0f, 40f), from = head + new Vector2(4f, 118f);
            // the ladle hangs over him, one drop for every touch
            var ladle = Part("Ladle", s.play, ProcArt.Room("pond_ladle"), Color.white, from, new Vector2(66f, 220f)).rectTransform;
            ladle.pivot = new Vector2(0.5f, 0.16f);
            ladle.anchoredPosition = from;
            ladle.localEulerAngles = new Vector3(0f, 0f, -62f);
            Tween.Pop(ladle, 0.3f);
            var aqua = new Color(0.45f, 1f, 0.85f);
            s.onStep = (i, n) =>
            {
                Tween.Run(0.3f, t => { if (ladle) ladle.localEulerAngles = new Vector3(0f, 0f, -62f - Mathf.Sin(t * Mathf.PI) * 22f); }, null, Tween.Key(ladle, "r"));
                var drop = Part("Drop", s.play, ProcArt.GlowSprite, aqua, from, new Vector2(56f, 56f));
                Tween.Run(0.28f, t => { if (drop) drop.rectTransform.anchoredPosition = Vector2.Lerp(from, head, t * t); }, () =>
                {
                    if (!drop) return;
                    Destroy(drop.gameObject);
                    Sfx.Play("bubble", 1f + n * 0.2f);
                    FX.Burst(s.play, head, aqua, 5 + n * 3);
                    Shine(s.play, head, 180f + n * 70f, aqua, 0.5f);
                });
            };
            s.outro = 0.7f;
        }

        // ------------------------------------------------------------------ chapter 12
        void StageWind(ActionStage s, TaskActionDef def)
        {
            var key = Part("Key", s.play, ProcArt.Room("ballroom_key"), Color.white, def.spots[0], new Vector2(84f, 98f));
            key.rectTransform.pivot = new Vector2(0.5f, 0.09f);   // its end sits in the middle of the dial
            key.rectTransform.anchoredPosition = def.spots[0];
            Tween.Pop(key.transform, 0.3f);
            float turned = 0f, clicks = 0f;
            s.onTurn = d =>
            {
                turned += d;
                if (key) key.rectTransform.localEulerAngles = new Vector3(0f, 0f, turned);
                clicks += Mathf.Abs(d);
                if (clicks > 30f) { clicks = 0f; Sfx.Play("click", 0.9f, 0.7f); }
            };
            var open = s.onDone;
            s.outro = 1.5f;
            s.onDone = () =>
            {
                FadeOut(key, 0.25f);
                Wait(0.2f, open);
                for (int i = 0; i < 3; i++) Wait(0.25f + i * 0.4f, () => { if (action) { Sfx.Note("glass", 0.5f); Shine(s.play, def.spots[0], 220f, new Color(1f, 0.9f, 0.6f), 0.4f); } });   // it strikes
            };
        }

        void StageBallot(ActionStage s, TaskActionDef def)
        {
            Sfx.Play("stamp", 1.6f, 0.7f);   // the little key has done its work: only the ribbon is left
            var open = s.onDone;
            s.reveal = null;                 // nothing is seen of the open box before the end
            s.outro = 1.1f;
            s.onDone = () =>
            {
                Sfx.Play("whoosh", 1.2f);
                Vector2 box = TargetAt("s_oy");
                Puff(s.play, box);
                open();
                Shine(s.play, box + new Vector2(0f, 50f), 340f, new Color(1f, 0.85f, 0.45f));
            };
        }

        void StageCrown(ActionStage s, TaskActionDef def)
        {
            s.pieces = new[] { Part("Crown", s.play, PieceArt(def.pieces[0]), Color.white, def.from[0] + new Vector2(0f, 40f), def.sizes[0]) };
            s.outro = 0.9f;
            s.onDone = () =>
            {
                Sfx.Play("gift");
                Shine(s.play, def.spots[0], 300f, new Color(1f, 0.85f, 0.45f));
                Heart(s.play, def.spots[0] + new Vector2(0f, 30f));
            };
        }
    }
}
