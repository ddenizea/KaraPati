using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>The Night Basket: what the cats gathered while the game was closed. The things are on the table already.</summary>
    public class NightBasketPanel : MonoBehaviour
    {
        const float Step = 146f;
        RectTransform panel, row;
        Text text;

        public bool IsOpen => gameObject.activeSelf;

        public void Build()
        {
            var root = (RectTransform)transform;
            UIKit.Stretch(root);
            root.gameObject.AddComponent<Image>().color = Theme.Ui(new Color(0.03f, 0.01f, 0.06f, 0.6f));
            var bg = UIKit.Img("Panel", root, ProcArt.Rounded, UIKit.Panel, true);
            bg.raycastTarget = true;
            panel = bg.rectTransform;
            panel.At(Vector2.zero, new Vector2(960f, 640f));
            var top = new Vector2(0.5f, 1f);
            var basket = UIKit.Img("Basket", panel, ProcArt.NightBasket, Color.white);
            basket.preserveAspect = true;
            basket.rectTransform.Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(40f, -30f), new Vector2(150f, 150f));
            var title = UIKit.Txt("Title", panel, L.T("Gece Sepeti"), 52, UIKit.Orange, TextAnchor.MiddleLeft);
            title.font = UIKit.TitleFont;
            title.rectTransform.Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(220f, -36f), new Vector2(690f, 66f));
            text = UIKit.Txt("Text", panel, "", 32, UIKit.Cream, TextAnchor.UpperLeft);
            text.rectTransform.Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(220f, -108f), new Vector2(690f, 90f));
            row = UIKit.Rect("Items", panel);
            row.Anchor(top, top).At(new Vector2(0f, -220f), new Vector2(Step * Economy.NightMax, 150f));
            var rule = UIKit.Txt("Rule", panel, L.F("Oyun kapalıyken her {0} dakikada bir tane, en çok {1}. Masada yer bırakmayı unutma.", Economy.NightMinutes, Economy.NightMax), 28, UIKit.Cream);
            rule.rectTransform.Anchor(top, top).At(new Vector2(0f, -392f), new Vector2(860f, 80f));
            var ok = UIKit.Btn("Take", panel, L.T("Teşekkürler!"), UIKit.Green, Close, 40);
            ((RectTransform)ok.transform).Anchor(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f)).At(new Vector2(0f, 34f), new Vector2(420f, 112f));
            gameObject.SetActive(false);
        }

        public void Open(List<ItemData> items)
        {
            for (int i = row.childCount - 1; i >= 0; i--) Destroy(row.GetChild(i).gameObject);
            text.text = L.F("Sen yokken kediler {0} malzeme topladı. Hepsi masanda!", items.Count);
            for (int i = 0; i < items.Count; i++)
            {
                var ic = UIKit.Img("Item", row, ProcArt.Item(items[i].chain, items[i].level), Color.white);
                ic.preserveAspect = true;
                ic.rectTransform.At(new Vector2((i - (items.Count - 1) * 0.5f) * Step, 0f), new Vector2(132f, 132f));
                Tween.Pop(ic.rectTransform, 0.3f + i * 0.06f);
            }
            Sfx.Play("gift");
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            Tween.Pop(panel, 0.25f);
        }

        public void Close() => gameObject.SetActive(false);
    }
}
