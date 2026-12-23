using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>Three customers (ghosts and fantasy creatures) asking for ingredients; each order makes them a better friend.
    /// They stand in a queue: a served customer hops happily and leaves, everyone to its right walks one place left,
    /// and the new customer walks in from the right edge.</summary>
    public class OrderPanel : MonoBehaviour
    {
        const int SlotCount = 3;
        const float Spacing = 311f;      // card centre to card centre: the three panels of the counter drawing
        const int MaxReqs = 3;           // places for wanted items in the bubble
        const float WalkSpeed = 560f;    // px per second while walking to a place in the queue
        const float HappyTime = 0.9f;    // the served customer's happy hop before the card fades
        const float FadeTime = 0.25f;

        static float BaseX(int slot) => (slot - 1) * Spacing;

        enum Pose { Idle, Walk, Happy }

        class Card
        {
            public string custId;        // null: an old-style ghost without a customer
            public bool stranger;        // not met yet: a hopping silhouette in the fog
            public bool fullLook;        // friends enough to wear its signature items: the dressed portrait while standing
            public Sprite still;         // the portrait shown when there is no drawn frame
            public float offset;         // x distance still to walk to its place
            public Pose pose;
            public float poseTime;
            public bool served;          // delivered: hopping, then leaves the queue
            public RectTransform root;   // front layer (in front of the counter): the bubble with the wanted items
            public CanvasGroup group;
            public RectTransform desk;   // on the counter itself, never moves: name plate, reward and buttons
            public CanvasGroup deskGroup;
            public RectTransform back;   // back layer (behind the counter): the customer, its glow and fog
            public CanvasGroup backGroup;
            public float Alpha { set { group.alpha = value; backGroup.alpha = value; } }
            public Image ghost;
            public Image fog, glow, heart;
            public Text name, heartText;
            public RectTransform bubble;
            public RectTransform[] tiles = new RectTransform[MaxReqs];
            public Image[] tileImgs = new Image[MaxReqs];
            public Image[] icons = new Image[MaxReqs];
            public Image[] checks = new Image[MaxReqs];
            public Button give;
            public Press givePress;
            public Button make;          // L.T("Yaptır"): a Mini Apprentice fetches the potion's ingredients
            public Press makePress;
            public Image makeImg;
            public Text makeText;
            public Image tag;            // the price tag that shows the reward while the order is not ready
            public RectTransform reward; // coin and seal with their numbers: on the tag, or inside the button that shows
            public Image coin, seal;
            public Text coinText, sealText, extraText;   // extra: the first five orders of the day
            public int gold = -1, seals = -1, extra = -1;    // what the numbers say now
        }

        /// <summary>Knows whether a finger is on the button, so it can be drawn pushed in.</summary>
        class Press : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
        {
            public bool Down { get; private set; }
            public void OnPointerDown(PointerEventData e) => Down = true;
            public void OnPointerUp(PointerEventData e) => Down = false;
            public void OnPointerExit(PointerEventData e) => Down = false;
            void OnDisable() => Down = false;
        }

        readonly Card[] cards = new Card[SlotCount];
        readonly OrderSave[] orders = new OrderSave[SlotCount];
        readonly bool[] ready = new bool[SlotCount];

        GameManager GM => GameManager.I;
        RectTransform area;
        /// <summary>She sits on the counter between the first two customers.</summary>
        public CounterCat KaraPati { get; private set; }
        bool flowing;    // the serve -> leave -> walk up coroutine is running
        bool fading;     // served cards are fading out: no new deliveries until the queue is rebuilt

        // Layout inside the 444-high order area, one column per panel of the counter drawing. From top to bottom: the
        // bubble with the wanted items, the customer behind the counter, the name plate on the edge of the countertop,
        // and the panel with the reward: a price tag while the order is not ready, the whole panel a button when it is.
        public const float CardH = 444f;
        const float CardW = 300f;
        static readonly Vector2 CounterSize = new Vector2(1060f, 290f);   // drawn 1024x301
        const float TableY = -223f;      // the back edge of the countertop: the customer disappears behind it
        const float BubbleY = -46f, BubbleH = 88f;
        const float ReqStep = 84f;       // one wanted item in the bubble
        const float ReqSize = 74f;
        const float HeadY = -106f;       // the top of the customer's head, right under the bubble
        const float GhostSize = 200f;
        const float FogY = -50f;         // inside the customer
        const float PlateY = -254f;      // name plate
        const float PanelY = -347f;      // middle of the counter's front panel
        static readonly Vector2 ButtonSize = new Vector2(258f, 112f);

        // the counter is the same drawing in every theme, so what lies on it keeps its own colours too
        static readonly Color Paper = new Color(1f, 0.97f, 0.9f);
        static readonly Color PaperInk = new Color(0.35f, 0.22f, 0.13f);
        static readonly Color ExtraInk = new Color(0.78f, 0.33f, 0.08f);

        RectTransform NewLayer(string name, int i)
        {
            var rt = UIKit.Rect(name + i, area);
            return rt.Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f)).At(new Vector2(BaseX(i), 0f), new Vector2(CardW, CardH));
        }

        public void Build(RectTransform area)
        {
            this.area = area;
            // back layers first, then the counter, then the front layers: the customer is behind the counter,
            // its order in front of it
            for (int i = 0; i < SlotCount; i++)
            {
                var card = new Card();
                card.back = NewLayer("Customer", i);
                card.backGroup = card.back.gameObject.AddComponent<CanvasGroup>();
                cards[i] = card;
            }
            var counterArt = ProcArt.Room("order_counter");
            if (counterArt)
            {
                var counter = UIKit.ImgArt("Counter", area, counterArt, Color.white);
                counter.preserveAspect = false;
                counter.rectTransform.Anchor(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f)).At(Vector2.zero, CounterSize);
            }
            KaraPati = CounterCat.Make(this, area);   // on the counter: before the customers, behind the bubbles and buttons
            for (int i = 0; i < SlotCount; i++)
            {
                int slot = i;
                var card = cards[i];
                card.root = NewLayer("Order", i);
                card.group = card.root.gameObject.AddComponent<CanvasGroup>();
                card.desk = NewLayer("Desk", i);
                card.deskGroup = card.desk.gameObject.AddComponent<CanvasGroup>();
                card.deskGroup.alpha = 0f;

                // golden glow behind a best friend
                card.glow = UIKit.Img("Glow", card.back, ProcArt.Sparkle, new Color(1f, 0.85f, 0.35f, 0.8f));
                card.glow.rectTransform.Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f)).At(new Vector2(0f, -170f), new Vector2(230f, 230f));
                card.ghost = UIKit.Img("Ghost", card.back, ProcArt.Ghost(0), Color.white);
                card.ghost.rectTransform.Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f)).At(new Vector2(0f, -170f), new Vector2(GhostSize, GhostSize));
                card.ghost.preserveAspect = true;
                // tap the customer: how good friends you are
                card.ghost.raycastTarget = true;
                var cb = card.ghost.gameObject.AddComponent<Button>();
                cb.transition = Selectable.Transition.None;
                cb.onClick.AddListener(() => ShowFriendInfo(slot));
                card.fog = UIKit.Img("Fog", card.ghost.transform, ProcArt.Fog, Color.white);
                card.fog.rectTransform.At(new Vector2(0f, FogY), new Vector2(170f, 104f));
                card.fog.raycastTarget = false;
                BuildBubble(card, slot);
                BuildDesk(card, slot);
                ShowCard(i);
            }
        }

        /// <summary>What the customer wants, in a bubble over its head.</summary>
        void BuildBubble(Card card, int slot)
        {
            var bubble = UIKit.ImgArt("Bubble", card.root, ProcArt.Rounded, Paper, true);
            card.bubble = bubble.rectTransform;
            card.bubble.Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f)).At(new Vector2(0f, BubbleY), new Vector2(110f, BubbleH));
            // two little puffs lead from the bubble to the customer
            Puff(card.bubble, new Vector2(17f, -BubbleH * 0.5f - 5f), 24f);
            Puff(card.bubble, new Vector2(4f, -BubbleH * 0.5f - 17f), 15f);
            for (int k = 0; k < MaxReqs; k++)
            {
                // invisible tap area around the item: tap what the customer wants and its info sheet opens
                var tile = UIKit.ImgArt("Req" + k, card.bubble, null, new Color(1f, 1f, 1f, 0f));
                card.tiles[k] = tile.rectTransform;
                card.tileImgs[k] = tile;
                tile.raycastTarget = true;
                var tb = tile.gameObject.AddComponent<Button>();
                tb.transition = Selectable.Transition.None;
                int kk = k;
                tb.onClick.AddListener(() => ShowReqInfo(slot, kk));
                card.tiles[k].sizeDelta = new Vector2(ReqStep, BubbleH);
                card.icons[k] = UIKit.Img("Icon", tile.transform, null, Color.white);
                card.icons[k].rectTransform.sizeDelta = new Vector2(ReqSize, ReqSize);
                card.icons[k].preserveAspect = true;
                card.checks[k] = UIKit.Img("Check", tile.transform, ProcArt.Check, Color.white);
                card.checks[k].rectTransform.At(new Vector2(26f, -26f), new Vector2(40f, 40f));
            }
        }

        static void Puff(Transform parent, Vector2 pos, float size)
        {
            var box = new Vector2(size, size);
            UIKit.ImgArt("Puff", parent, ProcArt.InkCircle(box), Paper).rectTransform.At(pos, box);
        }

        /// <summary>Name plate with the friendship heart, and the counter panel with the reward and the buttons.</summary>
        void BuildDesk(Card card, int slot)
        {
            var top = new Vector2(0.5f, 1f);
            var mid = new Vector2(0.5f, 0.5f);
            var plate = UIKit.ImgArt("Plate", card.desk, ProcArt.Rounded, Paper, true);
            plate.rectTransform.Anchor(top, mid).At(new Vector2(0f, PlateY), new Vector2(286f, 48f));
            card.heart = UIKit.Img("Heart", plate.transform, ProcArt.Heart, Color.white);
            card.heart.rectTransform.At(new Vector2(-128f, 1f), new Vector2(60f, 60f));
            card.heartText = UIKit.TxtRaw("N", card.heart.transform, "0", 30, UIKit.Cream);
            card.heartText.font = UIKit.TitleFont;
            card.heartText.rectTransform.At(new Vector2(0f, 3f), new Vector2(56f, 40f));
            card.name = UIKit.TxtRaw("Name", plate.transform, "", 30, PaperInk, TextAnchor.MiddleCenter, false);
            card.name.font = UIKit.TitleFont;
            card.name.rectTransform.At(new Vector2(18f, 1f), new Vector2(236f, 42f));
            card.name.resizeTextForBestFit = true;
            card.name.resizeTextMinSize = 20;
            card.name.resizeTextMaxSize = 30;
            card.name.verticalOverflow = VerticalWrapMode.Truncate;   // long names get smaller, never a second line

            card.tag = UIKit.ImgArt("Tag", card.desk, ProcArt.Rounded, Paper, true);
            card.tag.rectTransform.Anchor(top, mid).At(new Vector2(0f, PanelY), new Vector2(236f, 60f));

            // "Yaptır" / "Hazırla" and "Ver" share the panel: only one of them shows at a time
            card.make = DeskButton("Make", card.desk, L.T("Yaptır"), UIKit.Orange, () => MakePotion(slot));
            card.makeImg = card.make.GetComponent<Image>();
            card.makeText = card.make.Label();
            card.makePress = card.make.gameObject.AddComponent<Press>();
            card.make.gameObject.SetActive(false);
            card.give = DeskButton("Give", card.desk, L.T("Ver"), UIKit.Green, () => Deliver(slot));
            card.givePress = card.give.gameObject.AddComponent<Press>();
            card.give.gameObject.SetActive(false);

            card.reward = UIKit.Rect("Reward", card.desk);   // ShowAction puts it in its place
            card.reward.sizeDelta = new Vector2(200f, 48f);
            card.coin = UIKit.Img("Coin", card.reward, ProcArt.Coin, Color.white);
            card.seal = UIKit.Img("Stamp", card.reward, ProcArt.Stamp, Color.white);
            card.coinText = RewardNumber(card.reward);
            card.sealText = RewardNumber(card.reward);
            card.extraText = RewardNumber(card.reward);
        }

        static Button DeskButton(string name, Transform parent, string label, Color bg, System.Action onClick)
        {
            var b = UIKit.Btn(name, parent, label, bg, onClick, 38);
            ((RectTransform)b.transform).Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f)).At(new Vector2(0f, PanelY), ButtonSize);
            MinTouch.Manual(b, new Vector4(-12f, -16f, -12f, -16f));   // touch area: the whole panel
            var t = b.Label();
            UIKit.Stretch(t.rectTransform, 12f, 12f, 8f, 54f);   // the reward is under it
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 26;
            t.resizeTextMaxSize = 38;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            return b;
        }

        static Text RewardNumber(Transform parent)
        {
            var t = UIKit.TxtRaw("N", parent, "", 34, UIKit.Cream, TextAnchor.MiddleLeft);
            t.font = UIKit.TitleFont;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            return t;
        }

        /// <summary>Coin, number, seal, number: one centred row, as wide as its numbers need.</summary>
        static void LayReward(Card card)
        {
            const float icon = 44f, gap = 5f, between = 18f, room = 232f;
            float a = card.coinText.preferredWidth, b = card.sealText.preferredWidth;
            float e = card.extra > 0 ? card.extraText.preferredWidth + gap : 0f;
            float wide = icon + gap + a + between + icon + gap + b + e;
            float x = -wide * 0.5f;
            card.reward.localScale = Vector3.one * Mathf.Min(1f, room / wide);
            card.tag.rectTransform.sizeDelta = new Vector2(card.extra > 0 ? 258f : 236f, 60f);
            card.coin.rectTransform.At(new Vector2(x + icon * 0.5f, 0f), new Vector2(icon, icon));
            x += icon + gap;
            card.coinText.rectTransform.At(new Vector2(x + a * 0.5f, 1f), new Vector2(a + 1f, 44f));
            x += a + between;
            card.seal.rectTransform.At(new Vector2(x + icon * 0.5f, 0f), new Vector2(icon, icon));
            x += icon + gap;
            card.sealText.rectTransform.At(new Vector2(x + b * 0.5f, 1f), new Vector2(b + 1f, 44f));
            x += b;
            card.extraText.gameObject.SetActive(card.extra > 0);
            if (card.extra > 0) card.extraText.rectTransform.At(new Vector2(x + e * 0.5f, 1f), new Vector2(e + 1f, 44f));
        }

        /// <summary>Writes what the order pays right now, so the card always says what is paid.</summary>
        void ShowPay(int i)
        {
            var o = orders[i];
            if (o == null) return;
            var card = cards[i];
            int gold = Reward(o), seals = StampReward(o), extra = GM.FiveBonus;
            if (gold == card.gold && seals == card.seals && extra == card.extra) return;
            card.gold = gold;
            card.seals = seals;
            card.extra = extra;
            card.coinText.text = gold.ToString();
            card.sealText.text = seals.ToString();
            card.extraText.text = "+" + extra;
            LayReward(card);
        }

        /// <summary>What the panel shows: the green "Ver" when everything is on the table, else the Mini Apprentice's
        /// button when it can help, else only the price tag.</summary>
        void ShowAction(int i, bool make)
        {
            var card = cards[i];
            bool has = orders[i] != null, give = has && ready[i];
            make &= has && !give;
            card.give.gameObject.SetActive(give);
            card.make.gameObject.SetActive(make);
            card.tag.gameObject.SetActive(has && !give && !make);
            var home = give ? card.give.transform : make ? card.make.transform : card.tag.transform;
            if (card.reward.parent == home) return;
            bool onTag = home == card.tag.transform;
            card.reward.SetParent(home, false);
            card.reward.anchoredPosition = new Vector2(0f, onTag ? 0f : -24f);
            foreach (var t in new[] { card.coinText, card.sealText })
            {
                t.color = onTag ? PaperInk : UIKit.Cream;
                t.GetComponent<Outline>().enabled = !onTag;
            }
            card.extraText.color = onTag ? ExtraInk : UIKit.Cream;
            card.extraText.GetComponent<Outline>().enabled = !onTag;
        }

        /// <summary>The panel button: breathes while the order can be given, sinks under the finger.</summary>
        static void AnimateButton(Button b, Press press, bool breathe, float t)
        {
            if (!b.gameObject.activeSelf) return;
            bool down = press.Down && b.interactable;
            b.transform.localScale = Vector3.one * (down ? 0.93f : breathe ? 1f + Mathf.Sin(t * 6f) * 0.025f * Motion.Sway : 1f);
            ((RectTransform)b.transform).anchoredPosition = new Vector2(0f, down ? PanelY - 4f : PanelY);
        }

        float makeTick;

        /// <summary>The first visible "Hazırla"/"Yaptır" button (for the star Mini Apprentice hint), or null.</summary>
        public RectTransform FirstMakeButton()
        {
            for (int i = 0; i < SlotCount; i++)
                if (cards[i] != null && cards[i].make && cards[i].make.gameObject.activeInHierarchy) return (RectTransform)cards[i].make.transform;
            return null;
        }

        bool countessIntro;   // the Countess introduced herself (checked until she first comes)

        /// <summary>The first night the Countess is among the orders, she introduces herself.</summary>
        void CountessIntro()
        {
            if (countessIntro || GM == null || !GM.OnBoard || GM.ModalOpen) return;
            for (int i = 0; i < SlotCount; i++)
            {
                if (orders[i] == null || orders[i].cust != Customers.NightOwl) continue;
                countessIntro = true;
                if (!GM.FirstTime("intro_kontes")) return;
                var c = Customers.Get(Customers.NightOwl);
                GM.ShowDialog(c.name, L.T("İyi geceler, genç simyacı... Ben Yarasa Kontes. Yalnızca geceleri, 20:00 ile 06:00 arasında uğrarım. Siparişlerim zordur ama karşılığında 1,5 kat altın ve fazladan Pati Mührü öderim."));
                return;
            }
        }

        void Update()
        {
            float t = Time.time;
            // the Mini Apprentice comes, goes and gets busy without the board changing: check now and then
            makeTick -= Time.unscaledDeltaTime;
            if (makeTick <= 0f) { makeTick = 0.5f; for (int i = 0; i < SlotCount; i++) { RefreshMake(i); ShowPay(i); } CountessIntro(); }
            for (int i = 0; i < SlotCount; i++)
            {
                if (cards[i] == null) continue;
                Walk(i);
                AnimateCustomer(i, t);
                var f = cards[i]?.fog;
                if (f && f.gameObject.activeSelf) f.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(t * 0.7f + i) * 8f * Motion.Sway, FogY);
                var gl = cards[i]?.glow;
                if (gl && gl.gameObject.activeSelf) gl.rectTransform.localRotation = Quaternion.Euler(0f, 0f, t * 20f * Motion.Sway);
                AnimateButton(cards[i].give, cards[i].givePress, true, t);
                AnimateButton(cards[i].make, cards[i].makePress, false, t);
                // name, reward and buttons belong to the panel: they show once the customer stands in front of it
                bool here = orders[i] != null && cards[i].pose == Pose.Idle;
                var dg = cards[i].deskGroup;
                if (here && dg.alpha < 1f)   // laid down at once, never half see-through
                {
                    dg.alpha = 1f;
                    Tween.Punch(cards[i].desk, 0.04f, 0.2f);
                }
                else if (!here) dg.alpha = 0f;
                dg.blocksRaycasts = here;
            }
        }

        void SetPose(int i, Pose p)
        {
            cards[i].pose = p;
            cards[i].poseTime = 0f;
        }

        /// <summary>Moves a walking card toward its place in the queue; it settles with a little bump.</summary>
        void Walk(int i)
        {
            var card = cards[i];
            card.poseTime += Time.deltaTime;
            if (card.pose == Pose.Walk)
            {
                card.offset = Mathf.MoveTowards(card.offset, 0f, WalkSpeed * Time.deltaTime);
                if (card.offset <= 0f) { SetPose(i, Pose.Idle); Tween.Punch(card.root, 0.05f, 0.25f); }
            }
            card.root.anchoredPosition = card.back.anchoredPosition = new Vector2(BaseX(i) + card.offset, 0f);
        }

        /// <summary>The customer's picture for this moment: drawn walk / idle / happy frames when it has them,
        /// otherwise its portrait, hopping while it walks and floating while it waits.</summary>
        void AnimateCustomer(int i, float t)
        {
            var card = cards[i];
            var g = card.ghost;
            if (!g || !g.gameObject.activeSelf) return;
            float y = 0f, pt = card.poseTime;
            bool drawn = card.custId != null && !card.stranger;
            Sprite frame = null;
            switch (card.pose)
            {
                case Pose.Walk:
                    if (drawn) frame = ProcArt.CustomerFrame(card.custId, ProcArt.CustAnim.Walk, (int)(pt * 8f));
                    if (!frame) y += Mathf.Abs(Mathf.Sin(pt * 10f)) * 10f;
                    break;
                case Pose.Happy:
                    if (drawn) frame = ProcArt.CustomerFrame(card.custId, ProcArt.CustAnim.Happy, (int)(pt * 5f));
                    y += Mathf.Abs(Mathf.Sin(pt * Mathf.PI * 2.5f)) * 14f * Mathf.Clamp01(1f - pt / HappyTime);
                    break;
                default:
                    if (drawn && !card.fullLook) frame = ProcArt.CustomerFrame(card.custId, ProcArt.CustAnim.Idle, (int)(pt * 2.5f));
                    if (!frame) y += Mathf.Sin(t * 2f + i * 1.7f) * 6f;
                    break;
            }
            y *= Motion.Sway;
            var want = frame ? frame : card.still;
            if (want && g.sprite != want) g.sprite = want;
            // every frame of a customer hangs from the same look, so it doesn't jump between frames
            var look = frame ? ProcArt.CustomerFrame(card.custId, ProcArt.CustAnim.Idle, 0) : card.still;
            g.rectTransform.anchoredPosition = new Vector2(0f, StandY(look ? look : want) + y);
        }

        static readonly Dictionary<Sprite, float> standY = new Dictionary<Sprite, float>();

        /// <summary>Where to put a customer's picture so its head is right under the bubble: the drawings fill their
        /// squares differently (a flat caterpillar, a tall hat), and a short one still has to reach the counter.</summary>
        static float StandY(Sprite s)
        {
            if (!s) return HeadY - GhostSize * 0.5f;
            if (standY.TryGetValue(s, out float y)) return y;
            float hi = float.MinValue, lo = float.MaxValue;
            foreach (var v in s.vertices) { hi = Mathf.Max(hi, v.y); lo = Mathf.Min(lo, v.y); }   // the mesh follows the drawing's edge
            float k = GhostSize * s.pixelsPerUnit / s.rect.height;
            y = Mathf.Min(HeadY - hi * k, TableY - 14f - lo * k);
            standY[s] = y;
            return y;
        }

        /// <summary>The potion this order wants (recipe), or null for an ingredient order.</summary>
        Recipe WantedPotion(int slot)
        {
            var o = orders[slot];
            if (o == null) return null;
            foreach (var q in o.reqs) if (Chains.IsPotion(q.chain)) return Recipes.Get(q.level);
            return null;
        }

        void RefreshMake(int i)
        {
            var card = cards[i];
            if (card == null || card.make == null || GM == null) return;
            if (GM.Cats == null) { ShowAction(i, false); return; }
            var r = WantedPotion(i);
            // star Mini Apprentice: "Hazırla" does the whole order (potion and ingredients);
            // a plain one: "Yaptır" only brings a missing potion's ingredients to the pot
            bool potionMissing = r != null && Missing(i, true);
            bool star = GM.Cats.HasStarMini;
            bool ingredientMissing = Missing(i, false);
            bool show = !ready[i] && (star ? potionMissing || ingredientMissing : potionMissing && GM.Cats.HasMini);
            ShowAction(i, show);
            if (!show) return;
            // busy: the Mini is working, or the pot is in use and there is nothing else to prepare meanwhile
            bool busy = GM.Cats.MiniBusy || (potionMissing && GM.Cats.PotBusy && !(star && ingredientMissing));
            card.makeImg.color = Theme.Ui(busy ? UIKit.Disabled : UIKit.Orange);
            card.makeText.text = busy ? L.T("Meşgul") : star ? L.T("Hazırla") : L.T("Yaptır");
        }

        /// <summary>Is a potion (potion = true) or an ingredient (false) of this order still missing from the table?</summary>
        bool Missing(int slot, bool potion)
        {
            var o = orders[slot];
            var card = cards[slot];
            if (o == null || card == null) return false;
            for (int k = 0; k < o.reqs.Count && k < card.checks.Length; k++)
            {
                if (Chains.IsPotion(o.reqs[k].chain) != potion) continue;
                if (card.checks[k] && !card.checks[k].gameObject.activeSelf) return true;
            }
            return false;
        }

        void MakePotion(int slot)
        {
            var r = WantedPotion(slot);
            var potion = r != null && Missing(slot, true) ? r : null;   // brew only when it is not on the table yet
            Tween.Punch(cards[slot].make.transform, 0.1f, 0.2f);
            if (GM.Cats.HasStarMini) GM.Cats.MiniOrder(orders[slot], potion);
            else if (potion != null) GM.Cats.MiniBrew(potion);
            RefreshMake(slot);
        }

        void ShowFriendInfo(int slot)
        {
            var o = orders[slot];
            var c = o != null ? Customers.Get(o.cust) : null;
            if (c == null) return;
            Tween.Punch(cards[slot].ghost.rectTransform, 0.1f, 0.25f);
            Sfx.Play("click");
            int st = GM.FriendStage(c), pts = GM.FriendPoints(c);
            string who = st == 0 ? L.T("Sisin içindeki yabancı") : c.name;
            if (st >= c.MaxStage) { GM.Toast(L.F("{0} artık {1}! Siparişleri +1 Pati Mührü verir.", who, Customers.BestFriend), UIKit.Orange, 4f); return; }
            int need = c.PointsFor(st + 1) - pts;
            GM.Toast(who + " · " + Customers.StageName(c, st) + " (" + st + "/" + c.MaxStage + ", " + c.difficulty + ")\n"
                + L.F("{0} olmak için {1} sipariş puanı daha. İksir 2 sayar.", Customers.StageName(c, st + 1), need), UIKit.Cream, 4f);
        }

        void ShowReqInfo(int slot, int k)
        {
            var o = orders[slot];
            if (o == null || k >= o.reqs.Count) return;
            var q = o.reqs[k];
            Tween.Punch(cards[slot].tiles[k], 0.1f, 0.2f);
            GM.OpenItemInfo(new ItemData(q.chain, q.level));
        }

        // ------------------------------------------------------------ tutorial helpers
        public RectTransform ReadyGiveButton()
        {
            for (int i = 0; i < SlotCount; i++)
                if (ready[i] && orders[i] != null) return (RectTransform)cards[i].give.transform;
            return null;
        }

        /// <summary>The "Ver" button of an order that can be given this very moment, or null.</summary>
        public RectTransform GiveNow()
        {
            if (fading) return null;
            for (int i = 0; i < SlotCount; i++)
                if (ready[i] && orders[i] != null && cards[i].pose == Pose.Idle) return (RectTransform)cards[i].give.transform;
            return null;
        }

        public bool SomebodyWalks
        {
            get
            {
                foreach (var c in cards) if (c.pose == Pose.Walk) return true;
                return false;
            }
        }

        /// <summary>What the waiting orders still miss, the first customer's first: ingredients and potions.</summary>
        public void StillMissing(out List<ReqSave> things, out List<Recipe> potions)
        {
            things = new List<ReqSave>();
            potions = new List<Recipe>();
            for (int i = 0; i < SlotCount; i++)
            {
                var o = orders[i];
                if (o == null || ready[i]) continue;
                for (int k = 0; k < o.reqs.Count && k < MaxReqs; k++)
                {
                    if (cards[i].checks[k].gameObject.activeSelf) continue;
                    var r = Chains.IsPotion(o.reqs[k].chain) ? Recipes.Get(o.reqs[k].level) : null;
                    if (r == null) things.Add(o.reqs[k]); else potions.Add(r);
                }
            }
        }

        public RectTransform FirstReqTile()
        {
            for (int i = 0; i < SlotCount; i++)
                if (orders[i] != null) return cards[i].tiles[0];
            return null;
        }

        // ------------------------------------------------------------ orders
        OrderSave Generate()
        {
            int served = GM.Served;
            if (GM.Ftue && GM.Stat("first_orders") < FirstSteps.Orders.Length) return FirstOrder(GM.Stat("first_orders"));
            int maxLvl = Mathf.Clamp(2 + served / 3, 2, 5);
            int minLvl = Mathf.Max(1, maxLvl - 2);
            int count = (served >= 2 && Random.value < 0.45f) ? 2 : 1;
            // a seasoned shop sometimes gets a big single wish (level 6); level 7 is only for the collection
            bool big = served >= Economy.HardFrom && Random.value < Economy.HardChance;
            if (big) { count = 1; minLvl = maxLvl = 6; }

            // only customers that already visit at the player's level, and not one already waiting
            var used = new HashSet<string>();
            foreach (var o in orders) if (o != null && o.cust != null) used.Add(o.cust);
            var pool = new List<CustomerDef>();
            foreach (var c in Customers.All) if (Customers.Visits(c, GM.Level) && !used.Contains(c.id)) pool.Add(c);
            if (pool.Count == 0) foreach (var c in Customers.All) if (Customers.Visits(c, GM.Level)) pool.Add(c);
            var cust = pool[Random.Range(0, pool.Count)];
            // at night the Countess drops in more often than the others
            var countess = pool.Find(c => c.id == Customers.NightOwl);
            if (countess != null && Random.value < 0.3f) cust = countess;

            var order = new OrderSave
            {
                cust = cust.id,
                ghost = cust.name,
                tint = 0,
                line = Random.Range(0, ThankLines.Length)
            };
            // the Countess always wants a potion and a fine ingredient (and pays for it, see Reward)
            int unlocked = Recipes.UnlockedCount(GM.TasksDone);
            if (cust.id == Customers.NightOwl)
            {
                if (unlocked > 0 && GM.PotLit)
                {
                    var open = new List<int>();
                    foreach (var r in Recipes.All) if (Recipes.Unlocked(r, GM.TasksDone)) open.Add(r.id);
                    order.reqs.Add(new ReqSave { chain = Chains.Iksir, level = open[Random.Range(0, open.Count)] });
                }
                order.reqs.Add(new ReqSave { chain = Chains.RandomIngredient(), level = Random.Range(4, served >= 24 ? 7 : 6) });
                return order;
            }
            // sometimes a ghost wants a potion instead (only recipes the player has unlocked)
            if (served >= 4 && unlocked > 0 && GM.PotLit && Random.value < 0.25f)
            {
                var open = new List<int>();
                foreach (var r in Recipes.All) if (Recipes.Unlocked(r, GM.TasksDone)) open.Add(r.id);
                order.reqs.Add(new ReqSave { chain = Chains.Iksir, level = open[Random.Range(0, open.Count)] });
                return order;
            }
            for (int i = 0; i < count; i++)
                order.reqs.Add(new ReqSave { chain = Chains.RandomIngredient(), level = Random.Range(minLvl, maxLvl + 1) });
            // with the Kara Kazan on the table some customers want a magic ingredient (and pay extra for it)
            if (Recipes.MagicOpen && !big && Random.value < Generators.MagicOrderChance)
                order.reqs[0] = new ReqSave { chain = Chains.Sihir, level = Random.Range(1, Mathf.Min(maxLvl, 4) + 1) };
            // an ordinary order is never too much work (so never two of level 5 either)
            while (!big && UnitsOf(order) > Economy.NormalUnits)
                foreach (var q in order.reqs)
                    q.level = q.chain == Chains.Sihir ? Random.Range(1, Mathf.Min(maxLvl, 4) + 1) : Random.Range(minLvl, maxLvl + 1);
            return order;
        }

        static int UnitsOf(OrderSave o)
        {
            int n = 0;
            foreach (var q in o.reqs) n += Economy.Units(q.level);
            return n;
        }

        /// <summary>More work than an ordinary order: Kara Pati is very glad about it.</summary>
        static bool Hard(OrderSave o)
        {
            int n = 0;
            foreach (var q in o.reqs) if (!Chains.IsPotion(q.chain)) n += Economy.Units(q.level);
            return n > Economy.NormalUnits;
        }

        /// <summary>A chain some customer still waits for (also for its potion), or null.</summary>
        public string RandomWantedChain()
        {
            var list = new List<string>();
            void Add(string c) { if (Chains.IsIngredient(c) && c != Chains.Sihir && !list.Contains(c)) list.Add(c); }
            for (int i = 0; i < SlotCount; i++)
            {
                if (orders[i] == null || ready[i]) continue;
                foreach (var q in orders[i].reqs)
                {
                    var r = Chains.IsPotion(q.chain) ? Recipes.Get(q.level) : null;
                    if (r == null) Add(q.chain); else { Add(r.aChain); Add(r.bChain); }
                }
            }
            return list.Count > 0 ? list[Random.Range(0, list.Count)] : null;
        }

        /// <summary>The first three customers of a new game: always the same wishes, for what lies ready and for the first taps.</summary>
        OrderSave FirstOrder(int n)
        {
            GM.SetStat("first_orders", n + 1);
            var c = Customers.All[n];   // the first three visit from level 1
            var want = FirstSteps.Orders[n];
            var o = new OrderSave { cust = c.id, ghost = c.name, tint = 0, line = n };
            o.reqs.Add(new ReqSave { chain = want.chain, level = want.level });
            return o;
        }

        /// <summary>The chains customers are waiting for, those whose order is not on the table yet first.</summary>
        public List<string> WantedChains()
        {
            var list = new List<string>();
            for (int pass = 0; pass < 2; pass++)
                for (int i = 0; i < SlotCount; i++)
                {
                    if (orders[i] == null || ready[i] != (pass == 1)) continue;
                    foreach (var q in orders[i].reqs) if (Chains.IsIngredient(q.chain) && q.chain != Chains.Sihir && !list.Contains(q.chain)) list.Add(q.chain);
                }
            return list;
        }

        static readonly TrList ThankLines = new TrList
        (
            L.N("Tam aradığım şey! Teşekkürler!"),
            L.N("Bu dükkânı çok seviyorum."),
            L.N("Kara Pati'ye selamlar!"),
            L.N("Harika, yine geleceğim!"),
            L.N("Mis gibi kokuyor. Sağ ol!"),
            L.N("Bunu bulmak ne zordu, iyi ki varsın.")
        );

        /// <summary>Friendship points for an order: one per item, a potion counts double.</summary>
        static int FriendPointsOf(OrderSave o)
        {
            int n = 0;
            foreach (var q in o.reqs) n += Chains.IsPotion(q.chain) ? 2 : 1;
            return n;
        }

        static bool IsBestFriend(OrderSave o)
        {
            var c = o != null ? Customers.Get(o.cust) : null;
            return c != null && GameManager.I != null && GameManager.I.IsBestFriend(c);
        }

        static int Reward(OrderSave o)
        {
            int r = 0;
            foreach (var q in o.reqs)
            {
                if (Chains.IsPotion(q.chain)) { var rc = Recipes.Get(q.level); r += rc != null ? rc.Gold : 10; }
                else if (q.chain == Chains.Sihir) r += Chains.Value(q.level) * 3 / 2;   // magic pays half as much again
                else r += Chains.Value(q.level);
            }
            // a well-fed Kara Pati charms the customers
            var gm = GameManager.I;
            if (gm != null && gm.CatHappy) r = Mathf.RoundToInt(r * (1f + Tower.HappyBonus));
            if (o.reqs.Count > 1) r += 5;
            if (o.cust == Customers.NightOwl) r = Mathf.RoundToInt(r * 1.5f);   // the Countess pays half as much again
            return r + o.luck;
        }

        /// <summary>The first customer in the queue who stands at the counter and has not been brought luck yet, or -1.</summary>
        int Lucky()
        {
            for (int i = 0; i < SlotCount; i++)
                if (orders[i] != null && cards[i].pose == Pose.Idle && !cards[i].served) return orders[i].luck == 0 ? i : -1;
            return -1;
        }

        public RectTransform FirstGuest() { int i = Lucky(); return i < 0 ? null : cards[i].ghost.rectTransform; }

        /// <summary>The calico kitten sits down by the first customer: this order pays a little more.</summary>
        public bool BringLuck()
        {
            int i = Lucky();
            if (i < 0) return false;
            orders[i].luck = Economy.HabitLuck;
            ShowPay(i);
            Tween.Punch(cards[i].ghost.rectTransform, 0.12f, 0.3f);
            Tween.Punch(cards[i].coin.rectTransform, 0.3f, 0.4f);
            return true;
        }

        // harder ingredients pay more stamps, so later chapters don't turn into a grind
        static int StampReward(OrderSave o)
        {
            int r = 0;
            foreach (var q in o.reqs) r += Chains.IsPotion(q.chain) ? Economy.PotionSeals(Recipes.Get(q.level)) : Economy.Seals(q.level) + (q.chain == Chains.Sihir ? Economy.MagicExtra : 0);
            if (IsBestFriend(o)) r += Economy.BestFriendExtra;
            if (o.cust == Customers.NightOwl) r += Economy.CountessExtra;
            return r;
        }

        /// <summary>Closes the gaps in the queue and lets new customers walk in from the right for the empty places.</summary>
        public void FillEmpty()
        {
            if (flowing) return;   // the queue coroutine refills it when it is done
            Compact();
        }

        /// <summary>Waiting customers move up to the left (each card starts where it stood and walks to its new place),
        /// then the empty places at the end get new customers who start beyond the right edge.</summary>
        void Compact()
        {
            var from = new List<int>();
            for (int j = 0; j < SlotCount; j++) if (orders[j] != null) from.Add(j);
            var moved = new OrderSave[SlotCount];
            for (int k = 0; k < from.Count; k++) moved[k] = orders[from[k]];
            for (int j = 0; j < SlotCount; j++) orders[j] = moved[j];
            for (int j = from.Count; j < SlotCount; j++) orders[j] = Generate();   // one by one: Generate skips who is already waiting

            // the first newcomer starts just past the right edge of the screen, the next one behind it
            float edge = Mathf.Max(BaseX(SlotCount - 1) + 420f, (area ? area.rect.width * 0.5f : 540f) + 200f);
            for (int j = 0; j < SlotCount; j++)
            {
                var card = cards[j];
                float startX = j < from.Count ? BaseX(from[j]) + cards[from[j]].offset : edge + (j - from.Count) * Spacing;
                card.served = false;
                card.Alpha = 1f;
                ShowCard(j);
                card.offset = startX - BaseX(j);
                SetPose(j, card.offset > 0.5f ? Pose.Walk : Pose.Idle);
                if (card.pose == Pose.Walk) card.deskGroup.alpha = 0f;   // someone else's panel now
                if (card.pose == Pose.Idle) card.offset = 0f;
                card.root.anchoredPosition = card.back.anchoredPosition = new Vector2(BaseX(j) + card.offset, 0f);   // at once: they stood at their new places for one picture
            }
            Refresh();
            if (from.Count == SlotCount) return;
            KaraPati.Arriving();
            GM.MarkDirty();
        }

        void ShowCard(int i)
        {
            var card = cards[i];
            var o = orders[i];
            bool has = o != null;
            card.custId = null;
            card.stranger = card.fullLook = false;
            card.ghost.gameObject.SetActive(has);
            card.bubble.gameObject.SetActive(has);
            card.glow.gameObject.SetActive(false);
            if (has) card.bubble.sizeDelta = new Vector2(ReqStep * Mathf.Min(o.reqs.Count, MaxReqs) + 26f, BubbleH);
            for (int k = 0; k < MaxReqs; k++)
            {
                bool on = has && k < o.reqs.Count;
                card.tiles[k].gameObject.SetActive(on);
                if (!on) continue;
                var q = o.reqs[k];
                card.icons[k].sprite = ProcArt.Item(q.chain, q.level);
                // a thumb's room: up and down, and outward (between two things the middle is the border)
                bool alone = o.reqs.Count == 1;
                card.tileImgs[k].raycastPadding = new Vector4(alone ? -20f : k == 0 ? -38f : 0f, -18f, alone ? -20f : k > 0 ? -38f : 0f, -18f);
                card.tiles[k].anchoredPosition = new Vector2((k - (Mathf.Min(o.reqs.Count, MaxReqs) - 1) * 0.5f) * ReqStep, 0f);
            }
            if (has)
            {
                var c = Customers.Get(o.cust);
                int st = c != null ? GM.FriendStage(c) : 0;
                bool best = c != null && st >= c.MaxStage;
                if (c == null) card.ghost.sprite = ProcArt.Ghost(o.tint);
                else if (st == 0) card.ghost.sprite = ProcArt.CustomerSilhouette(c.id);
                else card.ghost.sprite = ProcArt.Customer(c.id, st >= c.FullLookStage);
                card.still = card.ghost.sprite;
                card.custId = c?.id;
                card.stranger = c != null && st == 0;
                card.fullLook = c != null && st >= c.FullLookStage;
                // the fog thins out stage by stage
                float fog = c == null ? 0f : st == 0 ? 0.6f : st == 1 ? 0.4f : st == 2 && c.MaxStage > 3 ? 0.25f : 0f;
                card.fog.gameObject.SetActive(fog > 0f);
                card.fog.color = new Color(1f, 1f, 1f, fog);
                card.ghost.color = Color.white;
                card.name.text = c == null ? o.ghost : st == 0 ? "???" : c.name;
                card.heartText.text = st.ToString();
                card.glow.gameObject.SetActive(best);
                ShowPay(i);
            }
        }

        public void Refresh()
        {
            if (GM == null || GM.Board == null) return;
            var needed = new HashSet<Vector2Int>();
            for (int i = 0; i < SlotCount; i++)
            {
                var o = orders[i];
                var card = cards[i];
                if (o == null) { ready[i] = false; ShowAction(i, false); continue; }
                var per = new List<bool>();
                var found = new List<Vector2Int>();
                ready[i] = GM.Board.TryCollect(o.reqs, found, per);
                foreach (var c in found) needed.Add(c);
                for (int k = 0; k < o.reqs.Count && k < MaxReqs; k++)
                {
                    card.checks[k].gameObject.SetActive(per[k]);
                    card.icons[k].color = Color.white;   // always clear to see; the green tick says it is on the table
                }
                card.give.interactable = ready[i];
                RefreshMake(i);
            }
            GM.Board.MarkNeeded(needed);
        }

        void Deliver(int i)
        {
            var o = orders[i];
            // only a customer standing at its place; not while the served ones are leaving
            if (o == null || fading || cards[i].pose != Pose.Idle) return;
            var cells = new List<Vector2Int>();
            if (!GM.Board.TryCollect(o.reqs, cells, null)) { Refresh(); return; }

            var card = cards[i];
            Vector3 target = card.ghost.rectTransform.position;   // into the customer's paws
            foreach (var c in cells) GM.Board.FlyAway(c, target);
            GM.Tut?.Notify("deliver");

            int reward = Reward(o), extra = GM.FiveBonus, seals = StampReward(o) + extra;
            Feel.Served(card.ghost.rectTransform, Hard(o), reward, seals);
            GM.AddGold(reward);
            GM.AddStamps(seals, true);
            if (extra > 0)
            {
                GM.CountFive();
                for (int k = 0; k < SlotCount; k++) if (k != i) ShowPay(k);
            }
            GM.AddPumpkins(o.reqs.Count + (o.reqs.Count > 1 ? 1 : 0));
            GM.RegisterServed();
            if (o.cust == Customers.NightOwl) GM.AddStat("kontes");
            var cust = Customers.Get(o.cust);
            string who = cust != null && GM.FriendStage(cust) == 0 ? "???" : o.ghost;
            // every third customer you know talks about the last repair instead
            string news = who == "???" || GM.Served % 3 != 0 ? null : Story.NewsFor(cust, GM.TasksDone);
            if (extra > 0 && GM.FirstTime("five_tip")) GM.Toast(L.F("Yeni: her günün ilk {0} siparişi +{1} Pati Mührü daha getirir!", Economy.FiveOrders, Economy.FiveSeals), UIKit.Orange, 5f);
            else if (extra > 0 && GM.FiveLeft == 0) GM.Toast(L.T("Günün ilk beşi tamam! Yarın ilk siparişler yine fazladan mühür getirir."), UIKit.Orange, 4f);
            else GM.Toast(who + ": \"" + (news ?? ThankLines[o.line % ThankLines.Length]) + "\"", UIKit.Cream, 4f);

            GM.OnOrderDelivered(Random.Range(0, Ghosts.Names.Length));   // the old ghost sticker set stays collectable
            if (cust != null) GM.AddFriendship(cust.id, FriendPointsOf(o));
            orders[i] = null;
            ready[i] = false;
            card.served = true;
            SetPose(i, Pose.Happy);
            if (Hard(o)) KaraPati.Cheer(); else KaraPati.Glad(i);
            card.give.interactable = false;
            card.bubble.gameObject.SetActive(false);   // it has what it wanted: only the happy customer is left
            if (!flowing) StartCoroutine(Queue());
            GM.OnBoardChanged();
        }

        bool AnyServed()
        {
            foreach (var c in cards) if (c.served) return true;
            return false;
        }

        /// <summary>Served customers hop, their cards fade, the rest of the queue walks up and newcomers walk in.
        /// Customers served meanwhile (while the others are still hopping or walking) leave in the next round.</summary>
        IEnumerator Queue()
        {
            flowing = true;
            while (AnyServed())
            {
                // everyone served finishes the happy hop (more can be served meanwhile, they join this round)
                while (true)
                {
                    bool hopping = false;
                    foreach (var c in cards) if (c.served && c.poseTime < HappyTime) hopping = true;
                    if (!hopping) break;
                    yield return null;
                }
                fading = true;
                for (float t = 0f; t < FadeTime; t += Time.deltaTime)
                {
                    foreach (var c in cards) if (c.served) c.Alpha = 1f - t / FadeTime;
                    yield return null;
                }
                fading = false;
                Compact();
                // let them all reach their places before anyone else leaves
                while (true)
                {
                    bool walking = false;
                    foreach (var c in cards) if (c.pose == Pose.Walk) walking = true;
                    if (!walking) break;
                    yield return null;
                }
            }
            flowing = false;
        }

        /// <summary>Test helper: the first customer asks for a potion (the first recipe) instead.</summary>
        public void DebugPotionOrder()
        {
            if (orders[0] == null) return;
            orders[0].reqs.Clear();
            orders[0].reqs.Add(new ReqSave { chain = Chains.Iksir, level = 1 });
            ShowCard(0);
            Refresh();
            RefreshMake(0);
        }

        /// <summary>Test helper: friendship points for the first customer waiting, then redraw the cards.</summary>
        public void DebugFriendship(int pts)
        {
            foreach (var o in orders)
                if (o != null && Customers.Get(o.cust) != null) { GM.AddFriendship(o.cust, pts); break; }
            for (int i = 0; i < SlotCount; i++) ShowCard(i);
        }

        // ------------------------------------------------------------ save
        public void WriteSave(List<OrderSave> list)
        {
            list.Clear();
            foreach (var o in orders) if (o != null) list.Add(o);
        }

        /// <summary>Stops the queue animation: every card at its place, nobody leaving.</summary>
        void ResetQueue()
        {
            StopAllCoroutines();
            flowing = fading = false;
            KaraPati.Forget();
            for (int i = 0; i < SlotCount; i++)
            {
                cards[i].served = false;
                cards[i].offset = 0f;
                SetPose(i, Pose.Idle);
                cards[i].root.anchoredPosition = cards[i].back.anchoredPosition = new Vector2(BaseX(i), 0f);
            }
        }

        public void ReadSave(List<OrderSave> list)
        {
            ResetQueue();
            for (int i = 0; i < SlotCount; i++)
            {
                orders[i] = (list != null && i < list.Count && list[i].reqs != null && list[i].reqs.Count > 0) ? list[i] : null;
                // orders from before the customers update: give them to a customer who visits now
                if (orders[i] != null && Customers.Get(orders[i].cust) == null)
                {
                    var c = Customers.ByName(orders[i].ghost);
                    if (c == null || c.unlockLevel > GM.Level) c = Customers.All[i % 3];
                    orders[i].cust = c.id;
                    orders[i].ghost = c.name;
                }
                cards[i].Alpha = 1f;
                ShowCard(i);
            }
            FillEmpty();
        }

        public void ClearAll()
        {
            ResetQueue();
            for (int i = 0; i < SlotCount; i++) { orders[i] = null; cards[i].Alpha = 1f; ShowCard(i); }
        }
    }
}
