using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace KaraPati
{
    /// <summary>One cat walking around on the table. Behaviour decisions come from <see cref="KittenChaos"/>.</summary>
    public class KittenAgent : MonoBehaviour, ICanvasRaycastFilter, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        public enum State { Entering, Idle, Walking, Napping, Leaving, Dragged, Stirring, Sitting }

        /// <summary>A visiting kitten shows once what it likes (KittenChaosHabits.cs).</summary>
        public enum Habit { None, Wait, Go, Show }
        public enum Tail { None, Chase, Dizzy }

        public int level;
        public int color;   // KittenColors index
        public State state { get; private set; }
        public Vector2Int napCell = new Vector2Int(-1, -1);
        public long expires;   // apprentice leaves at this UTC tick
        public float cd;       // helper cooldown
        public RectTransform rt;
        public Vector2Int stirCell = new Vector2Int(-1, -1);   // pot this apprentice is stirring
        public bool homed;                                      // Master Cat: it has its cushion on the counter and works from there
        /// <summary>Where an apprentice stands to stir: on the counter, just right of the pot.</summary>
        public static readonly Vector2 StirOffset = new Vector2(92f, -8f);
        public bool parked;                                     // Mini Apprentice / star kitten: sits at the toy ball on the counter
        public bool star;                                       // rare star kitten (and the star Mini Apprentice it grows into)
        public long starUntil;                                  // star kitten: leaves at this UTC tick unless the Master trains it
        public bool butterfly;                                  // the star kitten's twin: a butterfly flutters around it instead
        Image starFx;
        float flutterSeed;   // set in MakeStar (Unity's Random can't run in a field initializer)
        public bool chasing;   // apprentice running after a kitten
        public float runBoost = 1f;   // a scared kitten runs off faster
        public float age;             // seconds on the table (new kittens get a grace period)
        public long trainUntil;       // a kitten in training with the Master (0 = not training)
        public string carryChain;     // Mini Apprentice: ingredient in its mouth
        public int carryLevel;
        public int carryOwn;          // see ItemData.own
        public Habit habit;
        public float habitT, habitAge;                   // seconds left of this part, seconds since it began
        public Vector2 habitAt;                          // where it goes to show it
        public Vector2Int habitFrom, habitTo;            // the cells it is about
        public Tail tail;                                // chasing its own tail, then dizzy
        Image carry;

        KittenChaos sys;
        Image body, ring;
        Text label;
        readonly Sprite[] frames = new Sprite[6];
        Vector2 target;
        float idleTimer, animT, speed, mischiefTimer;
        int facing = 1;
        Action onArrive;
        bool pressed, jumping;
        Vector2 dragOffset;
        RectTransform spoon;

        public bool IsHeld => pressed || state == State.Dragged;
        public bool IsWild => level == 1;
        public bool IsGone => state == State.Leaving;
        public bool CanAct => state == State.Idle || state == State.Walking;
        public bool Stirring => state == State.Stirring;
        public bool Training => trainUntil > 0;
        public bool AtHome => (Pos - sys.CushionPos).sqrMagnitude < 30f * 30f;
        public Vector2 Pos { get => rt.anchoredPosition; set => rt.anchoredPosition = value; }

        /// <summary>A rare star kitten: a golden sparkle twinkles on its back. butterfly: the same rare kitten
        /// (same rules, same "Hazırla" when it grows up), but a little butterfly flutters around it instead.</summary>
        public void MakeStar(long until, bool butterfly = false)
        {
            star = true;
            starUntil = until;
            this.butterfly = butterfly;
            if (starFx) return;
            flutterSeed = Random.Range(0f, 100f);
            if (butterfly)
            {
                starFx = UIKit.ImgArt("Butterfly", rt, ProcArt.Butterfly, Color.white);
                starFx.rectTransform.At(new Vector2(40f, 50f), new Vector2(34f, 34f));   // small: the drawn picture is Icons/butterfly
            }
            else
            {
                starFx = UIKit.Img("Star", rt, ProcArt.Sparkle, new Color(1f, 0.85f, 0.3f));
                starFx.rectTransform.At(new Vector2(30f, 44f), new Vector2(50f, 50f));
            }
            starFx.raycastTarget = false;
        }

        /// <summary>The butterfly loops around the cat's head in a lazy figure of eight, flapping and leaning into its turns.</summary>
        void Flutter()
        {
            float t = Time.time + flutterSeed;   // each butterfly on its own beat
            var at = new Vector2(Mathf.Sin(t * 0.9f) * 48f, 52f + Mathf.Sin(t * 1.8f) * 16f);
            var vel = new Vector2(Mathf.Cos(t * 0.9f) * 0.9f * 48f, Mathf.Cos(t * 1.8f) * 1.8f * 16f);
            var fr = starFx.rectTransform;
            fr.anchoredPosition = at;
            // wings flap by squashing sideways; a little tilt toward where it flies
            fr.localScale = new Vector3(0.3f + 0.7f * Mathf.Abs(Mathf.Sin(t * 13f)), 1f, 1f);
            fr.localEulerAngles = new Vector3(0f, 0f, Mathf.Clamp(-vel.x * 0.35f, -25f, 25f));
        }

        /// <summary>New fur colour (the Master's colour can be picked by the player).</summary>
        public void SetColor(int col)
        {
            color = col;
            for (int i = 0; i < frames.Length; i++) frames[i] = ProcArt.SideCat(level, i, color);
            if (body) body.sprite = frames[4];
        }

        public void Init(KittenChaos s, int lvl, Vector2 pos, int col)
        {
            sys = s;
            level = lvl;
            color = col;
            rt = (RectTransform)transform;
            rt.sizeDelta = new Vector2(130f, 130f);

            var hit = gameObject.AddComponent<Image>();
            hit.color = new Color(1f, 1f, 1f, 0f);

            ring = UIKit.Img("Ring", rt, ProcArt.Circle, new Color(1f, 0.66f, 0.3f, 0.45f));
            ring.rectTransform.At(new Vector2(0f, -46f), new Vector2(126f, 36f));
            ring.gameObject.SetActive(false);

            for (int i = 0; i < frames.Length; i++) frames[i] = ProcArt.SideCat(level, i, color);
            float size = level == 1 ? 128f : level == 4 ? 118f : 140f;
            body = UIKit.Img("Body", rt, frames[4], Color.white);
            body.rectTransform.sizeDelta = new Vector2(size, size);

            label = UIKit.Txt("Label", rt, "", 22, UIKit.Cream);
            label.rectTransform.At(new Vector2(0f, -72f), new Vector2(170f, 30f));
            label.gameObject.SetActive(false);

            speed = level == 1 ? 95f : level == 4 ? 105f : 75f;
            Pos = pos;
            mischiefTimer = Random.Range(5f, 10f);
            Idle(Random.Range(0.5f, 2f));
        }

        // ------------------------------------------------------------ commands
        public void SetSelected(bool on) { if (ring) ring.gameObject.SetActive(on); }
        public void Face(int dir) { if (dir != 0) facing = dir > 0 ? 1 : -1; }

        public void WalkTo(Vector2 p, Action arrive = null)
        {
            target = sys.Clamp(p);
            onArrive = arrive;
            state = State.Walking;
        }

        public void Idle(float t)
        {
            state = State.Idle;
            idleTimer = t;
            onArrive = null;
            chasing = false;
        }

        float Chase => color == KittenColors.SiyahBeyaz ? 2.8f : 2.1f;
        public float RunSpeed => speed * Chase;   // units per second

        /// <summary>Run towards p (re-aimed every frame while chasing a kitten).</summary>
        public void ChaseTo(Vector2 p)
        {
            target = sys.Clamp(p);
            onArrive = null;
            chasing = true;
            state = State.Walking;
        }

        /// <summary>Sit next to the alchemy pot and stir it with a big wooden spoon.</summary>
        public void StartStir(Vector2Int cell, Vector2 potPos)
        {
            Tween.Stop(Tween.Key(rt, "m"));
            jumping = false;
            chasing = false;
            onArrive = null;
            stirCell = cell;
            // sits on the counter right of the pot, side on, stirring with a big wooden spoon
            Pos = sys.Clamp(potPos + StirOffset);
            Face(-1);                                          // look at the pot
            state = State.Stirring;
            if (!spoon) BuildSpoon();
            spoon.gameObject.SetActive(true);
            spoon.anchoredPosition = new Vector2(-30f, 34f);   // in the paw that faces the pot
            spoon.localScale = new Vector3(-1f, 1f, 1f);      // the spoon reaches towards the pot
            sys.StirChanged(cell);
        }

        /// <summary>Sit still (a kitten in training, or the Master while it teaches).</summary>
        public void Sit(Vector2 p, int face)
        {
            Tween.Stop(Tween.Key(rt, "m"));
            jumping = false;
            chasing = false;
            onArrive = null;
            Pos = sys.Clamp(p);
            Face(face);
            state = State.Sitting;
        }

        /// <summary>Mini Apprentice: show (or hide with null) the ingredient it carries in its mouth.</summary>
        public void SetCarry(Sprite s)
        {
            if (!carry)
            {
                carry = UIKit.Img("Carry", rt, null, Color.white);
                carry.rectTransform.At(new Vector2(40f, 4f), new Vector2(62f, 62f));
                carry.preserveAspect = true;
            }
            carry.sprite = s;
            carry.gameObject.SetActive(s != null);
        }

        /// <summary>A thought bubble with the items it is missing; disappears after `seconds`.</summary>
        public void ShowWant(System.Collections.Generic.List<Sprite> items, float seconds)
        {
            var old = rt.Find("Want");
            if (old) Destroy(old.gameObject);
            float w = items.Count * 78f + 30f;
            var bg = UIKit.Img("Want", rt, ProcArt.Rounded, new Color(1f, 0.97f, 0.92f, 0.97f), true);
            var brt = bg.rectTransform;
            brt.At(new Vector2(0f, 118f), new Vector2(w, 96f));
            var tail = UIKit.Img("Tail", brt, ProcArt.Circle, new Color(1f, 0.97f, 0.92f, 0.97f));
            tail.rectTransform.At(new Vector2(-12f, -56f), new Vector2(24f, 24f));
            for (int i = 0; i < items.Count; i++)
            {
                var ic = UIKit.Img("Item", brt, items[i], Color.white);
                ic.rectTransform.At(new Vector2((i - (items.Count - 1) / 2f) * 78f, 4f), new Vector2(70f, 70f));
                ic.preserveAspect = true;
                var x = UIKit.Txt("No", ic.transform, "?", 30, new Color(0.9f, 0.3f, 0.3f), TextAnchor.UpperRight, false);
                x.fontStyle = FontStyle.Bold;
                UIKit.Stretch(x.rectTransform, 0f, -6f, -10f, 0f);
            }
            Tween.Pop(brt, 0.3f);
            var group = bg.gameObject.AddComponent<CanvasGroup>();
            Tween.Run(seconds, t => { if (group) group.alpha = t < 0.85f ? 1f : 1f - (t - 0.85f) / 0.15f; },
                () => { if (brt) Destroy(brt.gameObject); });
        }

        public void StopStir()
        {
            var was = stirCell;
            stirCell = new Vector2Int(-1, -1);
            if (spoon) spoon.gameObject.SetActive(false);
            if (was.x >= 0) sys.StirChanged(was);
            if (state == State.Stirring) Idle(1f);
        }

        void BuildSpoon()
        {
            // pivot sits in the cat's paw; the spoon hangs into the pot and swings around it
            spoon = UIKit.Rect("Spoon", rt);
            spoon.sizeDelta = new Vector2(20f, 20f);
            var wood = new Color(0.62f, 0.42f, 0.26f);
            // drawn pointing right (+x): from the paw down into the pot; localScale.x flips it for the other side
            var handle = UIKit.Img("Handle", spoon, ProcArt.Rounded, wood, true);
            handle.rectTransform.At(new Vector2(35f, 2f), new Vector2(16f, 92f));
            handle.rectTransform.localEulerAngles = new Vector3(0f, 0f, 70f);
            handle.raycastTarget = false;
            var bowl = UIKit.Img("Bowl", spoon, ProcArt.Circle, new Color(0.72f, 0.5f, 0.3f));
            bowl.rectTransform.At(new Vector2(74f, -12f), new Vector2(40f, 30f));
            bowl.raycastTarget = false;
        }

        public void JumpIn(Vector2 from, Vector2 to)
        {
            state = State.Entering;
            Pos = from;
            Arc(from, to, 0.6f, () => Idle(Random.Range(0.5f, 1.5f)));
        }

        public void Nap(Vector2Int cell, Vector2 p)
        {
            state = State.Napping;
            napCell = cell;
            onArrive = null;
            Pos = p;
        }

        public void WakeUp()
        {
            napCell = new Vector2Int(-1, -1);
            Idle(0.3f);
        }

        public void Leave()
        {
            if (state == State.Leaving) return;
            Tween.Stop(Tween.Key(rt, "m"));
            jumping = false;
            onArrive = null;
            state = State.Leaving;
            target = sys.NearestEdge(Pos);
            SetSelected(false);
        }

        void Arc(Vector2 from, Vector2 to, float dur, Action done)
        {
            jumping = true;
            Face(to.x >= from.x ? 1 : -1);
            Tween.Run(dur, t =>
            {
                if (!rt) return;
                Pos = Vector2.Lerp(from, to, t) + Vector2.up * Mathf.Sin(t * Mathf.PI) * 130f;
            }, () => { jumping = false; done?.Invoke(); }, Tween.Key(rt, "m"));
        }

        void JumpOut()
        {
            var from = Pos;
            float side = from.x < 0f ? -1f : 1f;
            var to = from + new Vector2(side * 190f, -60f);
            Arc(from, to, 0.5f, () => sys.Remove(this));
            var img = body;
            Tween.Run(0.5f, t => { if (img) img.color = new Color(1f, 1f, 1f, 1f - t * t); });
        }

        // ------------------------------------------------------------ update
        void Update()
        {
            float dt = Time.deltaTime;
            animT += dt;
            if (sys == null || !sys.Active) { Animate(false); return; }
            age += dt;

            bool moving = false;
            switch (state)
            {
                case State.Idle:
                    if (sys.Selected == this || habit != Habit.None) break; // the cat you picked waits for you
                    idleTimer -= dt;
                    if (idleTimer <= 0f)
                    {
                        if (homed)
                        {
                            // the Master stays on its cushion; if it was carried off, it walks back
                            if (!AtHome) WalkTo(sys.CushionPos);
                            else { Face(-1); idleTimer = 2f; }
                        }
                        else if (parked)
                        {
                            // the Mini Apprentice (right of the ball) or a star kitten (left of it) stays with the toy
                            var seat = IsWild ? sys.StarSeat : sys.ToySeat;
                            if ((Pos - seat).sqrMagnitude > 30f * 30f) WalkTo(seat);
                            else { Face(IsWild ? 1 : -1); idleTimer = 2f; }
                        }
                        else WalkTo(IsWild ? sys.RandomPoint() : sys.RestPoint());
                    }
                    break;
                case State.Stirring:
                    if (spoon)
                    {
                        // a slow swirl; quicker while something is brewing
                        float rate = sys.PotBrewing(stirCell) ? 7f : 2.5f;
                        spoon.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(animT * rate) * 22f);
                    }
                    break;
                case State.Walking:
                case State.Leaving:
                    if (jumping) break;
                    moving = true;
                    var d = target - Pos;
                    // a black-and-white apprentice is the quickest chaser
                    float chase = Chase;
                    float mult = state == State.Leaving ? 1.5f * runBoost : chasing ? chase : 1f;
                    float step = speed * dt * mult;
                    if (Mathf.Abs(d.x) > 2f) Face(d.x > 0f ? 1 : -1);
                    if (d.magnitude <= step)
                    {
                        Pos = target;
                        if (state == State.Leaving) JumpOut();
                        else
                        {
                            var a = onArrive;
                            Idle(Random.Range(1f, 3f));
                            a?.Invoke();
                        }
                    }
                    else Pos += d.normalized * step;
                    break;
            }

            if (starFx && butterfly) Flutter();
            else if (starFx)
            {
                float tw = Mathf.Abs(Mathf.Sin(Time.time * 2.6f));
                starFx.rectTransform.localScale = Vector3.one * (0.7f + 0.45f * tw);
                starFx.rectTransform.localEulerAngles = new Vector3(0f, 0f, Time.time * 40f);
            }

            if (IsWild && !parked && habit == Habit.None && CanAct && onArrive == null && !IsHeld && !jumping && sys.Selected != this)
            {
                mischiefTimer -= dt;
                if (mischiefTimer <= 0f)
                {
                    mischiefTimer = Random.Range(10f, 16f);
                    sys.PlanMischief(this);
                }
            }

            UpdateLabel();
            Animate(moving);
        }

        void UpdateLabel()
        {
            // timers are not shown on the board any more (too busy); tap a cat to see them in the info bar
            if (Training || level == 2 || level == 4)
            {
                if (label.gameObject.activeSelf) label.gameObject.SetActive(false);
            }
            else if (level == 1)
            {
                bool nap = state == State.Napping;
                if (label.gameObject.activeSelf != nap) label.gameObject.SetActive(nap);
                if (nap)
                {
                    float z = Mathf.Repeat(animT * 14f, 26f);
                    label.text = "z z";
                    label.rectTransform.anchoredPosition = new Vector2(34f, 40f + z);
                    label.color = new Color(1f, 0.96f, 0.88f, 1f - z / 26f);
                }
            }
        }

        void Animate(bool moving)
        {
            int frame;
            if (state == State.Napping) frame = 5;
            else if (jumping) frame = 1;
            else if (moving) frame = (int)(animT * (chasing || runBoost > 1f ? 13f : 8f)) % 4;
            else frame = 4;
            body.sprite = frames[frame];

            float bob = moving ? Mathf.Abs(Mathf.Sin(animT * 16f)) * 5f
                : state == State.Napping ? Mathf.Sin(animT * 2f) * 1.5f
                : state == State.Stirring ? Mathf.Abs(Mathf.Sin(animT * 3.5f)) * 3f : 0f;
            float side = 0f, turn = facing, lean = 0f;
            if (tail == Tail.Chase)
            {
                // round and round on the spot: it runs a small circle and turns at its ends
                float a = animT * TailSpeed;
                side = Mathf.Cos(a) * TailWide;
                bob += Mathf.Sin(a) * TailHigh;
                turn = Mathf.Sin(a) > 0f ? -1f : 1f;
                body.sprite = frames[(int)(animT * 13f) % 4];
            }
            else if (tail == Tail.Dizzy) lean = Mathf.Sin(animT * 7f) * 6f * Motion.Sway;
            body.rectTransform.anchoredPosition = new Vector2(side, bob);
            body.rectTransform.localScale = new Vector3(turn, 1f, 1f);
            body.rectTransform.localEulerAngles = state == State.Dragged ? new Vector3(0f, 0f, Mathf.Sin(animT * 10f) * 8f * Motion.Sway) : new Vector3(0f, 0f, lean);
        }

        const float TailSpeed = 11f, TailWide = 26f, TailHigh = 9f;

        // ------------------------------------------------------------ input
        /// <summary>A habit never takes a touch from a thing on the table.</summary>
        public bool IsRaycastLocationValid(Vector2 screen, Camera cam)
        {
            if (habit == Habit.None || IsHeld) return true;
            return !RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)rt.parent, screen, cam, out var p) || !sys.ThingUnder(p);
        }

        public void OnPointerDown(PointerEventData e)
        {
            pressed = true;
            if (state == State.Walking) Idle(2f); // stop under the finger (cancels any mischief plan or chase)
            sys.Select(this);
        }

        public void OnPointerUp(PointerEventData e) => pressed = false;

        public void OnBeginDrag(PointerEventData e)
        {
            if (state == State.Napping || state == State.Entering || state == State.Leaving || state == State.Sitting || jumping) return;
            if (state == State.Stirring) StopStir();   // picked up from the pot
            Tween.Stop(Tween.Key(rt, "m"));
            onArrive = null;
            state = State.Dragged;
            rt.SetAsLastSibling();
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)rt.parent, e.position, e.pressEventCamera, out var lp);
            dragOffset = Pos - lp;
        }

        public void OnDrag(PointerEventData e)
        {
            if (state != State.Dragged) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)rt.parent, e.position, e.pressEventCamera, out var lp);
            Pos = lp + dragOffset;
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (state != State.Dragged) return;
            pressed = false;
            Pos = sys.Clamp(Pos);
            Idle(Random.Range(1.5f, 3f));
            sys.OnDropped(this);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (e.dragging) return;
            sys.OnTapped(this);
        }
    }
}
