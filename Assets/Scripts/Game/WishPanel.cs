using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>The Big Wish: who wishes, how far it is, and the things on the table that can be given to it.</summary>
    public class WishPanel : MonoBehaviour
    {
        const int Cols = 4, Shown = 8;
        const float BarW = 550f;
        /// <summary>Not the "Cancel" of the other windows: this key ends in a space, so that it has its own English text.</summary>
        public static readonly string GiveUp = L.N("Vazgeç ");
        GameManager GM => GameManager.I;
        RectTransform panel, grid, fill;
        Image portrait, wanted;
        Text who, want, count, empty, more;
        Button all;

        public bool IsOpen => gameObject.activeSelf;

        static readonly TrList Kinds = new TrList(L.N("kedi otu"), L.N("balık"), L.N("süt"), L.N("yün"));   // in the order of Chains.Ingredients

        public void Build()
        {
            var root = (RectTransform)transform;
            UIKit.Stretch(root);
            root.gameObject.AddComponent<Image>().color = Theme.Ui(new Color(0.03f, 0.01f, 0.06f, 0.6f));
            var dim = root.gameObject.AddComponent<Button>();
            dim.transition = Selectable.Transition.None;
            dim.onClick.AddListener(Close);
            var bg = UIKit.Img("Panel", root, ProcArt.Rounded, UIKit.Panel, true);
            bg.raycastTarget = true;
            bg.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;
            panel = bg.rectTransform;
            panel.At(Vector2.zero, new Vector2(1000f, 1330f));

            var tl = new Vector2(0f, 1f);
            var top = new Vector2(0.5f, 1f);
            var plate = UIKit.Img("Plate", panel, ProcArt.Circle, new Color(1f, 0.93f, 0.78f));
            plate.rectTransform.Anchor(tl, tl).At(new Vector2(34f, -34f), new Vector2(190f, 190f));
            portrait = UIKit.Img("Portrait", plate.transform, null, Color.white);
            portrait.preserveAspect = true;
            portrait.rectTransform.sizeDelta = new Vector2(166f, 166f);
            var title = UIKit.Txt("Title", panel, L.T("Büyük Dilek"), 52, UIKit.Orange, TextAnchor.MiddleLeft);
            title.font = UIKit.TitleFont;
            title.rectTransform.Anchor(tl, tl).At(new Vector2(256f, -34f), new Vector2(580f, 66f));
            who = UIKit.Txt("Who", panel, "", 34, UIKit.Cream, TextAnchor.MiddleLeft);
            who.rectTransform.Anchor(tl, tl).At(new Vector2(256f, -102f), new Vector2(580f, 46f));
            want = UIKit.Txt("Want", panel, "", 32, UIKit.Cream, TextAnchor.MiddleLeft);
            want.rectTransform.Anchor(tl, tl).At(new Vector2(256f, -152f), new Vector2(700f, 46f));
            var close = UIKit.Btn("Close", panel, "X", new Color(0.8f, 0.3f, 0.35f), Close, 44);
            ((RectTransform)close.transform).Anchor(Vector2.one, Vector2.one).At(new Vector2(-24f, -24f), new Vector2(92f, 92f));

            // how far it is, with the thing it is about in front
            wanted = UIKit.Img("Wanted", panel, null, Color.white);
            wanted.preserveAspect = true;
            wanted.rectTransform.Anchor(tl, tl).At(new Vector2(50f, -246f), new Vector2(120f, 120f));
            var bar = UIKit.Img("Bar", panel, ProcArt.Rounded, new Color(0.35f, 0.25f, 0.2f, 0.35f), true);
            bar.rectTransform.Anchor(tl, tl).At(new Vector2(190f, -278f), new Vector2(BarW, 54f));
            var f = UIKit.Img("Fill", bar.transform, ProcArt.Rounded, UIKit.Orange, true);
            fill = f.rectTransform;
            fill.Anchor(new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
            count = UIKit.Txt("Count", panel, "", 34, UIKit.Cream, TextAnchor.MiddleLeft);
            count.rectTransform.Anchor(tl, tl).At(new Vector2(756f, -278f), new Vector2(230f, 54f));

            // what it gives
            var seal = UIKit.Img("Seal", panel, ProcArt.Stamp, Color.white);
            seal.rectTransform.Anchor(tl, tl).At(new Vector2(60f, -382f), new Vector2(72f, 72f));
            var gives = UIKit.Txt("Gives", panel, L.F("Ödül: {0} Pati Mührü ve bir etiket ya da kule süsü", Economy.WishSeals), 32, UIKit.Cream, TextAnchor.MiddleLeft);
            gives.rectTransform.Anchor(tl, tl).At(new Vector2(150f, -382f), new Vector2(800f, 72f));
            var rule = UIKit.Txt("Rule", panel, L.T("Yalnızca sepetlerden kendin çıkardıkların sayılır, birleştirince puanları toplanır. Kedilerin getirdikleri sayılmaz."), 28, UIKit.Cream, TextAnchor.UpperLeft);
            rule.rectTransform.Anchor(tl, tl).At(new Vector2(60f, -470f), new Vector2(880f, 80f));

            grid = UIKit.Rect("Grid", panel);
            grid.Anchor(top, top).At(new Vector2(0f, -570f), new Vector2(Cols * 226f, 450f));
            empty = UIKit.Txt("Empty", panel, L.T("Masada bu dileğe uygun bir şey yok. Sepetine dokun, çıkanı buraya getir."), 32, UIKit.Cream);
            empty.rectTransform.Anchor(top, top).At(new Vector2(0f, -700f), new Vector2(780f, 160f));

            more = UIKit.Txt("More", panel, "", 30, UIKit.Cream);
            more.rectTransform.Anchor(top, top).At(new Vector2(0f, -1040f), new Vector2(880f, 50f));

            var drop = UIKit.Btn("Drop", panel, L.T(GiveUp), new Color(1f, 0.93f, 0.8f), () => GM.DropWish(), 38);
            ((RectTransform)drop.transform).Anchor(Vector2.zero, Vector2.zero).At(new Vector2(50f, 40f), new Vector2(300f, 116f));
            all = UIKit.Btn("GiveAll", panel, L.T("Hepsini ver"), UIKit.Green, GiveAll, 40);
            ((RectTransform)all.transform).Anchor(new Vector2(1f, 0f), new Vector2(1f, 0f)).At(new Vector2(-50f, 40f), new Vector2(560f, 116f));
            gameObject.SetActive(false);
        }

        public void Open()
        {
            if (GM.WishChain == null) return;
            Sfx.Play("page");
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            Fill();
            Tween.Pop(panel, 0.25f);
        }

        public void Close()
        {
            if (!IsOpen) return;
            gameObject.SetActive(false);
            if (!GM.OnBoard && !GM.OnTower) GM.RefreshHome();   // opened from the list after the story
        }

        void GiveAll()
        {
            GM.GiveWishAll();
            if (IsOpen) Fill();
        }

        void Fill()
        {
            string chain = GM.WishChain;
            if (chain == null) { Close(); return; }
            var c = GM.WishCustomer;
            portrait.sprite = ProcArt.Customer(c.id, GM.FriendStage(c) >= c.FullLookStage);   // as it stands at the counter
            who.text = c.name;
            want.text = L.F("İstediği: {0}", Kinds[System.Array.IndexOf(Chains.Ingredients, chain)]);
            wanted.sprite = ProcArt.Item(chain, 4);
            float k = GM.WishUnits / (float)Economy.WishUnits;
            fill.gameObject.SetActive(k > 0f);
            fill.At(Vector2.zero, new Vector2(Mathf.Max(54f, BarW * k), 54f));
            count.text = L.F("{0}/{1} puan", GM.WishUnits, Economy.WishUnits);

            for (int i = grid.childCount - 1; i >= 0; i--) Destroy(grid.GetChild(i).gameObject);
            var cells = GM.WishItems();
            empty.gameObject.SetActive(cells.Count == 0);
            if (cells.Count == 0) empty.text = GM.WishOnlyGifts ? L.T("Masadakiler kedilerin hediyesi. Bu dilek için sepetten kendin çıkar.") : L.T("Masada bu dileğe uygun bir şey yok. Sepetine dokun, çıkanı buraya getir.");
            more.text = cells.Count > Shown ? L.F("+{0} eşya daha", cells.Count - Shown) : "";
            bool free = cells.Exists(c0 => !GM.Board.IsNeeded(c0));   // something no order waits for
            all.interactable = free;
            all.GetComponent<Image>().color = Theme.Ui(free ? UIKit.Green : UIKit.Disabled);
            var tl = new Vector2(0f, 1f);
            for (int i = 0; i < cells.Count && i < Shown; i++)
            {
                var cell = cells[i];
                var d = GM.Board.Get(cell);
                var tile = UIKit.Img("Give", grid, ProcArt.Rounded, new Color(1f, 0.97f, 0.9f), true);
                tile.rectTransform.Anchor(tl, tl).At(new Vector2(i % Cols * 226f + 6f, -(i / Cols) * 226f), new Vector2(214f, 214f));
                var ic = UIKit.Img("Icon", tile.transform, ProcArt.Item(d.chain, d.level), Color.white);
                ic.preserveAspect = true;
                ic.rectTransform.At(new Vector2(0f, 22f), new Vector2(144f, 144f));
                var worth = UIKit.Txt("Worth", tile.transform, "+" + d.own, 36, UIKit.Orange);
                worth.font = UIKit.TitleFont;
                worth.rectTransform.At(new Vector2(0f, -76f), new Vector2(180f, 48f));
                if (GM.Board.IsNeeded(cell))
                {
                    // an order waits for this one: it goes only when it is tapped itself
                    var tick = UIKit.Img("Needed", tile.transform, ProcArt.Check, Color.white);
                    tick.rectTransform.Anchor(tl, tl).At(new Vector2(10f, -10f), new Vector2(44f, 44f));
                }
                tile.raycastTarget = true;
                tile.gameObject.AddComponent<Button>().onClick.AddListener(() => { if (GM.GiveWish(cell) && IsOpen) Fill(); });
            }
        }
    }

    /// <summary>The wishing customer's picture on the shelf over the table, with the count under it.</summary>
    public class WishBadge : MonoBehaviour
    {
        static readonly Vector2 Place = BoardController.CellPos(2, 0) + new Vector2(-18f, 6f);
        const float Reach = 74f;
        static readonly Color Paper = new Color(1f, 0.97f, 0.9f), Ink = new Color(0.35f, 0.22f, 0.13f);
        GameManager GM => GameManager.I;
        RectTransform rt;
        Image portrait, wanted;
        Text count;

        public static WishBadge Make(RectTransform shelf, int layer)
        {
            var size = new Vector2(104f, 104f);
            var bg = UIKit.ImgArt("Wish", shelf, ProcArt.InkCircle(size), Paper);
            bg.transform.SetSiblingIndex(layer);
            var b = bg.gameObject.AddComponent<WishBadge>();
            b.rt = bg.rectTransform;
            b.rt.At(Place, size);
            bg.raycastTarget = true;
            var btn = bg.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => b.GM.OpenWish());
            bg.gameObject.AddComponent<MinTouch>();
            b.portrait = UIKit.Img("Portrait", b.rt, null, Color.white);
            b.portrait.preserveAspect = true;
            b.portrait.rectTransform.At(new Vector2(0f, 4f), new Vector2(82f, 82f));
            b.wanted = UIKit.Img("Wanted", b.rt, null, Color.white);
            b.wanted.preserveAspect = true;
            b.wanted.rectTransform.At(new Vector2(44f, 30f), new Vector2(56f, 56f));
            var tag = UIKit.ImgArt("Tag", b.rt, ProcArt.Rounded, Paper, true);
            tag.rectTransform.At(new Vector2(0f, -52f), new Vector2(132f, 36f));
            b.count = UIKit.TxtRaw("Count", tag.transform, "", 28, Ink, TextAnchor.MiddleCenter, false);
            b.count.font = UIKit.TitleFont;
            UIKit.Stretch(b.count.rectTransform);
            bg.gameObject.SetActive(false);
            return b;
        }

        public void Refresh()
        {
            string chain = GM.WishChain;
            bool on = chain != null, came = on && !gameObject.activeSelf;
            gameObject.SetActive(on);
            if (!on) return;
            portrait.sprite = ProcArt.Customer(GM.WishCustomer.id, GM.FriendStage(GM.WishCustomer) >= GM.WishCustomer.FullLookStage);
            wanted.sprite = ProcArt.Item(chain, 4);
            count.text = GM.WishUnits + "/" + Economy.WishUnits;
            if (came) Tween.Pop(rt, 0.4f);
        }

        public void Hop() { if (gameObject.activeSelf) Tween.Punch(rt, 0.2f, 0.35f); }

        /// <summary>Was something let go on the picture? A little beside it counts too.</summary>
        public bool Over(Vector2 screen) => gameObject.activeInHierarchy
            && RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, screen, UIKit.CameraOf(rt), out var p)
            && Mathf.Abs(p.x) < Reach && Mathf.Abs(p.y) < Reach;
    }
}
