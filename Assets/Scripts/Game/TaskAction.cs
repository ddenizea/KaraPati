using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>What a hands-on task works with. HomeScreen fills it: the same action can move any scene's pieces.</summary>
    public class ActionStage
    {
        public RectTransform play;    // over the scene, same units, cut off at the card's edge
        public RectTransform over;    // the same place, not cut off (paw, things that fly to the list)
        public RectTransform slots;   // room for the wanted things in the panel under the scene
        public Text says;             // the sentence in that panel
        public Image cover;           // Rub: the dirt that goes away under the finger (none: stroking)
        public Image[] pieces;        // Place: what is dragged
        public Sprite knob;           // Turn: what goes round with the finger
        public Action<int, int> onStep;     // spot (or piece), how many times
        public Action<float> onProgress;    // 0 to 1
        public Action onDone;               // the last beat, before the task is paid
        public float outro = 0.5f;          // how long that beat lasts
    }

    /// <summary>The touch area of an action: one finger at a time, places in scene units.</summary>
    public class ActionPad : MonoBehaviour, IPointerDownHandler, IInitializePotentialDragHandler, IDragHandler, IPointerUpHandler
    {
        public Action<Vector2> onDown, onMove;
        public Action onUp;
        bool held;
        int finger;

        static Vector2 Local(RectTransform rt, PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var p);
            return p;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (held || !enabled) return;
            held = true;
            finger = e.pointerId;
            onDown?.Invoke(Local((RectTransform)transform, e));
        }

        // the smallest movement counts at once
        public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;

        public void OnDrag(PointerEventData e)
        {
            if (held && enabled && e.pointerId == finger) onMove?.Invoke(Local((RectTransform)transform, e));
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (!held || e.pointerId != finger) return;
            held = false;
            if (enabled) onUp?.Invoke();
        }
    }

    /// <summary>
    /// One hands-on story task. No clock, no score, no way to fail: it only ends well, or the player leaves it.
    /// It never touches the save; HomeScreen calls DoTask once when it is finished or skipped.
    /// A player who stops gets help: the next place glows, then a paw shows the movement.
    /// </summary>
    public abstract class TaskAction : MonoBehaviour
    {
        protected TaskActionDef def;
        protected ActionStage stage;
        protected RectTransform Play => stage.play;
        Action finished;
        ActionPad pad;
        Image glow, paw;
        float idle, demo = -1f, outro;
        bool ended;

        const float DemoTime = 1.9f, DemoPause = 2.5f;
        static readonly Color PawColor = new Color(1f, 0.92f, 0.75f);
        protected static readonly Color Gold = new Color(1f, 0.85f, 0.45f);

        public bool Ended => ended;
        /// <summary>Where the next thing to do is.</summary>
        public abstract Vector2 Spot { get; }
        /// <summary>Where the showing paw is; k runs from 0 to 1.</summary>
        protected virtual Vector2 DemoAt(float k) => Spot;
        /// <summary>The paw taps instead of sliding.</summary>
        protected virtual bool DemoTaps => false;
        protected virtual bool HasIdleHelp => true;

        protected abstract void Build();
        protected virtual void Down(Vector2 p) { }
        protected virtual void Move(Vector2 p) { }
        protected virtual void Up() { }
        protected virtual void Tick(float dt) { }

        public static TaskAction Create(TaskKind kind, GameObject on)
        {
            switch (kind)
            {
                case TaskKind.Touch: return on.AddComponent<TouchAction>();
                case TaskKind.Rub: return on.AddComponent<RubAction>();
                case TaskKind.Place: return on.AddComponent<PlaceAction>();
                case TaskKind.Turn: return on.AddComponent<TurnAction>();
                case TaskKind.Trace: return on.AddComponent<TraceAction>();
                case TaskKind.Find: return on.AddComponent<FindAction>();
                default: return null;
            }
        }

        /// <summary>showHow: the player meets this movement for the first time, so the paw shows it once.</summary>
        public void Begin(TaskActionDef d, ActionStage s, bool showHow, Action onFinished)
        {
            def = d;
            stage = s;
            finished = onFinished;
            pad = stage.play.gameObject.AddComponent<ActionPad>();
            pad.onDown = p => { Touched(); Down(p); };
            pad.onMove = p => { Touched(); if (!ended) Move(p); };
            pad.onUp = () => { if (!ended) Up(); };
            Build();
            glow = UIKit.ImgArt("HelpGlow", stage.play, ProcArt.GlowSprite, Color.clear);
            glow.rectTransform.sizeDelta = new Vector2(300f, 300f);
            paw = UIKit.ImgArt("Paw", stage.over, ProcArt.PawPrint, Color.clear);
            paw.rectTransform.sizeDelta = new Vector2(120f, 120f);
            paw.rectTransform.localEulerAngles = new Vector3(0f, 0f, 25f);
            var line = paw.gameObject.AddComponent<Outline>();
            line.effectColor = Theme.Outline;
            line.effectDistance = new Vector2(4f, -4f);
            if (showHow && HasIdleHelp) demo = 0f;
        }

        void Touched()
        {
            idle = 0f;
            demo = -1f;
        }

        /// <summary>A small answer to every step: sparkles and a sound that climbs with the work.</summary>
        protected void Cheer(Vector2 at, float progress, int sparks = 7, string sound = "pop")
        {
            Sfx.Play(sound, 0.95f + progress * 0.35f);
            FX.Burst(stage.play, at, Gold, sparks);
        }

        protected void Finish()
        {
            if (ended) return;
            ended = true;
            pad.enabled = false;
            outro = stage.outro;
            stage.onDone?.Invoke();
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (ended)
            {
                glow.color = paw.color = Color.clear;
                if (outro < 0f) return;
                outro -= dt;
                if (outro < 0f) finished?.Invoke();
                return;
            }
            Tick(dt);
            if (ended) return;
            if (GameManager.I != null && GameManager.I.ModalOpen) return;   // a window lies over the scene: help can wait

            idle += dt;
            bool help = HasIdleHelp && idle >= TaskActions.GlowAfter;
            glow.color = help ? new Color(1f, 0.88f, 0.5f, 0.45f + Mathf.Sin(idle * 5f) * 0.2f) : Color.clear;
            if (help)
            {
                glow.rectTransform.anchoredPosition = Spot;
                glow.transform.SetAsLastSibling();
            }
            if (HasIdleHelp && demo < 0f && idle >= TaskActions.ShowAfter) demo = 0f;
            if (demo < 0f) { paw.color = Color.clear; return; }
            demo += dt;
            float k = demo / DemoTime;
            if (k >= 1f)
            {
                paw.color = Color.clear;
                if (demo < DemoTime + DemoPause) return;
                demo = idle >= TaskActions.ShowAfter ? 0f : -1f;   // the first showing runs once; a stuck player sees it again and again
                return;
            }
            float a = Mathf.Clamp01(Mathf.Min(k, 1f - k) * 8f);
            paw.color = new Color(PawColor.r, PawColor.g, PawColor.b, a);
            var pos = DemoAt(Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((k - 0.12f) / 0.76f)));
            if (DemoTaps) pos += new Vector2(1f, -1f) * (Mathf.Abs(Mathf.Cos(k * Mathf.PI * 3f)) * 26f);
            paw.rectTransform.anchoredPosition = pos + new Vector2(26f, -36f);
        }
    }

    // ---------------------------------------------------------------------- touch
    /// <summary>Touch every glowing place; sliding over them counts too.</summary>
    public class TouchAction : TaskAction
    {
        int[] taps;
        Image[] marks;
        int over = -1;
        float clock;

        public override Vector2 Spot => def.spots[Mathf.Max(0, Waiting())];
        protected override bool DemoTaps => true;

        int Waiting()
        {
            for (int i = 0; i < taps.Length; i++) if (taps[i] < def.taps) return i;
            return -1;
        }

        protected override void Build()
        {
            taps = new int[def.spots.Length];
            marks = new Image[def.spots.Length];
            for (int i = 0; i < marks.Length; i++)
            {
                marks[i] = UIKit.ImgArt("Mark", Play, ProcArt.GlowSprite, Color.clear);
                marks[i].rectTransform.At(def.spots[i], Vector2.one * def.reach * 1.5f);
            }
        }

        // the nearest place wins, so neighbours never share a touch
        int At(Vector2 p)
        {
            int best = -1;
            float near = def.reach;
            for (int i = 0; i < def.spots.Length; i++)
            {
                float d = (def.spots[i] - p).magnitude;
                if (d < near) { near = d; best = i; }
            }
            return best;
        }

        protected override void Down(Vector2 p) { over = -1; Move(p); }

        protected override void Move(Vector2 p)
        {
            int i = At(p);
            if (i == over) return;
            over = i;
            if (i < 0 || taps[i] >= def.taps) return;
            taps[i]++;
            int sum = 0;
            foreach (var n in taps) sum += n;
            Cheer(def.spots[i], sum / (float)(taps.Length * def.taps), taps[i] >= def.taps ? 9 : 5);
            stage.onStep?.Invoke(i, taps[i]);
            if (Waiting() < 0) Finish();
        }

        protected override void Tick(float dt)
        {
            clock += dt;
            for (int i = 0; i < marks.Length; i++)
                marks[i].color = taps[i] >= def.taps ? Color.clear : new Color(1f, 0.88f, 0.5f, 0.3f + Mathf.Sin(clock * 4f + i) * 0.12f);
        }
    }

    // ---------------------------------------------------------------------- rub
    /// <summary>A picture that is wiped away (or in) under the finger: a fine grid whose corners fade one by one.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class RubCover : MaskableGraphic
    {
        const int N = 28;
        readonly float[] left = new float[(N + 1) * (N + 1)];   // what is still there, 1 to 0
        Sprite picture;
        float all = 1f;   // the rest fading at the end

        public override Texture mainTexture => picture ? picture.texture : s_WhiteTexture;

        public void Show(Sprite s)
        {
            picture = s;
            raycastTarget = false;
            for (int i = 0; i < left.Length; i++) left[i] = 1f;
            SetAllDirty();
        }

        public void Rest(float a) { all = a; SetVerticesDirty(); }

        /// <summary>Wipe a round patch. Returns how much of the middle part is clean now.</summary>
        public float Wipe(Vector2 p, float radius)
        {
            var r = rectTransform.rect;
            int clean = 0, count = 0;
            for (int y = 0; y <= N; y++)
            for (int x = 0; x <= N; x++)
            {
                int i = y * (N + 1) + x;
                var at = new Vector2(r.xMin + r.width * x / N, r.yMin + r.height * y / N);
                left[i] = Mathf.Min(left[i], Mathf.Clamp01(((at - p).magnitude / radius - 0.6f) / 0.4f));
                if (x < 4 || y < 4 || x > N - 4 || y > N - 4) continue;   // the frame doesn't count
                count++;
                if (left[i] < 0.5f) clean++;
            }
            SetVerticesDirty();
            return clean / (float)count;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (!picture) return;
            var r = rectTransform.rect;
            var uv = UnityEngine.Sprites.DataUtility.GetOuterUV(picture);
            Color32 c = color;
            for (int y = 0; y <= N; y++)
            for (int x = 0; x <= N; x++)
            {
                float u = x / (float)N, v = y / (float)N;
                c.a = (byte)(255f * color.a * left[y * (N + 1) + x] * all);
                vh.AddVert(new Vector3(r.xMin + r.width * u, r.yMin + r.height * v), c, new Vector2(Mathf.Lerp(uv.x, uv.z, u), Mathf.Lerp(uv.y, uv.w, v)));
            }
            for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int i = y * (N + 1) + x;
                vh.AddTriangle(i, i + N + 1, i + N + 2);
                vh.AddTriangle(i, i + N + 2, i + 1);
            }
        }
    }

    /// <summary>Rub a picture clean, or stroke (no picture: only the way of the finger counts).</summary>
    public class RubAction : TaskAction
    {
        RubCover cover;
        Vector2 last;
        float way, sinceCheer, progress;

        public override Vector2 Spot => def.spots[0];
        protected override Vector2 DemoAt(float k)
        {
            float w = cover ? def.size.x * 0.32f : 70f, h = cover ? def.size.y * 0.25f : 10f;
            return Spot + new Vector2(Mathf.Sin(k * Mathf.PI * 4f) * w, Mathf.Lerp(h, -h, k));
        }

        protected override void Build()
        {
            if (!stage.cover) return;
            var rt = UIKit.Rect("Cover", Play).At(def.spots[0], def.size);
            cover = rt.gameObject.AddComponent<RubCover>();
            cover.color = stage.cover.color;
            cover.Show(stage.cover.sprite);
            stage.cover.gameObject.SetActive(false);
        }

        protected override void Down(Vector2 p) { last = p; Move(p); }

        protected override void Move(Vector2 p)
        {
            float step = (p - last).magnitude;
            if (cover)
            {
                // a fast finger leaves no gaps
                int n = Mathf.Clamp(Mathf.CeilToInt(step / (def.reach * 0.5f)), 1, 24);
                for (int i = 1; i <= n; i++) progress = cover.Wipe(Vector2.Lerp(last, p, i / (float)n) - def.spots[0], def.reach) / TaskActions.RubEnough;
            }
            else if ((p - def.spots[0]).magnitude < def.reach)
            {
                way += Mathf.Min(step, def.reach);
                progress = way / def.stroke;
            }
            else step = 0f;
            last = p;
            progress = Mathf.Clamp01(progress);
            stage.onProgress?.Invoke(progress);
            sinceCheer += step;
            if (sinceCheer > 220f) { sinceCheer = 0f; Cheer(p, progress, 3, cover ? "whoosh" : "paw"); }
            if (progress < 1f) return;
            if (cover) { var c = cover; Tween.Run(0.35f, t => { if (c) c.Rest(1f - t); }); }
            Cheer(def.spots[0], 1f, 12, "ready");
            Finish();
        }
    }

    // ---------------------------------------------------------------------- place
    /// <summary>Drag the pieces onto their shadows. Near enough is enough: the piece seats itself.</summary>
    public class PlaceAction : TaskAction
    {
        const float Lift = 60f;   // the piece rides above the finger, so the thumb doesn't hide it
        Image[] slots;
        bool[] placed, full;
        int held = -1, done;
        Vector2 grab;
        float clock;

        int FreePiece() => System.Array.IndexOf(placed, false);

        /// <summary>The free slot nearest to a point.</summary>
        int NearSlot(Vector2 p)
        {
            int best = -1;
            for (int i = 0; i < full.Length; i++)
                if (!full[i] && (best < 0 || (def.spots[i] - p).sqrMagnitude < (def.spots[best] - p).sqrMagnitude)) best = i;
            return best;
        }

        public override Vector2 Spot => done < placed.Length ? def.from[FreePiece()] : def.spots[0];
        protected override Vector2 DemoAt(float k)
        {
            if (done >= placed.Length) return Spot;
            var a = def.from[FreePiece()];
            return Vector2.Lerp(a, def.spots[NearSlot(a)], k);
        }

        protected override void Build()
        {
            int n = stage.pieces.Length;
            placed = new bool[n];
            full = new bool[def.spots.Length];
            slots = new Image[def.spots.Length];
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = UIKit.ImgArt("Slot", Play, stage.pieces[Mathf.Min(i, n - 1)].sprite, new Color(0f, 0f, 0f, 0.35f));
                slots[i].rectTransform.At(def.spots[i], def.size);
            }
            for (int i = 0; i < n; i++)
            {
                stage.pieces[i].transform.SetAsLastSibling();
                Home(i, 0.45f);
            }
            Sfx.Play("stamp", 0.7f, 0.6f);
        }

        void Home(int i, float dur)
        {
            var rt = stage.pieces[i].rectTransform;
            float a = Mathf.DeltaAngle(0f, rt.localEulerAngles.z), b = i % 2 == 0 ? -4f : 5f;
            Tween.Move(rt, def.from[i], dur);
            Tween.Run(dur, t => { if (rt) rt.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(a, b, t)); }, null, Tween.Key(rt, "r"));
        }

        protected override void Down(Vector2 p)
        {
            held = -1;
            float best = float.MaxValue;
            for (int i = 0; i < placed.Length; i++)
            {
                if (placed[i]) continue;
                var d = p - stage.pieces[i].rectTransform.anchoredPosition;
                if (Mathf.Abs(d.x) > def.size.x * 0.5f + 40f || Mathf.Abs(d.y) > Mathf.Max(60f, def.size.y * 0.5f + 40f) || d.sqrMagnitude >= best) continue;
                best = d.sqrMagnitude;
                held = i;
            }
            if (held < 0) return;
            var rt = stage.pieces[held].rectTransform;
            Tween.Stop(Tween.Key(rt, "m"));
            float a = Mathf.DeltaAngle(0f, rt.localEulerAngles.z);
            Tween.Run(0.15f, t => { if (rt) rt.localEulerAngles = new Vector3(0f, 0f, a * (1f - t)); }, null, Tween.Key(rt, "r"));
            Tween.Punch(rt, 0.08f, 0.2f);
            rt.SetAsLastSibling();
            grab = rt.anchoredPosition - p + new Vector2(0f, Lift);
            Sfx.Play("click");
        }

        protected override void Move(Vector2 p)
        {
            if (held < 0) return;
            var rt = stage.pieces[held].rectTransform;
            rt.anchoredPosition = p + grab;
            int s = NearSlot(rt.anchoredPosition);
            if (s < 0 || (def.spots[s] - rt.anchoredPosition).magnitude > def.reach) return;
            int piece = held;
            held = -1;
            placed[piece] = full[s] = true;
            done++;
            slots[s].color = Color.clear;
            Tween.Run(0.12f, t => { if (rt) rt.localEulerAngles = Vector3.zero; }, null, Tween.Key(rt, "r"));
            Tween.Move(rt, def.spots[s], 0.14f, () => Tween.Punch(rt, 0.1f, 0.25f));
            Sfx.Play("stamp", 1.1f, 0.7f);
            Cheer(def.spots[s], done / (float)placed.Length, 9);
            stage.onStep?.Invoke(s, done);
            if (done >= placed.Length) Finish();
        }

        protected override void Up()
        {
            if (held < 0) return;
            Home(held, 0.3f);
            held = -1;
        }

        protected override void Tick(float dt)
        {
            clock += dt;
            for (int i = 0; i < slots.Length; i++)
                if (!full[i]) slots[i].color = new Color(1f, 0.92f, 0.7f, 0.3f + Mathf.Sin(clock * 3.5f) * 0.1f);
        }
    }

    // ---------------------------------------------------------------------- turn
    /// <summary>Go round with the finger, either way; every bit of the way counts.</summary>
    public class TurnAction : TaskAction
    {
        Image ring, arc, knob;
        float angle = 90f, way;
        bool on;
        int quarter;

        Vector2 Mid => def.spots[0];
        float Radius => def.size.x * 0.42f;   // the line of the ring picture
        Vector2 OnRing(float deg) => Mid + new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad)) * Radius;

        public override Vector2 Spot => OnRing(angle);
        protected override Vector2 DemoAt(float k) => OnRing(angle - k * 360f);

        protected override void Build()
        {
            ring = UIKit.ImgArt("Ring", Play, ProcArt.TargetRing, new Color(1f, 0.92f, 0.7f, 0.4f));
            ring.rectTransform.At(Mid, def.size);
            arc = UIKit.ImgArt("Arc", Play, ProcArt.TargetRing, new Color(1f, 0.7f, 0.25f, 0.95f));
            arc.rectTransform.At(Mid, def.size);
            arc.type = Image.Type.Filled;
            arc.fillMethod = Image.FillMethod.Radial360;
            arc.fillOrigin = (int)Image.Origin360.Top;
            arc.fillAmount = 0f;
            knob = UIKit.ImgArt("Knob", Play, stage.knob, Color.white);
            knob.rectTransform.At(OnRing(angle), new Vector2(110f, 110f));
        }

        protected override void Down(Vector2 p) { on = false; Move(p); }

        protected override void Move(Vector2 p)
        {
            var d = p - Mid;
            if (d.magnitude < 45f) { on = false; return; }   // in the very middle there is no direction
            float a = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            if (on) way += Mathf.Min(60f, Mathf.Abs(Mathf.DeltaAngle(angle, a)));
            on = true;
            angle = a;
            knob.rectTransform.anchoredPosition = OnRing(a);
            float k = Mathf.Clamp01(way / (360f * def.turns));
            arc.fillAmount = k;
            stage.onProgress?.Invoke(k);
            int q = (int)(way / 90f);
            if (q > quarter)
            {
                quarter = q;
                Cheer(OnRing(a), k, q % 4 == 0 ? 10 : 3, q % 4 == 0 ? "pop" : "bubble");
            }
            if (k < 1f) return;
            ring.color = arc.color = knob.color = Color.clear;
            Cheer(Mid, 1f, 14, "ready");
            Finish();
        }

        protected override void Tick(float dt)
        {
            knob.rectTransform.localScale = new Vector3(1f + Mathf.Sin(Time.unscaledTime * 11f) * 0.07f, 1f + Mathf.Sin(Time.unscaledTime * 15f) * 0.1f, 1f);
        }
    }

    // ---------------------------------------------------------------------- trace
    /// <summary>Follow a line of light. Lifting the finger is fine: it goes on from where it stopped.</summary>
    public class TraceAction : TaskAction
    {
        const float Look = 150f, Gap = 62f;   // how far ahead the finger may be; space between the dots
        float total, at;
        Image[] dots;
        Image head;
        int cheered;

        Vector2 On(float d)
        {
            for (int i = 1; i < def.path.Length; i++)
            {
                float l = (def.path[i] - def.path[i - 1]).magnitude;
                if (d <= l || i == def.path.Length - 1) return Vector2.Lerp(def.path[i - 1], def.path[i], d / l);
                d -= l;
            }
            return def.path[0];
        }

        public override Vector2 Spot => On(at);
        protected override Vector2 DemoAt(float k) => On(Mathf.Lerp(at, total, k));

        protected override void Build()
        {
            for (int i = 1; i < def.path.Length; i++) total += (def.path[i] - def.path[i - 1]).magnitude;
            dots = new Image[Mathf.Max(2, Mathf.RoundToInt(total / Gap) + 1)];
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i] = UIKit.ImgArt("Dot", Play, ProcArt.RoundInk, new Color(1f, 0.9f, 0.55f));
                dots[i].rectTransform.At(On(total * i / (dots.Length - 1)), new Vector2(26f, 26f));
            }
            head = UIKit.ImgArt("Head", Play, ProcArt.Sparkle, new Color(1f, 0.95f, 0.7f));
            head.rectTransform.At(On(0f), new Vector2(90f, 90f));
        }

        protected override void Down(Vector2 p) => Move(p);

        protected override void Move(Vector2 p)
        {
            // the point of the line nearest to the finger, but never a jump over a long piece of it
            float best = at, near = def.reach;
            for (float d = at; d <= Mathf.Min(total, at + Look); d += 10f)
            {
                float m = (On(d) - p).magnitude;
                if (m < near) { near = m; best = d; }
            }
            if (total - best < 24f) best = total;
            if (best <= at) return;
            at = best;
            float k = at / total;
            head.rectTransform.anchoredPosition = On(at);
            int passed = 0;
            for (int i = 0; i < dots.Length; i++)
                if (total * i / (dots.Length - 1) <= at + 1f) { dots[i].color = Color.clear; passed++; }
            stage.onProgress?.Invoke(k);
            if (passed > cheered + 1) { cheered = passed; Cheer(On(at), k, 3); }
            if (k < 1f) return;
            head.color = Color.clear;
            Cheer(On(total), 1f, 12, "ready");
            Finish();
        }

        protected override void Tick(float dt)
        {
            float t = Time.unscaledTime;
            head.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(t * 6f) * 0.15f);
            head.rectTransform.localEulerAngles = new Vector3(0f, 0f, t * 60f);
        }
    }

    // ---------------------------------------------------------------------- find
    /// <summary>A crowded drawer in front of the scene: touch the three wanted things. A wrong touch only raises dust.</summary>
    public class FindAction : TaskAction
    {
        class Thing { public FindItem item; public Image img; public Image slot, check; public bool found; public int hints; }
        Thing[] things;
        Thing[] wanted;
        RectTransform drawer;
        Image dim, lamp;
        RectTransform hintBtn;
        float quiet, lampFor;
        int found;

        public Vector2 Where(int i) => new Vector2(wanted[i].item.x, wanted[i].item.y);
        public int Count => wanted.Length;

        Thing Next() { foreach (var w in wanted) if (!w.found) return w; return wanted[0]; }
        public override Vector2 Spot => new Vector2(Next().item.x, Next().item.y);
        protected override bool DemoTaps => true;
        protected override bool HasIdleHelp => false;   // this one has its own hint button

        /// <summary>The pictures the drawer is filled with, by file name.</summary>
        public static Sprite Art(string id)
        {
            switch (id)
            {
                case "chain": return ProcArt.Chain;
                case "ui_redcap": return ProcArt.RedCap;
                case "ui_toyball": return ProcArt.ToyBall;
                case "ui_crate": return ProcArt.Crate;
                case "ui_lock": return ProcArt.Lock;
                case "ui_coin": return ProcArt.Coin;
                case "mg_hourglass": return ProcArt.Hourglass;
                case "candle_0": return ProcArt.Candle(false);
                case "feather": return ProcArt.Feather;
                case "bottle_0": return ProcArt.Bottle(0);
            }
            if (id.StartsWith("witem_")) return ProcArt.WitchItem(id.Substring(6));
            int cut = id.LastIndexOf('_');
            return ProcArt.Item(id.Substring(0, cut), int.Parse(id.Substring(cut + 1)));
        }

        protected override void Build()
        {
            dim = UIKit.ImgArt("Dim", Play, null, new Color(0.05f, 0.02f, 0.06f, 0.6f));
            dim.rectTransform.At(Vector2.zero, new Vector2(1020f, 940f));

            // the drawer: a wooden box seen from above, its front board nearest to the player
            drawer = UIKit.Rect("Drawer", Play).At(Vector2.zero, new Vector2(1020f, 940f));
            Image Wood(string n, Sprite s, Color c, Vector2 pos, Vector2 size, bool sliced)
            {
                var img = UIKit.ScenePart(n, drawer, s, c, size, sliced);
                img.rectTransform.At(pos, size);
                return img;
            }
            Wood("Box", ProcArt.Rounded, new Color(0.62f, 0.32f, 0.15f), new Vector2(0f, 45f), new Vector2(980f, 640f), true);
            Wood("Inside", ProcArt.Rounded, new Color(0.36f, 0.17f, 0.11f), new Vector2(0f, 60f), new Vector2(910f, 560f), true);
            lamp = UIKit.ImgArt("Lamp", drawer, ProcArt.GlowSprite, Color.clear);

            things = new Thing[def.items.Length];
            int w = 0;
            foreach (var it in def.items) if (it.Wanted) w++;
            wanted = new Thing[w];
            w = 0;
            for (int i = 0; i < things.Length; i++)
            {
                var it = def.items[i];
                var img = UIKit.ImgArt("Thing_" + it.art, drawer, Art(it.art), Color.white);
                img.rectTransform.At(new Vector2(it.x, it.y), new Vector2(it.size, it.size));
                img.rectTransform.localEulerAngles = new Vector3(0f, 0f, it.turn);
                things[i] = new Thing { item = it, img = img };
                if (it.Wanted) wanted[w++] = things[i];
            }
            // the front of the drawer hides nothing: the pile ends above it
            var front = Wood("Front", ProcArt.Rounded, new Color(0.7f, 0.37f, 0.17f), new Vector2(0f, -305f), new Vector2(1000f, 130f), true);
            var pull = UIKit.ScenePart("Pull", front.transform, ProcArt.Circle, new Color(0.95f, 0.72f, 0.3f), new Vector2(56f, 56f));
            pull.rectTransform.At(Vector2.zero, new Vector2(56f, 56f));
            lamp.transform.SetAsLastSibling();

            // what to look for, in the panel under the scene
            float step = 640f / wanted.Length;
            for (int i = 0; i < wanted.Length; i++)
            {
                float x = -440f + step * (i + 0.5f);
                var bg = UIKit.ImgArt("Slot", stage.slots, ProcArt.RoundInk, new Color(1f, 0.96f, 0.88f));
                bg.rectTransform.At(new Vector2(x, 22f), new Vector2(130f, 130f));
                wanted[i].slot = UIKit.ImgArt("Icon", bg.transform, wanted[i].img.sprite, new Color(1f, 1f, 1f, 0.75f));
                wanted[i].slot.rectTransform.sizeDelta = new Vector2(92f, 92f);
                wanted[i].check = UIKit.ImgArt("Check", bg.transform, ProcArt.Check, Color.white);
                wanted[i].check.rectTransform.At(new Vector2(44f, -40f), new Vector2(56f, 56f));
                wanted[i].check.gameObject.SetActive(false);
                var name = UIKit.Txt("Name", stage.slots, wanted[i].item.name, 28, UIKit.Cream);
                name.rectTransform.At(new Vector2(x, -66f), new Vector2(step - 8f, 40f));
            }
            var btn = UIKit.Btn("Hint", stage.slots, L.T("İpucu"), UIKit.Orange, Hint, 32);
            hintBtn = (RectTransform)btn.transform;
            hintBtn.At(new Vector2(330f, 0f), new Vector2(220f, 130f));

            // the drawer slides open
            var dr = drawer;
            Sfx.Play("whoosh", 0.8f);
            Tween.Run(0.35f, t => { if (dr) dr.anchoredPosition = new Vector2(0f, Mathf.LerpUnclamped(-900f, 0f, Tween.OutBack(t))); });
        }

        /// <summary>First the part of the drawer lights up, then the thing itself wiggles. Free, as often as wanted.</summary>
        void Hint()
        {
            if (Ended) return;
            var n = Next();
            quiet = 0f;
            n.hints++;
            // beside the thing, not on it: a direction, not the answer
            lamp.rectTransform.At(new Vector2(n.item.x * 0.8f, n.item.y * 0.8f + 10f), new Vector2(520f, 520f));
            lampFor = 2.5f;
            if (n.hints < 2) return;
            var rt = n.img.rectTransform;
            float turn = n.item.turn;
            Sfx.Play("paw", 1.2f);
            Tween.Run(0.9f, t => { if (rt) rt.localEulerAngles = new Vector3(0f, 0f, turn + Mathf.Sin(t * Mathf.PI * 6f) * 16f * (1f - t)); }, null, Tween.Key(rt, "r"));
        }

        protected override void Down(Vector2 p)
        {
            Thing hit = null;
            float near = float.MaxValue;
            foreach (var n in wanted)
            {
                float d = (new Vector2(n.item.x, n.item.y) - p).magnitude;
                if (n.found || d > Mathf.Max(60f, n.item.size * 0.45f) || d >= near) continue;
                near = d;
                hit = n;
            }
            if (hit == null) { Dust(p); return; }

            hit.found = true;
            found++;
            quiet = lampFor = 0f;
            Cheer(p, found / (float)wanted.Length, 9);
            stage.says.text = hit.item.line;
            Tween.Pop(stage.says.transform, 0.25f);
            stage.onStep?.Invoke(System.Array.IndexOf(wanted, hit), 1);

            // it flies to its place in the list
            var rt = hit.img.rectTransform;
            Tween.Stop(Tween.Key(rt, "r"));
            rt.SetParent(stage.over, true);
            Vector2 a = rt.anchoredPosition, b = stage.over.InverseTransformPoint(hit.slot.transform.position);
            float turn = hit.item.turn, end = 92f / hit.item.size;
            var h = hit;
            Tween.Run(0.55f, t =>
            {
                if (!rt) return;
                float e = Mathf.SmoothStep(0f, 1f, t);
                rt.anchoredPosition = Vector2.Lerp(a, b, e) + new Vector2(0f, Mathf.Sin(t * Mathf.PI) * 90f);
                rt.localScale = Vector3.one * (Mathf.Lerp(1f, end, e) + Mathf.Sin(t * Mathf.PI) * 0.2f);
                rt.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(turn, 0f, e));
            }, () =>
            {
                if (!rt) return;
                Destroy(rt.gameObject);
                h.slot.color = Color.white;
                h.check.gameObject.SetActive(true);
                Tween.Pop(h.check.transform, 0.3f);
                Sfx.Play("coin", 1.1f, 0.7f);
            });
            if (found >= wanted.Length) Finish();
        }

        void Dust(Vector2 p)
        {
            Sfx.Play("paw", 0.8f, 0.5f);
            for (int i = 0; i < 3; i++)
            {
                var img = UIKit.ImgArt("Dust", Play, ProcArt.Circle, new Color(0.9f, 0.82f, 0.72f, 0.45f));
                var rt = img.rectTransform;
                rt.At(p, new Vector2(60f, 60f));
                var dir = new Vector2(i - 1f, 0.6f) * 34f;
                Tween.Run(0.45f, t =>
                {
                    if (!rt) return;
                    rt.anchoredPosition = p + dir * t;
                    rt.localScale = Vector3.one * (0.6f + t);
                    img.color = new Color(0.9f, 0.82f, 0.72f, 0.45f * (1f - t));
                }, () => { if (rt) Destroy(rt.gameObject); });
            }
        }

        protected override void Tick(float dt)
        {
            quiet += dt;
            lampFor -= dt;
            lamp.color = lampFor > 0f ? new Color(1f, 0.88f, 0.5f, 0.55f * Mathf.Clamp01(lampFor * 2f)) : Color.clear;
            bool nudge = quiet > TaskActions.FindNudgeAfter;
            hintBtn.localScale = Vector3.one * (nudge ? 1f + Mathf.Abs(Mathf.Sin(quiet * 4f)) * 0.1f : 1f);
        }

        /// <summary>The empty drawer goes back in (called by the stage once the last thing is in the list).</summary>
        public void Close()
        {
            var dr = drawer;
            var d = dim;
            var l = lamp;
            Tween.Run(0.35f, t =>
            {
                if (!dr) return;
                l.color = Color.clear;
                dr.anchoredPosition = new Vector2(0f, -1000f * t * t);
                d.color = new Color(0.05f, 0.02f, 0.06f, 0.6f * (1f - t));
            });
        }
    }
}
