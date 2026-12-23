using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// A layer of small pictures that fly or glow for a moment: sparkles, the light under a merge, coins on their way to the
    /// purse. The pictures are used again and again, so nothing is made while they move and nothing piles up. What they look
    /// like and how long they take is decided in <see cref="Feel"/>.
    /// </summary>
    public class FeelFx : MonoBehaviour
    {
        const int Most = 24;          // more at once would only be noise (and slow on an old phone)
        const float LongFrame = 0.1f; // after a hiccup they go on from where they were

        public struct Shot
        {
            public Sprite sprite;
            public Color color;
            public Vector2 from, to;
            public float size, sizeEnd, arc, turn, wait, time;
            public bool fade, ease;   // fades away; starts slowly and gets faster
            public int amount;        // what it brings with it (told to Landed): this much gold, or seals
            public bool seals, first, hard;
        }

        class Piece { public RectTransform rt; public Image img; public Shot shot; public float t; public bool on; }

        readonly List<Piece> pieces = new List<Piece>();

        /// <summary>One that carries something has arrived; told at once when there is no picture left to fly. A screen that is
        /// hidden meanwhile goes on where it was when it comes back, and one that closes for good says nothing: whoever
        /// listens is being thrown away too, and a tween started now would leave its runner behind.</summary>
        public event Action<Shot> Landed;

        /// <summary>How many are on their way.</summary>
        public int Busy { get; private set; }

        public static FeelFx Make(string name, RectTransform parent)
        {
            var rt = UIKit.Rect(name, parent).At(Vector2.zero, parent.rect.size);
            var fx = rt.gameObject.AddComponent<FeelFx>();
            fx.enabled = false;
            return fx;
        }

        public void Play(in Shot shot)
        {
            if (!gameObject.activeInHierarchy) { Tell(shot); return; }
            Piece p = null;
            foreach (var x in pieces) if (!x.on) { p = x; break; }
            if (p == null)
            {
                if (pieces.Count >= Most) { Tell(shot); return; }
                p = new Piece { img = UIKit.ImgArt("Fx", transform, shot.sprite, shot.color) };
                p.img.preserveAspect = true;
                p.rt = p.img.rectTransform;
                pieces.Add(p);
            }
            p.shot = shot;
            p.t = -shot.wait;
            p.on = true;
            p.img.sprite = shot.sprite;
            p.rt.gameObject.SetActive(shot.wait <= 0f);
            Busy++;
            Show(p);
            enabled = true;
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, LongFrame);
            for (int i = 0; i < pieces.Count; i++)
            {
                var p = pieces[i];
                if (!p.on) continue;
                p.t += dt;
                if (p.t >= p.shot.time) End(p);
                else if (p.t >= 0f)
                {
                    if (!p.rt.gameObject.activeSelf) p.rt.gameObject.SetActive(true);
                    Show(p);
                }
            }
            if (Busy == 0) enabled = false;
        }

        static void Show(Piece p)
        {
            ref var s = ref p.shot;
            float t = Mathf.Clamp01(p.t / s.time), e = s.ease ? t * t * (3f - 2f * t) : Tween.OutCubic(t);
            var at = Vector2.LerpUnclamped(s.from, s.to, e);
            at.y += Mathf.Sin(t * Mathf.PI) * s.arc;
            float size = Mathf.Lerp(s.size, s.sizeEnd, e);
            p.rt.anchoredPosition = at;
            p.rt.sizeDelta = new Vector2(size, size);
            p.rt.localEulerAngles = new Vector3(0f, 0f, s.turn * e);
            var c = s.color;
            if (s.fade) c.a *= 1f - t * t;
            p.img.color = c;
        }

        void End(Piece p)
        {
            p.on = false;
            p.rt.gameObject.SetActive(false);
            Busy--;
            Tell(p.shot);
        }

        void Tell(in Shot s) { if (s.amount > 0) Landed?.Invoke(s); }
    }
}
