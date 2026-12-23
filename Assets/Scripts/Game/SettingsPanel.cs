using System;
using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>Settings: music, effects, vibration (only where the device can), less motion, language and theme, one row each. What is on is said by words and by shape, not only by colour.</summary>
    public class SettingsPanel : MonoBehaviour
    {
        GameManager GM => GameManager.I;
        RectTransform panel;
        Switch music, effects, buzz, calm;
        readonly Button[] langBtns = new Button[L.Codes.Length];
        readonly Button[] themeBtns = new Button[Theme.Choices.Length];

        class Switch { public Image track; public RectTransform knob; public Text text; }

        static readonly Color Ink = new Color(0.32f, 0.2f, 0.12f);
        const float Wide = 940f, RowW = 860f, RowH = 120f, Gap = 16f;

        public bool IsOpen => gameObject.activeSelf;

        public void Build()
        {
            var root = (RectTransform)transform;
            UIKit.Stretch(root);
            var dimImg = root.gameObject.AddComponent<Image>();
            dimImg.color = Theme.Ui(new Color(0.03f, 0.01f, 0.06f, 0.7f));
            var dimBtn = root.gameObject.AddComponent<Button>();
            dimBtn.transition = Selectable.Transition.None;
            dimBtn.onClick.AddListener(Close);

            var bg = UIKit.Img("SettingsMenu", root, ProcArt.Rounded, new Color(0.93f, 0.86f, 0.72f), true);
            bg.raycastTarget = true;
            bg.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;   // taps on the panel don't close it
            panel = bg.rectTransform;

            var head = UIKit.Img("Header", panel, ProcArt.Rounded, new Color(0.42f, 0.28f, 0.6f), true);
            head.rectTransform.anchorMin = new Vector2(0f, 1f);
            head.rectTransform.anchorMax = new Vector2(1f, 1f);
            head.rectTransform.pivot = new Vector2(0.5f, 1f);
            head.rectTransform.anchoredPosition = Vector2.zero;
            head.rectTransform.sizeDelta = new Vector2(0f, 130f);
            var title = UIKit.Txt("Title", head.transform, L.T("Ayarlar"), 56, Color.white, TextAnchor.MiddleCenter, true);
            title.fontStyle = FontStyle.Bold;
            UIKit.Stretch(title.rectTransform, 140f, 140f, 10f, 10f);
            var close = UIKit.Btn("Close", head.transform, "X", new Color(0.8f, 0.3f, 0.35f), Close, 44);
            ((RectTransform)close.transform).Anchor(new Vector2(1f, 0.5f), new Vector2(1f, 0.5f)).At(new Vector2(-20f, 0f), new Vector2(96f, 96f));

            float y = -160f;
            music = SwitchRow("Music", L.T("Müzik"), ref y, () => { Sfx.SetMusic(!Sfx.MusicOn); Refresh(); });
            effects = SwitchRow("Effects", L.T("Efektler"), ref y, () => { Sfx.SetEffects(!Sfx.EffectsOn); Refresh(); });
            if (Vibration.Can) buzz = SwitchRow("Vibration", L.T("Titreşim"), ref y, () => { Vibration.SetOn(!Vibration.On); Refresh(); });
            calm = SwitchRow("CalmMotion", L.T("Az hareket"), ref y, () => { Motion.SetCalm(!Motion.Calm); Refresh(); });

            // each language is written in its own language, so a player who can't read the current one still finds theirs
            Head(L.T("Dil"), ref y);
            for (int i = 0; i < L.Codes.Length; i++)
            {
                string code = L.Codes[i];
                langBtns[i] = Choice("Lang_" + code, L.Names[i], i, y, () => { if (code == L.Lang) return; Close(); GM.ChangeLanguage(code); });
            }
            y -= (L.Codes.Length + 1) / 2 * (RowH + Gap);
            // two per row: light themes on top, dark ones below
            Head(L.T("Tema"), ref y);
            for (int i = 0; i < Theme.Choices.Length; i++)
            {
                var id = Theme.Choices[i];
                themeBtns[i] = Choice("Theme_" + id, Theme.Name(id), i, y, () => { if (id == Theme.Current) return; Close(); GM.ChangeTheme(id); });
            }
            y -= (Theme.Choices.Length + 1) / 2 * (RowH + Gap);
            panel.At(Vector2.zero, new Vector2(Wide, -y + 24f));
            gameObject.SetActive(false);
        }

        void Head(string text, ref float y)
        {
            var t = UIKit.Txt("Head", panel, text, 36, Ink, TextAnchor.MiddleLeft, false);
            t.fontStyle = FontStyle.Bold;
            t.rectTransform.Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f)).At(new Vector2(0f, y), new Vector2(RowW - 20f, 52f));
            y -= 62f;
        }

        /// <summary>The name on the left, a switch on the right; the whole row answers.</summary>
        Switch SwitchRow(string id, string label, ref float y, Action onTap)
        {
            var row = UIKit.Img(id, panel, ProcArt.Rounded, new Color(1f, 0.96f, 0.88f), true);
            row.raycastTarget = true;
            row.rectTransform.Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f)).At(new Vector2(0f, y), new Vector2(RowW, RowH));
            var name = UIKit.Txt("Name", row.transform, label, 40, Ink, TextAnchor.MiddleLeft, false);
            UIKit.Stretch(name.rectTransform, 34f, 340f);
            var s = new Switch();
            s.track = UIKit.Img("Track", row.transform, ProcArt.Rounded, UIKit.Green, true);
            s.track.rectTransform.Anchor(new Vector2(1f, 0.5f), new Vector2(1f, 0.5f)).At(new Vector2(-24f, 0f), new Vector2(250f, 84f));
            s.knob = UIKit.Img("Knob", s.track.transform, ProcArt.RoundInk, new Color(1f, 0.96f, 0.88f)).rectTransform;
            s.text = UIKit.TxtRaw("State", s.track.transform, "", 34, Color.white, TextAnchor.MiddleCenter, true);
            var b = row.gameObject.AddComponent<Button>();
            b.onClick.AddListener(() => { Sfx.Play("click"); onTap(); });
            y -= RowH + Gap;
            return s;
        }

        /// <summary>One of a few answers; the chosen one wears a tick.</summary>
        Button Choice(string id, string label, int i, float y, Action onTap)
        {
            const float w = (RowW - Gap) * 0.5f;
            var b = UIKit.Btn(id, panel, label, UIKit.Disabled, onTap, 36);
            ((RectTransform)b.transform).Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f)).At(new Vector2((i % 2 == 0 ? -1f : 1f) * (w + Gap) * 0.5f, y - i / 2 * (RowH + Gap)), new Vector2(w, RowH));
            var tick = UIKit.Img("Tick", b.transform, ProcArt.Check, Color.white);
            tick.rectTransform.Anchor(new Vector2(1f, 0.5f), new Vector2(1f, 0.5f)).At(new Vector2(-16f, 0f), new Vector2(56f, 56f));
            return b;
        }

        public void Open()
        {
            Sfx.Play("page");
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            Refresh();
            Tween.Pop(panel, 0.3f);
        }

        public void Close() => gameObject.SetActive(false);

        void Refresh()
        {
            Set(music, Sfx.MusicOn);
            Set(effects, Sfx.EffectsOn);
            if (buzz != null) Set(buzz, Vibration.On);
            Set(calm, Motion.Calm);
            for (int i = 0; i < langBtns.Length; i++) Mark(langBtns[i], L.Codes[i] == L.Lang);
            for (int i = 0; i < themeBtns.Length; i++) Mark(themeBtns[i], Theme.Choices[i] == Theme.Current);
        }

        static void Set(Switch s, bool on)
        {
            s.track.color = Theme.Ui(on ? UIKit.Green : UIKit.Disabled);
            s.knob.At(new Vector2(on ? 82f : -82f, 0f), new Vector2(76f, 76f));
            s.text.text = on ? L.T("Açık") : L.T("Kapalı");
            s.text.rectTransform.At(new Vector2(on ? -38f : 38f, 0f), new Vector2(150f, 60f));
        }

        static void Mark(Button b, bool chosen)
        {
            b.GetComponent<Image>().color = Theme.Ui(chosen ? UIKit.Orange : UIKit.Disabled);
            b.transform.Find("Tick").gameObject.SetActive(chosen);
        }
    }
}
