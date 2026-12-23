using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// The one place that decides which buttons of the home screen wear a mark.
    /// "!" says: tap here, something is ready or a cat waits for you. At most two at a time, the most important first;
    /// the others wait for their turn (inside their windows they are marked all the time, nothing is lost).
    /// "YENİ" says: this door is open and you have never been inside. At most one, and it goes away by itself after three
    /// days. A button never wears both. A new feature gets no mark until it is added here (see HomeScreen.BuildMarks).
    /// </summary>
    public class HomeMarks
    {
        public const int MaxBangs = 2, NewDays = 3;

        class Bang { public string button; public GameObject go; public Func<bool> on; }
        class Door { public string id, button; public GameObject go; public Func<bool> on; }

        readonly List<Bang> bangs = new List<Bang>();
        readonly List<Door> doors = new List<Door>();
        readonly Dictionary<GameObject, bool> lit = new Dictionary<GameObject, bool>();

        /// <summary>In order of importance. The same picture may be listed twice (the event: urgent, and not).</summary>
        public void AddBang(string button, GameObject go, Func<bool> on) { bangs.Add(new Bang { button = button, go = go, on = on }); go.SetActive(false); }
        public void AddDoor(string id, string button, GameObject go, Func<bool> on) { doors.Add(new Door { id = id, button = button, go = go, on = on }); go.SetActive(false); }

        public void Refresh(GameManager gm)
        {
            string newOn = null;
            foreach (var d in doors)
            {
                bool show = newOn == null && d.on() && !Old(gm, d.id);
                if (show)
                {
                    newOn = d.button;
                    if (gm.Stat("new_" + d.id) == 0) gm.SetStat("new_" + d.id, DailyRewards.Today);   // its three days begin
                }
                Show(d.go, show);
            }
            lit.Clear();
            int n = 0;
            foreach (var b in bangs)
            {
                if (lit.TryGetValue(b.go, out var already) && already) continue;
                bool show = n < MaxBangs && b.button != newOn && b.on();
                if (show) n++;
                lit[b.go] = show;
            }
            foreach (var kv in lit) Show(kv.Key, kv.Value);
        }

        static bool Old(GameManager gm, string id)
        {
            int since = gm.Stat("new_" + id);
            return since != 0 && Mathf.Abs(DailyRewards.Today - since) >= NewDays;
        }

        /// <summary>A mark hops once when it lights up and then stays still.</summary>
        static void Show(GameObject go, bool on)
        {
            if (!go || go.activeSelf == on) return;
            go.SetActive(on);
            if (on && go.activeInHierarchy) Tween.Pop(go.transform, 0.35f);
        }

        /// <summary>The red "!" on the top right of a button.</summary>
        public static GameObject MakeBang(Transform button, Vector2 pos)
        {
            var img = UIKit.Img("Badge", button, ProcArt.RoundInk, new Color(0.9f, 0.3f, 0.3f));
            img.rectTransform.At(pos, new Vector2(48f, 48f));
            var t = UIKit.TxtRaw("!", img.transform, "!", 34, Color.white, TextAnchor.MiddleCenter, false);
            UIKit.Stretch(t.rectTransform);
            return img.gameObject;
        }

        /// <summary>The orange "YENİ" tag under a button.</summary>
        public static GameObject MakeNew(Transform button, Vector2 pos)
        {
            var tag = UIKit.Img("New", button, ProcArt.Rounded, UIKit.Orange, true);
            tag.rectTransform.At(pos, new Vector2(104f, 42f));
            var t = UIKit.TxtRaw("T", tag.transform, L.T("YENİ"), 28, new Color(0.3f, 0.14f, 0.06f), TextAnchor.MiddleCenter, false);
            t.fontStyle = FontStyle.Bold;
            UIKit.Stretch(t.rectTransform);
            return tag.gameObject;
        }
    }
}
