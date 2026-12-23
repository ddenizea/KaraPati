using System;
using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// The last picture of chapter 9: the two old friends hug in front of the lighthouse, Kara Pati and Gölge beside
    /// them. It lies over the lighthouse scene; HomeScreen decides when it shows. Pictures: Rooms/reunion_*, made by
    /// Tools/scene-cut/pieces.js, which also prints where the shadows go.
    /// </summary>
    public class ReunionScene
    {
        static readonly Vector2 SceneSize = new Vector2(1020f, 940f), Lamp = new Vector2(-152.6f, 255.9f);
        const float FadeTime = 0.8f, PairAt = 0.95f, WordsAt = 2.7f;   // seconds from the start of the change

        RectTransform root, pair;
        CanvasGroup fade;
        Image pairImg, pairShadow, glow;
        RectTransform kp, golge;

        public bool Visible => root.gameObject.activeSelf;

        /// <summary>Null when its pictures are missing; the story then ends in the lighthouse, as text only.</summary>
        public static ReunionScene Build(RectTransform scene, Action<Image> catHook)
        {
            foreach (var n in new[] { "bg", "pair", "shadow1", "shadow2", "shadow3" }) if (!ProcArt.Room("reunion_" + n)) return null;
            var r = new ReunionScene { root = UIKit.Rect("Reunion", scene).At(Vector2.zero, SceneSize) };
            r.fade = r.root.gameObject.AddComponent<CanvasGroup>();
            r.Part("Bg", "reunion_bg", Vector2.zero, SceneSize).raycastTarget = true;   // the clues below do not answer
            r.glow = P("LampGlow", r.root, ProcArt.GlowSprite, new Color(1f, 0.85f, 0.45f, 0.3f), Lamp, new Vector2(330f, 330f));
            r.Part("Shadow", "reunion_shadow1", new Vector2(-300.5f, -366.5f), new Vector2(131f, 19f));
            r.pairShadow = r.Part("Shadow", "reunion_shadow2", new Vector2(-115.5f, -377.5f), new Vector2(205f, 25f));
            r.Part("Shadow", "reunion_shadow3", new Vector2(109f, -398.5f), new Vector2(174f, 23f));
            // feet and heights as in ArtRaw/scenes/STATUS.txt; Kara Pati's square has 32 of its 256 pixels free below her
            var cat = r.Stand("KaraPati", ProcArt.SideCat(0, 4), new Vector2(-309.5f, -392.8f), new Vector2(179f, 179f));
            r.pairImg = r.Stand("Pair", ProcArt.Room("reunion_pair"), new Vector2(-104.1f, -383.9f), new Vector2(302.5f, 300.8f));
            var big = r.Stand("Golge", ProcArt.GolgeHappy, new Vector2(105.1f, -407f), new Vector2(186f, 186f));
            r.kp = cat.rectTransform;
            r.pair = r.pairImg.rectTransform;
            r.golge = big.rectTransform;
            catHook(cat);
            r.Show(false);
            return r;
        }

        static Image P(string name, Transform parent, Sprite s, Color c, Vector2 pos, Vector2 size)
        {
            var img = UIKit.ScenePart(name, parent, s, c, size);
            img.rectTransform.At(pos, size);
            return img;
        }

        Image Part(string name, string art, Vector2 pos, Vector2 size) => P(name, root, ProcArt.Room(art), Color.white, pos, size);

        Image Stand(string name, Sprite s, Vector2 feet, Vector2 size)
        {
            var img = P(name, root, s, Color.white, Vector2.zero, size);
            img.rectTransform.pivot = new Vector2(0.5f, 0f);
            img.rectTransform.anchoredPosition = feet;
            return img;
        }

        public void Show(bool on)
        {
            if (root.gameObject.activeSelf != on) root.gameObject.SetActive(on);
        }

        /// <summary>The lighthouse melts into this picture, the two friends come in, and then the talking may start.</summary>
        public void Enter(Action then)
        {
            Show(true);
            Vector2 home = pair.anchoredPosition;
            fade.alpha = 0f;
            pairImg.color = pairShadow.color = Color.clear;
            Sfx.Play("whoosh", 0.7f, 0.6f);
            Tween.Run(FadeTime, t => { if (fade) fade.alpha = Mathf.SmoothStep(0f, 1f, t); });
            Tween.Run(PairAt, t => { }, () =>
            {
                if (!pair) return;
                Sfx.Play("gift", 1.1f, 0.8f);
                Tween.Run(0.5f, t =>
                {
                    if (!pair) return;
                    pairImg.color = pairShadow.color = new Color(1f, 1f, 1f, Mathf.Clamp01(t * 3f));
                    pair.anchoredPosition = home + new Vector2(0f, Mathf.Abs(Mathf.Cos(t * Mathf.PI * 1.5f)) * (1f - t) * 70f);
                }, () =>
                {
                    if (!pair) return;
                    pair.anchoredPosition = home;
                    for (int i = 0; i < 5; i++) HomeScreen.Heart(root, home + new Vector2(-140f + i * 70f, 290f + (i % 2) * 40f));
                    Tween.Punch(kp, 0.1f, 0.35f);
                    Tween.Punch(golge, 0.08f, 0.4f);
                    Sfx.Play("meow", 1.1f, 0.5f);
                });
            });
            Tween.Run(WordsAt, t => { }, () => { if (root) then(); });
        }

        public void Tick(float t)
        {
            float beat = Mathf.Sin(t * 1.6f);
            glow.color = new Color(1f, 0.85f, 0.45f, 0.3f + beat * 0.12f);
            glow.rectTransform.localScale = Vector3.one * (1f + beat * 0.05f);
            pair.localScale = new Vector3(1f, 1f + Mathf.Sin(t * 1.5f) * 0.008f, 1f);
        }
    }
}
