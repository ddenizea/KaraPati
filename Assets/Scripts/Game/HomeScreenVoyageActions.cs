using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>The hands-on tasks of chapters 7-9 that need more than their finished picture. See HomeScreenDrawnActions.</summary>
    public partial class HomeScreen
    {
        /// <summary>A thing that lies in the scene under the still hidden finished picture; it goes when the action ends.</summary>
        Image Under(Image patch, string art, Vector2 at, Vector2 size)
        {
            var img = Part("Under", patch.transform.parent, ProcArt.Room(art), Color.white, at, size);
            img.transform.SetSiblingIndex(patch.transform.GetSiblingIndex() + 1);
            var tidy = leave;
            leave = () => { tidy(); if (img) Destroy(img.gameObject); };
            return img;
        }

        static void FadeOut(Image img, float dur) => Tween.Run(dur, t => { if (img) img.color = new Color(1f, 1f, 1f, 1f - t); });

        // ------------------------------------------------------------------ chapter 7
        void StageSign(ActionStage s, TaskActionDef def, Image patch)
        {
            // the bare post, and in front of it the board, hanging by its nail
            Under(patch, "harbor_post", new Vector2(-329f, 17.5f), new Vector2(138f, 125f));
            var sign = Part("Sign", s.play, ProcArt.Room("harbor_sign"), Color.white, Vector2.zero, new Vector2(120f, 75f)).rectTransform;
            Vector2 crooked = new Vector2(-351.7f, 54.3f), straight = new Vector2(-370.2f, 40f), nail = new Vector2(-41.2f, 10.5f);   // the nail, seen from the middle of the board
            float turned = def.start;
            void Pose()
            {
                if (!sign) return;
                float k = 1f - Mathf.Clamp01(Mathf.Abs(turned / def.start));
                sign.localEulerAngles = new Vector3(0f, 0f, turned);
                sign.anchoredPosition = Vector2.Lerp(crooked, straight, k) - (Vector2)(Quaternion.Euler(0f, 0f, turned) * nail);
            }
            Pose();
            s.onTurn = d => { turned += d; Pose(); };
            var open = s.onDone;
            s.outro = 0.9f;
            s.onDone = () => { Sfx.Play("stamp", 1.1f); open(); };
        }

        void StageLoad(ActionStage s, TaskActionDef def)
        {
            // what is put down stands behind the boat's side from then on, as the finished picture shows it
            var open = s.onStep;
            s.onStep = (i, n) =>
            {
                open(i, n);
                var p = s.pieces[i];
                Wait(0.35f, () => { if (p) FadeOut(p, 0.2f); });
            };
        }

        // ------------------------------------------------------------------ chapter 8
        void StageCompass(ActionStage s, TaskActionDef def, Image patch)
        {
            Vector2 place = patch.rectTransform.anchoredPosition;
            var view = CloseUp(s, place, out var dark);
            Part("Case", view, ProcArt.Room("wreck_compass"), Color.white, Vector2.zero, new Vector2(387f, 420f));
            // the needle lies flat and is seen at a slant: a squeezed holder, the needle turning in it
            const float slant = 0.7f;
            var flat = UIKit.Rect("Flat", view).At(def.spots[0], new Vector2(260f, 260f));
            flat.localScale = new Vector3(1f, slant, 1f);
            var needle = Part("Needle", flat, ProcArt.Room("wreck_needle"), Color.white, Vector2.zero, new Vector2(75f, 260f)).rectTransform;
            float turned = def.start;
            void Pose()   // its red end points to the finger
            {
                float a = turned * Mathf.Deg2Rad;
                if (needle) needle.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(Mathf.Sin(a) / slant, Mathf.Cos(a)) * Mathf.Rad2Deg - 90f);
            }
            Pose();
            s.onTurn = d => { turned += d; Pose(); };
            var open = s.onDone;
            s.outro = 1.5f;
            s.onDone = () =>
            {
                Tween.Punch(view, 0.06f, 0.35f);
                Shine(s.play, new Vector2(307f, 330f), 380f, new Color(1f, 0.9f, 0.6f), 1.1f);   // there it stands, the lighthouse
                Wait(0.7f, () => { if (!view) return; open(); CloseUpBack(view, place, dark); });
            };
        }

        void StageLog(ActionStage s)
        {
            var all = s.onDone;
            s.outro = 0.9f;
            s.onStep = (i, n) =>
            {
                Sfx.Play("page", 0.9f + n * 0.1f);
                if (n == 1) { all(); return; }   // it lies open
                // a page goes over
                var page = Part("Page", s.play, ProcArt.Room("wreck_page"), Color.white, Vector2.zero, new Vector2(67f, 51f));
                var rt = page.rectTransform;
                rt.pivot = new Vector2(0.12f, 0.5f);
                rt.anchoredPosition = new Vector2(-194.5f - 67f * 0.38f, 80.5f);
                Tween.Run(0.4f, t =>
                {
                    if (!rt) return;
                    float a = Mathf.Cos(t * Mathf.PI);
                    rt.localScale = new Vector3(a, 1f + 0.25f * Mathf.Sin(t * Mathf.PI), 1f);
                    page.color = new Color(1f, 1f, 1f, Mathf.Clamp01((1f - t) * 4f));
                }, () => { if (rt) Destroy(rt.gameObject); });
            };
            s.onDone = () => { };
        }

        void StageSpyglass(ActionStage s, TaskActionDef def)
        {
            var open = s.onDone;
            s.outro = 3.6f;
            s.onDone = () =>
            {
                open();
                // a look through it: somebody stands up there in the lamp room
                Wait(0.35f, () =>
                {
                    if (!action) return;
                    Vector2 lens = def.spots[0];
                    var view = CloseUp(s, lens, out var dark);
                    LensRim(view);
                    Part("Seen", view, ProcArt.Room("wreck_viewempty"), Color.white, Vector2.zero, new Vector2(480f, 480f));
                    var she = Part("Feri", view, ProcArt.Room("wreck_view"), Color.clear, Vector2.zero, new Vector2(480f, 480f));
                    Wait(0.8f, () => Tween.Run(0.5f, t => { if (she) she.color = new Color(1f, 1f, 1f, t); }));
                    Wait(2.6f, () => { if (view) CloseUpBack(view, lens, dark); });
                });
            };
        }

        void StagePostChest(ActionStage s, TaskActionDef def)
        {
            var chest = Part("Chest", s.play, ProcArt.Room("wreck_chest"), Color.white, new Vector2(50.5f, 7f), new Vector2(147f, 120f));
            var rt = chest.rectTransform;
            s.onStep = (i, n) =>
            {
                Sfx.Play("stamp", 0.8f + n * 0.2f, 0.5f);
                Tween.Run(0.35f, t =>
                {
                    if (!rt) return;
                    float k = Mathf.Sin(t * Mathf.PI);   // only ever bigger than the picture under it
                    rt.localScale = Vector3.one * (1f + 0.07f * k);
                    rt.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * Mathf.PI * 3f) * 2f * k * Motion.Sway);
                }, null, Tween.Key(rt, "s"));
            };
            var open = s.onDone;
            s.outro = 2.2f;
            s.onDone = () => Wait(0.35f, () =>
            {
                Sfx.Play("whoosh", 1.2f);
                open();
                FadeOut(chest, 0.25f);
                // the letter that never arrived
                Vector2 from = new Vector2(55f, 30f), to = new Vector2(0f, 60f);
                Wait(0.45f, () =>
                {
                    if (!action) return;
                    Shine(s.play, to, 560f, new Color(1f, 0.9f, 0.6f), 1.5f);
                    var letter = Part("Letter", s.play, ProcArt.Room("letter_witch"), Color.white, from, new Vector2(250f, 250f)).rectTransform;
                    letter.localScale = Vector3.zero;
                    Sfx.Play("page", 0.9f);
                    Tween.Run(0.6f, t =>
                    {
                        if (!letter) return;
                        letter.anchoredPosition = Vector2.Lerp(from, to, Tween.OutCubic(t));
                        letter.localScale = Vector3.one * Mathf.LerpUnclamped(0.2f, 1f, Tween.OutBack(t));
                        letter.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * Mathf.PI * 2f) * 7f * Motion.Sway);
                    });
                });
            });
        }

        // ------------------------------------------------------------------ chapter 9
        void StagePhoto(ActionStage s)
        {
            var open = s.onDone;
            s.outro = 1.3f;
            s.onDone = () =>
            {
                open();
                Shine(s.play, new Vector2(35f, 45f), 260f, new Color(1f, 0.85f, 0.6f), 1.1f);
                Heart(s.play, new Vector2(35f, 90f));
            };
        }

        void StageLamp(ActionStage s, TaskActionDef def)
        {
            Vector2 wick = new Vector2(0f, 292f);
            var flame = Part("Flame", s.play, ProcArt.Flame, Color.white, wick, new Vector2(40f, 40f));
            var glow = Part("Glow", s.play, ProcArt.GlowSprite, Color.clear, def.spots[0], new Vector2(360f, 360f));
            flame.transform.localScale = Vector3.zero;
            float lit = 0f;
            s.onStep = (i, n) =>
            {
                float a = lit;
                lit = n / 3f;
                Sfx.Play("bubble", 0.8f + n * 0.2f, 0.7f);
                Tween.Run(0.35f, t =>
                {
                    if (!flame) return;
                    float k = Mathf.Lerp(a, lit, Tween.OutCubic(t));
                    flame.transform.localScale = Vector3.one * (0.5f + 0.7f * k);
                    glow.color = new Color(1f, 0.82f, 0.4f, 0.5f * k);
                }, null, "lamp_grow");
            };
            var open = s.onDone;
            s.outro = 1.4f;
            s.onDone = () => Wait(0.35f, () =>
            {
                open();
                Shine(s.play, def.spots[0], 900f, new Color(1f, 0.88f, 0.5f), 1.1f);
                Tween.Run(0.4f, t => { if (flame) { flame.color = new Color(1f, 1f, 1f, 1f - t); glow.color = new Color(1f, 0.82f, 0.4f, 0.5f * (1f - t)); } });
            });
        }

        void StageLight(ActionStage s, TaskActionDef def)
        {
            var beam = DrawnScenes.Beam(s.play, def.spots[0]);
            float turned = def.start;
            void Pose() { if (beam) beam.rectTransform.localEulerAngles = new Vector3(0f, 0f, turned); }
            Pose();
            Tween.Run(0.5f, t => { if (beam) beam.color = DrawnScenes.BeamColor(0.62f * t); });
            s.onTurn = d => { turned += d; Pose(); };
            s.outro = 0.8f;
            s.onDone = () => Sfx.Play("ready", 0.8f);
        }
    }
}
