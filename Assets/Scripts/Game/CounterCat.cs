using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// Kara Pati on the shop counter, between the first and the second customer. She waits, blinks, looks at who comes in,
    /// is glad about a served order and very glad about a big one, dozes off when nobody touches the screen, and shows the
    /// next useful job when she is tapped. She never leaves her place, never does anything herself and covers nobody:
    /// the measures come from the widest customers and the lowest bubbles.
    /// </summary>
    public class CounterCat : MonoBehaviour
    {
        /// <summary>A later one interrupts an earlier one, never the other way round.</summary>
        public enum Mood { Wait, Doze, Look, Wake, Point, Glad, Cheer }

        // place, in the order area: x from its middle, y from its top
        const float X = -156f, FootY = -228f, Size = 142f;
        const float FootLine = 1f - 222f / 256f;   // where the paws stand in every picture
        const float TouchY = -163f;
        static readonly Vector2 TouchSize = new Vector2(120f, 130f), ShadowSize = new Vector2(96f, 14f);

        // seconds
        const float BlinkTime = 0.12f, BlinkMin = 6f, BlinkMax = 10f;
        const float LookAfter = 0.6f, GladTime = 0.9f, CheerTime = 1.6f, WakeTime = 0.3f, PointTime = 1.8f;
        const float DozeAfter = 30f, BreathTime = 3f, Breath = 0.015f;
        const float DozeSize = 0.93f;              // lying down she is drawn wider than sitting
        const float CheerLater = 10f;              // away from the table longer than this: the cheer is forgotten
        const float HopTime = 0.4f, HopEvery = 2.5f, GladHop = 8f, CheerHop = 12f;
        const float TurnTime = 0.12f;
        const int TellAt = 5;                      // orders served before she says that she can be tapped
        const float TellAfter = 1.5f;

        // the paw that shows the way
        const float SlideFrom = 0.3f, SlideTime = 1f, FadeTime = 0.3f;
        const float ShowSwell = 0.16f, ArriveSwell = 0.18f;
        static readonly Vector2 PawOffset = new Vector2(30f, -40f);

        GameManager GM => GameManager.I;
        OrderPanel orders;
        RectTransform body, touchArea;
        Image picture;
        readonly Sprite[] poses = new Sprite[7];
        Sprite blink;
        readonly Image[] stars = new Image[3];
        static readonly Vector2[] starAt = { new Vector2(-50f, 98f), new Vector2(50f, 104f), new Vector2(52f, 34f) };

        public Mood Now { get; private set; }
        public RectTransform TouchArea => touchArea;
        float moodAt, moodEnd;                     // unscaled time; the end counts only for the moods that end by themselves
        float touchedAt, blinkAt, hopAt = -99f, hopHigh, facing = 1f, wantFacing = 1f, leftAt;
        int hops;
        bool touching, cheerDue, pointNext, tapped, told;

        // ------------------------------------------------------------------ build
        /// <summary>Called between the counter and what lies on it, so the order of the layers comes by itself.</summary>
        public static CounterCat Make(OrderPanel orders, RectTransform area)
        {
            var root = UIKit.Rect("CounterCat", area);
            UIKit.Stretch(root);
            var cat = root.gameObject.AddComponent<CounterCat>();
            cat.orders = orders;
            cat.Build(root);
            cat.Settle();
            return cat;
        }

        void Build(RectTransform root)
        {
            var top = new Vector2(0.5f, 1f);
            var shadow = UIKit.ImgArt("Shadow", root, ProcArt.Circle, new Color(0.2f, 0.1f, 0.05f, 0.25f));
            shadow.preserveAspect = false;
            shadow.raycastTarget = false;
            shadow.rectTransform.Anchor(top, new Vector2(0.5f, 0.5f)).At(new Vector2(X, FootY), ShadowSize);

            picture = UIKit.ImgArt("Picture", root, null, Color.white);
            picture.raycastTarget = false;
            body = picture.rectTransform;
            body.Anchor(top, new Vector2(0.5f, FootLine)).At(new Vector2(X, FootY), new Vector2(Size, Size));   // she grows and turns on her paws
            poses[(int)Mood.Wait] = ProcArt.SideCat(0, 4);
            poses[(int)Mood.Doze] = ProcArt.SideCat(0, 5);
            poses[(int)Mood.Look] = ProcArt.KaraPati("look");
            poses[(int)Mood.Point] = ProcArt.KaraPati("point");
            poses[(int)Mood.Glad] = ProcArt.KaraPati("happy");
            poses[(int)Mood.Cheer] = ProcArt.KaraPati("cheer");
            poses[(int)Mood.Wake] = blink = ProcArt.KaraPati("blink");

            for (int i = 0; i < stars.Length; i++)
            {
                stars[i] = UIKit.ImgArt("Star", root, ProcArt.Sparkle, new Color(1f, 0.85f, 0.4f));
                stars[i].raycastTarget = false;
                stars[i].rectTransform.Anchor(top, new Vector2(0.5f, 0.5f)).At(new Vector2(X, FootY) + starAt[i], new Vector2(26f, 26f));
                stars[i].enabled = false;
            }

            var touch = UIKit.ImgArt("Touch", root, null, new Color(1f, 1f, 1f, 0f));
            touch.raycastTarget = true;
            touchArea = touch.rectTransform;
            touchArea.Anchor(top, new Vector2(0.5f, 0.5f)).At(new Vector2(X, TouchY), TouchSize);
            var b = touch.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(Tap);
        }

        // ------------------------------------------------------------------ what happens around her
        /// <summary>Sits and waits, whatever was going on (the screen opens, another save).</summary>
        public void Settle()
        {
            Enter(Mood.Wait, 0f);
            touchedAt = Time.unscaledTime;
            blinkAt = touchedAt + Random.Range(BlinkMin, BlinkMax);
            hops = 0;
            facing = wantFacing = 1f;
            pointNext = false;
            touching = false;
            HideStars();
            StopShowing();
        }

        public void Forget() { cheerDue = false; Settle(); }

        /// <summary>Somebody new walks in from the right.</summary>
        public void Arriving()
        {
            if (!GM || !GM.Board || GM.Board.AnyHeld) return;
            Raise(Mood.Look, LookAfter);
        }

        /// <summary>An order was given; the first customer stands behind her, so she turns round.</summary>
        public void Glad(int slot)
        {
            StopShowing();
            if (!Raise(Mood.Glad, GladTime)) return;
            wantFacing = slot == 0 && !Motion.Calm ? -1f : 1f;
            Hop(1, GladHop);
        }

        /// <summary>Something big: she waits until nobody talks and the table is there again.</summary>
        public void Cheer() { cheerDue = true; leftAt = Time.unscaledTime; }

        void OnEnable()
        {
            if (!picture) return;
            if (Time.unscaledTime - leftAt > CheerLater) cheerDue = false;
            Settle();
        }

        void OnDisable() => leftAt = Time.unscaledTime;

        bool Raise(Mood m, float seconds)
        {
            if (m < Now) return false;
            Enter(m, seconds);
            return true;
        }

        void Enter(Mood m, float seconds)
        {
            Now = m;
            moodAt = Time.unscaledTime;
            moodEnd = moodAt + seconds;
            if (m != Mood.Glad) wantFacing = 1f;
        }

        void Hop(int times, float high)
        {
            float now = Time.unscaledTime;
            if (Motion.Calm || now - hopAt < HopEvery) return;
            hopAt = now;
            hops = times;
            hopHigh = high;
        }

        // ------------------------------------------------------------------ every frame
        static bool Pressed => (Touchscreen.current != null && Touchscreen.current.press.isPressed) || (Mouse.current != null && Mouse.current.leftButton.isPressed);

        void Update()
        {
            if (!GM || !GM.Board || !GM.Tut) return;
            float now = Time.unscaledTime;
            bool press = Pressed, guide = GM.Tut.Active || GM.Tut.HintActive, talk = GM.ModalOpen;
            if (press && !touching && Now == Mood.Doze) Enter(Mood.Wake, WakeTime);
            touching = press;
            if (press || guide || talk) touchedAt = now;
            if (press && showing && GM.Board.AnyHeld) StopShowing();   // the player goes to work

            if (cheerDue && !talk && GM.OnBoard)
            {
                cheerDue = false;
                StopShowing();
                Enter(Mood.Cheer, CheerTime);
                hopAt = -99f;
                Hop(2, CheerHop);
            }
            if (Now == Mood.Look && orders.SomebodyWalks) moodEnd = now + LookAfter;
            if (Now > Mood.Doze && now >= moodEnd)
            {
                bool woke = Now == Mood.Wake;
                Enter(Mood.Wait, 0f);
                if (woke && pointNext) ShowNext();
                pointNext = false;
            }
            if (Now == Mood.Wait && now - touchedAt >= DozeAfter) Enter(Mood.Doze, 0f);
            if (!told && Now == Mood.Wait && now - touchedAt >= TellAfter) Tell();
            Draw(now);
            MovePaw(now);
        }

        void Draw(float now)
        {
            var pose = poses[(int)Now];
            if (Now == Mood.Wait && now >= blinkAt)
            {
                if (now < blinkAt + BlinkTime && !Motion.Calm) pose = blink;
                else blinkAt = now + Random.Range(BlinkMin, BlinkMax);
                if (touching && GM.Board.AnyHeld) { pose = poses[(int)Mood.Wait]; blinkAt = now + 1f; }   // quiet while the player drags
            }
            if (picture.sprite != pose) picture.sprite = pose;

            facing = Motion.Calm ? 1f : Mathf.MoveTowards(facing, wantFacing, Time.unscaledDeltaTime * 2f / TurnTime);
            float breath = Now == Mood.Doze && !Motion.Calm ? 1f + Mathf.Sin((now - moodAt) * Mathf.PI * 2f / BreathTime) * Breath : 1f;
            float size = Now == Mood.Doze ? DozeSize : 1f;
            body.localScale = new Vector3(facing * size, breath * size, 1f);   // from the paws, which stay where they are
            float hop = (now - hopAt) / HopTime;
            float y = hop < hops ? Mathf.Abs(Mathf.Sin(hop * Mathf.PI)) * hopHigh : 0f;
            body.anchoredPosition = new Vector2(X, FootY + y);

            // three little stars, once
            bool shine = Now == Mood.Cheer && !Motion.Calm;
            for (int i = 0; i < stars.Length; i++)
            {
                float k = shine ? (now - moodAt - i * 0.2f) / 0.8f : 1f;
                bool on = k > 0f && k < 1f;
                if (stars[i].enabled != on) stars[i].enabled = on;
                if (on) stars[i].rectTransform.localScale = Vector3.one * Mathf.Sin(k * Mathf.PI);
            }
        }

        void HideStars() { foreach (var s in stars) s.enabled = false; }

        // ------------------------------------------------------------------ "what now?"
        /// <summary>Once, in the first quiet moment after the fifth order: she can be asked.</summary>
        void Tell()
        {
            if (GM.Served < TellAt || GM.Tut.Teaching || GM.Cats.FirstLessons) return;
            told = true;
            if (GM.FirstTime("kp_tap")) GM.Tut.TapHint(touchArea, L.T("Takılırsan Kara Pati'ye dokun, sıradaki işi göstersin."), () => tapped);
        }

        void Tap()
        {
            tapped = true;
            Sfx.Play("paw", 1.25f, 0.5f);
            if (GM.Tut.Active || GM.Tut.HintActive || showing) return;
            if (Now == Mood.Wake) pointNext = true;   // first the eyes open
            else ShowNext();
        }

        Tutorial.Pointer paw;
        RectTransform from, to;
        bool showing, slide, arrived;
        float showAt;

        void ShowNext()
        {
            var table = GM.Board;
            var job = NextJob.Find(GM);
            from = null;
            to = job.button ? job.button : table.ViewRect(job.to);
            slide = arrived = false;
            switch (job.kind)
            {
                case NextJob.Kind.Rest: GM.Toast(L.T("Biraz dinlenelim, enerji dolunca devam ederiz.")); return;
                case NextJob.Kind.TableFull: GM.Toast(L.T("Masa dolu! Birleştir ya da sat.")); return;
                case NextJob.Kind.Merge:
                case NextJob.Kind.MergeAny:
                case NextJob.Kind.Brew:
                    from = table.ViewRect(job.from);
                    slide = true;
                    Tween.Punch(from, ArriveSwell);
                    break;
                case NextJob.Kind.Source:
                    if (to) table.PulseSource(job.chain, new Vector2Int(-1, -1));
                    break;
                default:
                    Tween.Swell(to, ShowSwell, 2, 0.9f);
                    break;
            }
            if (!to) return;
            Raise(Mood.Point, PointTime);
            showing = true;
            showAt = Time.unscaledTime;
            if (paw == null) paw = new Tutorial.Pointer((RectTransform)orders.transform.parent);
            paw.Show(slide && !Motion.Calm, Motion.Calm ? to : null, Motion.Calm ? from : null);
        }

        void StopShowing()
        {
            showing = false;
            paw?.Hide();
        }

        /// <summary>The paw slides once from the one to the other. In calm mode nothing slides: a frame stands round each of them.</summary>
        void MovePaw(float now)
        {
            if (!showing) return;
            float t = now - showAt;
            if (t >= PointTime || !to || (slide && !from) || GM.ModalOpen) { StopShowing(); return; }
            if (!slide || Motion.Calm) return;
            float k = Mathf.Clamp01((t - SlideFrom) / SlideTime);
            paw.Move(from, to, Mathf.SmoothStep(0f, 1f, k), PawOffset, Mathf.Clamp01((PointTime - t) / FadeTime));
            if (k >= 1f && !arrived) { arrived = true; Tween.Punch(to, ArriveSwell); }
        }
    }
}
