using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// Tower decoration sheet that slides up from the bottom. Two tabs:
    /// L.T("Envanter") (ornaments you own - tap to place on the floor in view) and L.T("Dükkân") (buy ornaments, tap twice).
    /// </summary>
    public class DecorPanel : MonoBehaviour
    {
        GameManager GM => GameManager.I;
        RectTransform sheet, rows;
        Text title, goldText;
        Button tabInv, tabShop, prevFloor, nextFloor, friendsToggle;
        const float SheetH = 1240f;
        bool shopTab;
        int floor;
        int armedSlot = -1, armedVariant = -1;
        float armedUntil;

        public bool IsOpen => gameObject.activeSelf;

        public void Build()
        {
            var root = (RectTransform)transform;
            UIKit.Stretch(root);
            var dimImg = root.gameObject.AddComponent<Image>();
            dimImg.color = Theme.Ui(new Color(0.03f, 0.01f, 0.06f, 0.2f));
            var dimBtn = root.gameObject.AddComponent<Button>();
            dimBtn.transition = Selectable.Transition.None;
            dimBtn.onClick.AddListener(Close);

            var bg = UIKit.Img("Sheet", root, ProcArt.Rounded, new Color(0.24f, 0.17f, 0.36f, 0.98f), true);
            bg.raycastTarget = true;
            bg.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;
            sheet = bg.rectTransform;
            sheet.anchorMin = new Vector2(0f, 0f);
            sheet.anchorMax = new Vector2(1f, 0f);
            sheet.pivot = new Vector2(0.5f, 0f);
            sheet.sizeDelta = new Vector2(-20f, SheetH);
            sheet.anchoredPosition = new Vector2(0f, 10f);

            var icon = UIKit.Img("Icon", sheet, ProcArt.Brush, Color.white);
            icon.rectTransform.Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(26f, -18f), new Vector2(84f, 84f));
            // floor picker: < 1. Kat > decides where a placed ornament goes
            prevFloor = UIKit.Btn("PrevFloor", sheet, "<", UIKit.PanelDark, () => ChangeFloor(-1), 48);
            ((RectTransform)prevFloor.transform).Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(126f, -12f), new Vector2(88f, 92f));
            title = UIKit.Txt("Title", sheet, "", 34, UIKit.Orange, TextAnchor.MiddleCenter, false);
            title.fontStyle = FontStyle.Bold;
            title.resizeTextForBestFit = true;   // long floor names shrink instead of wrapping
            title.resizeTextMinSize = 28;
            title.resizeTextMaxSize = 34;
            title.rectTransform.Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(222f, -14f), new Vector2(416f, 88f));
            nextFloor = UIKit.Btn("NextFloor", sheet, ">", UIKit.PanelDark, () => ChangeFloor(1), 48);
            ((RectTransform)nextFloor.transform).Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(646f, -12f), new Vector2(88f, 92f));
            var sub = UIKit.Txt("Sub", sheet, L.T("Oklarla katı seç, envanterden bir süse dokun."), 28, new Color(1f, 1f, 1f, 0.8f), TextAnchor.MiddleCenter, false);
            sub.rectTransform.Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f)).At(new Vector2(0f, -112f), new Vector2(1000f, 38f));

            var coin = UIKit.Img("Coin", sheet, ProcArt.Coin, Color.white);
            coin.rectTransform.Anchor(new Vector2(1f, 1f), new Vector2(0.5f, 0.5f)).At(new Vector2(-262f, -58f), new Vector2(50f, 50f));
            goldText = UIKit.Txt("Gold", sheet, "", 34, UIKit.Cream, TextAnchor.MiddleLeft, false);
            goldText.rectTransform.Anchor(new Vector2(1f, 1f), new Vector2(0.5f, 0.5f)).At(new Vector2(-168f, -58f), new Vector2(130f, 50f));

            var close = UIKit.Btn("Close", sheet, "X", new Color(0.8f, 0.3f, 0.35f), Close, 40);
            ((RectTransform)close.transform).Anchor(new Vector2(1f, 1f), new Vector2(1f, 1f)).At(new Vector2(-18f, -18f), new Vector2(84f, 84f));

            tabInv = UIKit.Btn("TabInv", sheet, L.T("Envanter"), UIKit.PanelDark, () => SetTab(false), 32);
            ((RectTransform)tabInv.transform).Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f)).At(new Vector2(-250f, -158f), new Vector2(480f, 100f));
            tabShop = UIKit.Btn("TabShop", sheet, L.T("Dükkân"), UIKit.PanelDark, () => SetTab(true), 32);
            ((RectTransform)tabShop.transform).Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f)).At(new Vector2(250f, -158f), new Vector2(480f, 100f));

            rows = UIKit.Rect("Rows", sheet);
            UIKit.Stretch(rows, 20f, 20f, 270f, 130f);

            // best friends visiting the tower: on / off
            friendsToggle = UIKit.Btn("FriendsToggle", sheet, "", UIKit.PanelDark, () => { GM.SetTowerFriends(!GM.TowerFriendsOn); Fill(); }, 28);
            ((RectTransform)friendsToggle.transform).Anchor(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f)).At(new Vector2(0f, 20f), new Vector2(760f, 100f));
            gameObject.SetActive(false);
        }

        public void Open(int targetFloor)
        {
            Sfx.Play("page");
            floor = targetFloor;
            armedSlot = -1;
            // start on the shop if there is nothing to place yet
            shopTab = !HasInventory();
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            Fill();
            var s = sheet;
            Tween.Run(0.3f, t => { if (s) s.anchoredPosition = new Vector2(0f, Mathf.Lerp(-SheetH, 10f, Tween.OutCubic(t))); });
        }

        public void Close() => gameObject.SetActive(false);

        bool HasInventory()
        {
            for (int s = 0; s < Decor.Slots; s++)
                for (int v = 1; v < Decor.Variants; v++)
                    if (GM.InventoryCount(Decor.ItemId(s, v)) > 0) return true;
            return false;
        }

        void ChangeFloor(int dir)
        {
            int open = GM.TowerFloorsOpen;
            if (open <= 1) { GM.Toast(L.T("Başka kat açmak için kulede kilitli kata dokun.")); return; }
            floor = (floor + dir + open) % open;   // wraps around: after the top floor comes floor 1
            Sfx.Play("page");
            Fill();
        }

        void SetTab(bool shop)
        {
            shopTab = shop;
            armedSlot = -1;
            Fill();
        }

        void Update()
        {
            if (armedSlot >= 0 && Time.unscaledTime > armedUntil) { armedSlot = -1; Fill(); }
        }

        void Fill()
        {
            for (int i = rows.childCount - 1; i >= 0; i--) Destroy(rows.GetChild(i).gameObject);
            title.text = L.F("{0}. Kat  •  {1}", floor + 1, Tower.FloorNames[floor]);
            bool many = GM.TowerFloorsOpen > 1;
            prevFloor.gameObject.SetActive(many);
            nextFloor.gameObject.SetActive(many);
            goldText.text = GM.Gold.ToString();
            bool on = GM.TowerFriendsOn;
            friendsToggle.gameObject.SetActive(GM.BestFriendsToday(1).Count > 0);   // only once there is a best friend
            friendsToggle.Label().text = on ? L.T("Can dostları kuleye gelsin: Açık") : L.T("Can dostları kuleye gelsin: Kapalı");
            friendsToggle.GetComponent<Image>().color = Theme.Ui(on ? UIKit.Green : UIKit.PanelDark);
            tabInv.GetComponent<Image>().color = Theme.Ui(shopTab ? UIKit.PanelDark : UIKit.Orange);
            tabShop.GetComponent<Image>().color = Theme.Ui(shopTab ? UIKit.Orange : UIKit.PanelDark);

            for (int slot = 0; slot < Decor.Slots; slot++)
            {
                var row = UIKit.Rect("Row", rows);
                row.anchorMin = new Vector2(0f, 1f);
                row.anchorMax = new Vector2(1f, 1f);
                row.pivot = new Vector2(0.5f, 1f);
                row.anchoredPosition = new Vector2(0f, -slot * 210f);
                row.sizeDelta = new Vector2(0f, 200f);

                var label = UIKit.Txt("Label", row, Decor.SlotNames[slot], 30, UIKit.Cream, TextAnchor.MiddleLeft, false);
                label.fontStyle = FontStyle.Bold;
                label.rectTransform.Anchor(new Vector2(0f, 0.5f), new Vector2(0f, 0.5f)).At(new Vector2(12f, 10f), new Vector2(200f, 60f));

                for (int v = 1; v < Decor.Variants; v++)
                    Tile(row, slot, v, 214f + (v - 1) * 268f);
            }
        }

        void Tile(RectTransform row, int slot, int v, float x)
        {
            string id = Decor.ItemId(slot, v);
            int have = GM.InventoryCount(id);
            int price = Decor.TowerPrice(slot, v);
            bool armed = armedSlot == slot && armedVariant == v;
            bool dim = !shopTab && have == 0;

            var bg = UIKit.Img("Tile", row, ProcArt.Rounded, armed ? UIKit.Orange : new Color(0.14f, 0.09f, 0.2f, 0.95f), true);
            var rt = bg.rectTransform;
            rt.Anchor(new Vector2(0f, 0.5f), new Vector2(0f, 0.5f)).At(new Vector2(x, 0f), new Vector2(260f, 200f));
            bg.raycastTarget = true;
            var b = bg.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            int s0 = slot, v0 = v;
            b.onClick.AddListener(() => OnTile(s0, v0));

            var tint = dim ? new Color(1f, 1f, 1f, 0.45f) : Color.white;
            var ic = UIKit.Img("Icon", rt, DecorArt.Icon(slot, v), tint);
            ic.rectTransform.At(new Vector2(0f, 39f), new Vector2(slot == 0 ? 236f : 150f, 106f));   // its name and its price stand below it
            ic.preserveAspect = true;

            var name = UIKit.Txt("Name", rt, Decor.VariantNames[slot][v], 28, new Color(1f, 1f, 1f, dim ? 0.85f : 1f), TextAnchor.MiddleCenter, false);
            name.rectTransform.Anchor(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f)).At(new Vector2(0f, 44f), new Vector2(256f, 36f));

            string caption;
            Color capColor;
            if (shopTab)
            {
                caption = armed ? L.T("Emin misin?") : L.F("{0} altın", price);
                capColor = armed ? Color.white : GM.Gold >= price ? UIKit.Cream : new Color(1f, 0.55f, 0.5f);
            }
            else
            {
                caption = have > 0 ? L.F("x{0}  Yerleştir", have) : L.T("Yok");
                capColor = have > 0 ? UIKit.Cream : new Color(1f, 1f, 1f, 0.85f);
            }
            var cap = UIKit.Txt("Cap", rt, caption, 28, capColor, TextAnchor.MiddleCenter, false);
            cap.rectTransform.Anchor(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f)).At(new Vector2(0f, 10f), new Vector2(256f, 36f));

            // in the shop, show how many you already have in a corner badge
            if (shopTab && have > 0)
            {
                var badge = UIKit.Img("Have", rt, ProcArt.Circle, UIKit.Green);
                badge.rectTransform.At(new Vector2(104f, 74f), new Vector2(48f, 48f));
                var bt = UIKit.Txt("N", badge.transform, have.ToString(), 28, Color.white, TextAnchor.MiddleCenter, false);
                UIKit.Stretch(bt.rectTransform);
            }
        }

        void OnTile(int slot, int v)
        {
            string id = Decor.ItemId(slot, v);
            if (!shopTab)
            {
                if (GM.InventoryCount(id) <= 0) { GM.Toast(L.T("Bu süsten yok. Dükkân sekmesinden alabilirsin.")); return; }
                Close();
                GM.TowerUI.PlaceFromInventory(id, floor);
                return;
            }
            int price = Decor.TowerPrice(slot, v);
            if (armedSlot == slot && armedVariant == v && Time.unscaledTime <= armedUntil)
            {
                armedSlot = -1;
                if (GM.BuyTowerDecor(slot, v)) Sfx.Play("gift");
                Fill();
                return;
            }
            if (GM.Gold < price) { GM.Toast(L.F("{0} için {1} altın gerekiyor.", Decor.VariantNames[slot][v], price)); Feel.NotAllowed(); return; }
            armedSlot = slot;
            armedVariant = v;
            armedUntil = Time.unscaledTime + 3f;
            Fill();
        }
    }
}
