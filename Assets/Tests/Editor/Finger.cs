using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace KaraPati.Tests
{
    /// <summary>
    /// A finger on the glass: touches go through the input system and the event system like a player's, on a picture of a
    /// 19.5:9 phone that is drawn beside the screen (so the size of the game window does not matter).
    /// </summary>
    static class Finger
    {
        const int UsualWidth = 1080, UsualHeight = 2340;
        /// <summary>The size of the phone's screen: 1080 x 2160 is 18:9, 1080 x 2400 is 20:9. Counts from the next Look.</summary>
        public static int Width = UsualWidth, Height = UsualHeight;
        const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        static Touchscreen glass;
        static RenderTexture phone;
        static Camera cam;
        static int id;
        static Vector2 last;
        static InputSettings.BackgroundBehavior oldBackground;
        static InputSettings.EditorInputBehaviorInPlayMode oldEditor;

        public static void Plug()
        {
            Width = UsualWidth;
            Height = UsualHeight;
            var s = InputSystem.settings;
            oldBackground = s.backgroundBehavior;
            oldEditor = s.editorInputBehaviorInPlayMode;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            glass = InputSystem.AddDevice<Touchscreen>();
        }

        public static void Unplug()
        {
            if (glass == null) return;
            InputSystem.RemoveDevice(glass);
            glass = null;
            InputSystem.settings.backgroundBehavior = oldBackground;
            InputSystem.settings.editorInputBehaviorInPlayMode = oldEditor;
            if (cam) cam.targetTexture = null;
            if (phone) UnityEngine.Object.DestroyImmediate(phone);
        }

        /// <summary>The game that has just started is drawn on the phone.</summary>
        public static void Look()
        {
            cam = Camera.main;
            if (phone && (phone.width != Width || phone.height != Height))
            {
                cam.targetTexture = null;
                UnityEngine.Object.DestroyImmediate(phone);
            }
            if (!phone) phone = new RenderTexture(Width, Height, 24);
            typeof(GameManager).GetField("aspectTest", F).SetValue(GameManager.I, Width / (float)Height);
            cam.targetTexture = phone;
            var canvas = GameManager.I.GetComponentInChildren<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 5f;
        }

        public static Vector2 Of(RectTransform rt, Vector2 local) => cam.WorldToScreenPoint(rt.TransformPoint(local));
        public static Vector2 Middle(RectTransform rt) => Of(rt, rt.rect.center);

        /// <summary>What lies under the finger there, the topmost first (for the message of a failed check).</summary>
        public static string Under(Vector2 at)
        {
            var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
            var system = UnityEngine.EventSystems.EventSystem.current;
            if (!system) return "no event system";
            system.RaycastAll(new UnityEngine.EventSystems.PointerEventData(system) { position = at }, hits);
            return at + ": " + string.Join(" < ", hits.ConvertAll(h => h.gameObject.name + " in " + h.gameObject.transform.parent?.name));
        }

        static void Send(TouchPhase phase, Vector2 at)
        {
            last = at;
            InputSystem.QueueStateEvent(glass, new TouchState { touchId = id, phase = phase, position = at, pressure = 1f });
        }

        public static IEnumerator Down(Vector2 at)
        {
            yield return null;   // what was just made can be touched only after it has been drawn once
            id++;
            Send(TouchPhase.Began, at);
            yield return null;
            yield return null;
        }

        public static IEnumerator Move(Vector2 to, int steps = 8)
        {
            var from = last;
            for (int i = 1; i <= steps; i++)
            {
                Send(TouchPhase.Moved, Vector2.Lerp(from, to, i / (float)steps));
                yield return null;
            }
        }

        public static IEnumerator Up()
        {
            Send(TouchPhase.Ended, last);
            yield return null;
            yield return null;
        }

        public static IEnumerator Tap(Vector2 at)
        {
            yield return Down(at);
            yield return Up();
        }

        public static IEnumerator Drag(RectTransform what, RectTransform onto, int steps = 10)
        {
            yield return Down(Middle(what));
            yield return Move(Middle(onto), steps);
            yield return Up();
        }

        // ------------------------------------------------------------------ the hands-on tasks
        static TaskAction Action => UnityEngine.Object.FindAnyObjectByType<TaskAction>();
        public static bool TaskOpen => Action != null;
        public static bool TaskEnded { get { var a = Action; return !a || a.Ended; } }

        static IEnumerator Wait(float seconds)
        {
            float until = Time.time + seconds;
            while (Time.time < until) yield return null;
        }

        /// <summary>Does the open task the way it is meant to be done.</summary>
        public static IEnumerator DoTask(StoryTask task)
        {
            var d = TaskActions.Get(task.id);
            var pad = (RectTransform)UnityEngine.Object.FindAnyObjectByType<ActionPad>().transform;
            Vector2 P(Vector2 v) => Of(pad, v);
            switch (task.kind)
            {
                case TaskKind.Touch:
                    for (int k = 0; k < d.taps; k++)
                        foreach (var s in d.spots)
                        {
                            yield return Tap(P(s + new Vector2(20f, -30f)));
                            yield return Wait(0.25f);
                        }
                    break;
                case TaskKind.Rub:
                    // dirt is wiped in rows; without dirt the finger only strokes
                    foreach (var c in d.spots)
                    {
                        bool dirt = d.stroke <= 0f;
                        float w = dirt ? d.size.x * 0.5f : 70f, h = dirt ? d.size.y * 0.45f : 10f;
                        int rows = !dirt ? 14 : d.spots.Length > 1 ? 4 : 6;
                        yield return Down(P(c + new Vector2(-w, h)));
                        for (int r = 0; r < rows && !TaskEnded; r++)
                        {
                            float side = r % 2 == 0 ? w : -w;
                            yield return Move(P(c + new Vector2(side, Mathf.Lerp(h, -h, r / (rows - 1f)))), 8);
                            if (r < rows - 1) yield return Move(P(c + new Vector2(side, Mathf.Lerp(h, -h, (r + 1) / (rows - 1f)))), 3);
                        }
                        yield return Up();
                    }
                    break;
                case TaskKind.Place:
                    for (int i = 0; i < d.from.Length; i++)
                    {
                        var to = d.pieces != null ? d.spots[i] : d.spots[d.spots.Length - 1 - i];
                        yield return Down(P(d.from[i] + new Vector2(30f, 0f)));
                        yield return Move(P(to + new Vector2(0f, -60f)), 20);
                        yield return Up();
                        yield return Wait(0.3f);
                    }
                    break;
                case TaskKind.Turn:
                {
                    var c = d.spots[0];
                    bool pointer = d.turns <= 0f;
                    float radius = d.size.x * 0.41f, from = pointer ? d.start : 90f;
                    float way = pointer ? Mathf.DeltaAngle(d.start, d.aim) : -780f;
                    int steps = pointer ? 90 : 160;
                    Vector2 On(float a) => P(c + new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * radius);
                    yield return Down(On(from));
                    for (int k = 1; k <= steps && !TaskEnded; k++) yield return Move(On(from + way * k / steps), 1);
                    for (float w = 0f; w < 2f && !TaskEnded; w += Time.deltaTime) yield return null;
                    yield return Up();
                    break;
                }
                case TaskKind.Trace:
                    yield return Down(P(d.path[0]));
                    for (int k = 1; k < d.path.Length; k++) yield return Move(P(d.path[k] + new Vector2(0f, -25f)), 14);
                    yield return Up();
                    break;
                case TaskKind.Melody:
                {
                    int Field(string n) => (int)typeof(MelodyAction).GetField(n, F).GetValue(UnityEngine.Object.FindAnyObjectByType<MelodyAction>());
                    for (int n = d.tune.Length - 2; n <= d.tune.Length; n++)
                    {
                        // it sings first, then the player
                        yield return Wait(0.7f);
                        for (float w = 0f; w < 8f && !TaskEnded && Field("next") >= 0; w += Time.deltaTime) yield return null;
                        for (int k = 0; k < n && !TaskEnded; k++)
                        {
                            yield return Tap(P(d.spots[d.tune[k]] + new Vector2(12f, -14f)));
                            yield return Wait(0.2f);
                        }
                    }
                    break;
                }
                case TaskKind.Find:
                    yield return Wait(0.3f);
                    foreach (var it in d.items)
                    {
                        if (!it.Wanted) continue;
                        yield return Tap(P(new Vector2(it.x, it.y)));
                        yield return Wait(0.7f);
                    }
                    break;
            }
        }
    }
}
