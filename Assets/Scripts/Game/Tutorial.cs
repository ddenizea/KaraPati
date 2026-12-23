using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// First-time guide on the merge table. A bouncing paw points at what to do next:
    /// 1) tap the cauldron to make ingredients, 2) merge two equal items, 3) deliver an order, 4) try the alchemy pot.
    /// Each step advances when the player actually does it, also when it was done before its turn. Can be skipped at any
    /// time. A new game merges and delivers first (its table is laid out for that), and the pot waits until the fire is lit.
    /// </summary>
    public class Tutorial : MonoBehaviour
    {
        public const int Done = 99;
        const int LastStep = 4;
        static readonly string[] order = { "spawn", "merge", "deliver", "pot" }, newOrder = { "merge", "deliver", "spawn", "pot" };

        public int Step { get; set; }
        public bool Active => Step > 0 && Step < Done && !(Kind == "pot" && !GM.PotLit);
        /// <summary>The basics are being taught (or are about to be): nothing else talks and no kitten comes. The pot lesson bothers nobody.</summary>
        public bool Teaching => Step == 0 && GM.Ftue || Active && Kind != "pot";
        string Kind => Step >= 1 && Step <= LastStep ? (GM.Ftue ? newOrder : order)[Step - 1] : "";

        GameManager GM => GameManager.I;
        RectTransform layer, paw, ring, bubble;
        Image pawImg, ringImg;
        Text text, stepText;
        float t;
        const float BubbleH = 134f;   // fits in one row of the table

        public void Build(RectTransform root)
        {
            layer = UIKit.Rect("Tutorial", root);
            UIKit.Stretch(layer);

            ringImg = MakeFrame(layer);
            ring = ringImg.rectTransform;
            pawImg = MakePaw(layer);
            paw = pawImg.rectTransform;

            var bg = UIKit.Img("Bubble", layer, ProcArt.Rounded, new Color(0.98f, 0.94f, 0.86f), true);
            bg.raycastTarget = false;
            bubble = bg.rectTransform;
            bubble.sizeDelta = new Vector2(960f, BubbleH);

            var head = UIKit.Img("Head", bubble, ProcArt.KaraPatiHead, Color.white);
            head.raycastTarget = false;
            head.rectTransform.Anchor(new Vector2(0f, 0.5f), new Vector2(0f, 0.5f)).At(new Vector2(12f, 0f), new Vector2(110f, 110f));

            text = UIKit.Txt("Text", bubble, "", 30, new Color(0.25f, 0.15f, 0.3f), TextAnchor.MiddleLeft, false);
            text.raycastTarget = false;
            UIKit.Stretch(text.rectTransform, 134f, 150f, 40f, 8f);
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 22;
            text.resizeTextMaxSize = 30;
            text.verticalOverflow = VerticalWrapMode.Truncate;

            stepText = UIKit.Txt("Step", bubble, "", 28, new Color(0.55f, 0.4f, 0.55f), TextAnchor.UpperLeft, false);
            stepText.raycastTarget = false;
            stepText.rectTransform.Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(134f, -8f), new Vector2(300f, 34f));
            stepText.rectTransform.pivot = new Vector2(0f, 1f);
            stepText.rectTransform.anchoredPosition = new Vector2(134f, -8f);

            var skip = UIKit.Btn("Skip", bubble, L.T("Geç"), new Color(0.75f, 0.6f, 0.7f), Skip, 30);
            ((RectTransform)skip.transform).Anchor(new Vector2(1f, 0.5f), new Vector2(1f, 0.5f)).At(new Vector2(-16f, 0f), new Vector2(120f, 92f));

            layer.gameObject.SetActive(false);
        }

        // the hint over Kara Pati on the counter
        const float Paw = 110f, CatPaw = 80f, CatPawUp = 115f;
        static readonly Vector2 CatFrame = new Vector2(128f, 132f);

        static readonly Color PawColor = new Color(1f, 0.92f, 0.75f);

        const float FrameGap = 4f, FrameMin = 112f;
        static readonly Color FrameEdge = new Color(0.24f, 0.12f, 0.06f, 1f);

        /// <summary>An empty frame, so that the thing inside stays clear to see.</summary>
        static Image MakeFrame(Transform layer)
        {
            var img = UIKit.Img("Ring", layer, ProcArt.Frame, UIKit.Orange, true);
            img.raycastTarget = false;
            // dark on both sides of the orange line: on the orange counter it would not be seen
            var edge = img.gameObject.AddComponent<Outline>();
            edge.effectColor = FrameEdge;
            edge.effectDistance = new Vector2(4f, 4f);
            return img;
        }

        /// <summary>The frame goes round the whole target, also when its middle is not its pivot.</summary>
        static void PutFrame(RectTransform frame, Transform layer, RectTransform on)
        {
            frame.anchoredPosition = layer.InverseTransformPoint(on.TransformPoint(on.rect.center));
            frame.sizeDelta = Vector2.Max(on.rect.size + new Vector2(FrameGap, FrameGap), new Vector2(FrameMin, FrameMin));
        }

        static Image MakePaw(Transform layer)
        {
            var img = UIKit.Img("Paw", layer, ProcArt.PawPrint, PawColor);
            img.raycastTarget = false;
            img.rectTransform.sizeDelta = new Vector2(Paw, Paw);
            img.rectTransform.localEulerAngles = new Vector3(0f, 0f, 25f);
            var shadow = img.gameObject.AddComponent<Outline>();
            shadow.effectColor = Theme.Outline;
            shadow.effectDistance = new Vector2(4f, -4f);
            return img;
        }

        /// <summary>The guide's paw and rings for one short hint without words (Kara Pati shows the next job).</summary>
        public class Pointer
        {
            readonly RectTransform layer;
            readonly Image paw, ringA, ringB;

            public Pointer(RectTransform root)
            {
                layer = UIKit.Fill(root, "Pointer");
                ringA = MakeFrame(layer);
                ringB = MakeFrame(layer);
                paw = MakePaw(layer);
                Hide();
            }

            /// <summary>The paw is placed by Move; a frame stands round each of the two things that are given.</summary>
            public void Show(bool withPaw, RectTransform a, RectTransform b)
            {
                layer.SetAsLastSibling();
                paw.enabled = withPaw;
                paw.color = Color.clear;   // until it is in its place
                Put(ringA, a);
                Put(ringB, b);
            }

            void Put(Image ring, RectTransform on)
            {
                ring.enabled = on;
                if (!on) return;
                ring.color = on.GetComponentInParent<OrderPanel>() ? UIKit.Cream : UIKit.Orange;   // orange wood behind it
                PutFrame(ring.rectTransform, layer, on);
            }

            public void Move(RectTransform from, RectTransform to, float k, Vector2 offset, float alpha)
            {
                paw.rectTransform.anchoredPosition = Vector2.Lerp(layer.InverseTransformPoint(from.position), layer.InverseTransformPoint(to.position), k) + offset;
                paw.color = new Color(PawColor.r, PawColor.g, PawColor.b, alpha);
            }

            public void Hide() => paw.enabled = ringA.enabled = ringB.enabled = false;
        }

        /// <summary>Called the first time the player opens the table.</summary>
        public void Begin()
        {
            if (Step != 0) return;
            Step = 1;
            GM.MarkDirty();
        }

        // ---------------------------------------------------------------- one-off cat hints
        // "Drag the new Master to its cushion", "drag the Mini Apprentice to its toy": a paw slides from the cat to its place.
        KittenAgent hintCat;
        bool hintTap;                    // no cat to drag: only "tap here"
        public bool HintSkipped { get; private set; }
        RectTransform hintTarget;
        string hintMsg;
        System.Func<bool> hintDone;

        public void CatHint(KittenAgent cat, RectTransform target, string msg, System.Func<bool> done)
        {
            hintCat = cat; hintTarget = target; hintMsg = msg; hintDone = done; hintTap = false;
            t = 0f;
        }

        public void TapHint(RectTransform target, string msg, System.Func<bool> done)
        {
            CatHint(null, target, msg, done);
            hintTap = true;
        }

        public bool HintActive
        {
            get
            {
                if (!hintTarget) return false;
                if ((!hintTap && (!hintCat || hintCat.IsGone)) || (hintDone != null && hintDone())) { hintTarget = null; return false; }
                return true;
            }
        }

        public void Notify(string e)
        {
            if (Step <= 0 || Step >= Done) return;
            GM.FirstTime("tut_" + (e == "recipes" ? "pot" : e));
            int was = Step;
            while (Step <= LastStep && GM.Seen("tut_" + Kind)) Step++;
            if (Step == was) return;
            if (GM.Ftue && was < LastStep && Step == LastStep) GM.Toast(L.T("Harika! Mühür kazandıkça dükkânı onarabilirsin."), UIKit.Orange, 4f);
            if (Step > LastStep)
            {
                Step = Done;
                GM.Toast(L.T("Harika! Artık dükkânı yönetmeye hazırsın. Bol iksirli günler!"), UIKit.Orange, 4.5f);
            }
            else if (paw) Tween.Pop(bubble, 0.3f);
            GM.MarkDirty();
        }

        void Skip()
        {
            if (HintActive) { hintTarget = null; HintSkipped = true; return; }   // closes only the cat hint
            Step = Done;
            GM.MarkDirty();
            GM.Toast(L.T("Rehber kapandı. İpuçları alttaki panelde."));
        }

        void LateUpdate()
        {
            if (!layer) return;
            bool hint = HintActive;
            bool show = (Active || hint) && GM != null && GM.OnBoard && !GM.ModalOpen && GM.Board != null && GM.Board.Ready;
            if (layer.gameObject.activeSelf != show)
            {
                layer.gameObject.SetActive(show);
                if (show) layer.SetAsLastSibling();
            }
            if (!show) return;
            t += Time.unscaledDeltaTime;

            RectTransform target = null, dragFrom = null;
            string msg = "";
            var B = GM.Board;
            if (hint) { dragFrom = hintTap ? null : hintCat.rt; target = hintTarget; msg = hintMsg; }
            else switch (Kind)
            {
                case "spawn":
                    if (B.FindFirst(d => d.chain == Chains.Kazan, out var k)) target = B.ViewRect(k);
                    msg = L.T("Bahçe Sepeti'ne dokun: kedi otu ve balık çıkar. Her dokunuş 1 enerji.");
                    break;
                case "merge":
                    if (B.FindPair(out var a, out var b)) { dragFrom = B.ViewRect(a); target = B.ViewRect(b); msg = L.T("Aynı iki malzemeyi üst üste sürükle, birleşsinler!"); }
                    else { if (B.FindFirst(d => d.chain == Chains.Kazan, out var k2)) target = B.ViewRect(k2); msg = L.T("Aynı iki malzeme lazım. Bahçe Sepeti'ne dokunmaya devam et."); }
                    break;
                case "deliver":
                    target = GM.Orders.ReadyGiveButton();
                    if (target) msg = L.T("Hayaletin istediği masada! 'Ver'e bas, altın ve Pati Mührü kazan.");
                    else { target = GM.Orders.FirstReqTile(); msg = L.T("Hayaletlerin istediklerini birleştirerek yap. Hazır olunca 'Ver' yeşil yanar."); }
                    break;
                case "pot":
                    if (B.FindFirst(d => Chains.IsStation(d.chain), out var p))
                    {
                        target = B.ViewRect(p);
                        var pot = B.Get(p);
                        if (B.FindPotIngredient(pot, out var src)) dragFrom = B.ViewRect(src);
                    }
                    msg = dragFrom ? L.T("Bu malzemeyi mor Simya Kazanı'na sürükle: iksir kaynar!")
                                   : L.T("Bu mor Simya Kazanı. Seçip 'Tarifler'e bak: iki malzeme = bir iksir!");
                    break;
            }
            stepText.text = hint || (GM.Ftue && Step == LastStep) ? L.T("İpucu") : L.F("Rehber {0}/{1}", Step, GM.Ftue ? LastStep - 1 : LastStep);
            text.text = msg;

            if (!target) { paw.gameObject.SetActive(false); ring.gameObject.SetActive(false); PlaceBubble(new Vector2(0f, 2000f)); return; }
            paw.gameObject.SetActive(true);
            ring.gameObject.SetActive(true);
            Vector2 tp = layer.InverseTransformPoint(target.position);
            PutFrame(ring, layer, target);
            var glow = ringImg.color;
            glow.a = 0.85f + Mathf.Sin(t * 5f) * 0.15f;
            ringImg.color = glow;
            bool overCat = hint && hintTap && target == GM.Orders.KaraPati.TouchArea;
            paw.sizeDelta = Vector2.one * (overCat ? CatPaw : Paw);
            if (overCat)
            {
                // from above: under her stand the second customer's name and heart
                ring.anchoredPosition = tp + new Vector2(0f, -1f);
                ring.sizeDelta = CatFrame;
                pawImg.color = PawColor;
                paw.localScale = Vector3.one;
                paw.localEulerAngles = new Vector3(0f, 0f, 180f);
                paw.anchoredPosition = tp + new Vector2(0f, CatPawUp + Mathf.Abs(Mathf.Sin(t * 4f)) * 10f * Motion.Sway);
                PlaceBubble(tp);
                return;
            }

            if (dragFrom)
            {
                // the paw slides from the source to the target, again and again
                Vector2 fp = layer.InverseTransformPoint(dragFrom.position);
                float cyc = Mathf.Repeat(t, 1.8f);
                float e = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((cyc - 0.3f) / 1.0f));
                paw.anchoredPosition = Vector2.Lerp(fp, tp, e) + new Vector2(30f, -40f);
                pawImg.color = new Color(1f, 0.92f, 0.75f, cyc > 1.5f ? Mathf.Lerp(1f, 0f, (cyc - 1.5f) / 0.3f) : 1f);
                paw.localScale = Vector3.one * (cyc < 0.3f ? 0.9f : 1f);
                paw.localEulerAngles = new Vector3(0f, 0f, 25f);
                PlaceBubble(tp, fp);
                return;
            }
            else
            {
                pawImg.color = new Color(1f, 0.92f, 0.75f);
                paw.anchoredPosition = tp + new Vector2(40f, -50f) + new Vector2(1f, -1f) * (Mathf.Abs(Mathf.Sin(t * 4f)) * 22f * Motion.Sway);
                paw.localScale = Vector3.one;
            }
            paw.localEulerAngles = new Vector3(0f, 0f, 25f);
            PlaceBubble(tp);
        }

        void PlaceBubble(Vector2 tp) => PlaceBubble(tp, tp);

        string placedFor;

        /// <summary>The bubble lies across one row of the table: never on the highlighted places or the pointing paw,
        /// if it can be avoided not between them either, and where it hides the fewest items. It stays there
        /// until the message changes or something it points at moves under it.</summary>
        void PlaceBubble(Vector2 a, Vector2 b)
        {
            if (placedFor == text.text && !Hides(bubble.anchoredPosition.y, a, b)) return;
            placedFor = text.text;
            float bestY = 0f, best = float.MaxValue;
            for (int r = 1; r < BoardController.Rows; r++)
            {
                float y = layer.InverseTransformPoint(GM.Board.CatsLayer.TransformPoint(BoardController.CellPos(0, r))).y;
                if (Hides(y, a, b)) continue;
                float score = 0f;
                for (int c = 0; c < BoardController.Cols; c++) if (GM.Board.Get(new Vector2Int(c, r)) != null) score += 1f;
                if (y < Mathf.Max(a.y, b.y) && y > Mathf.Min(a.y, b.y)) score += 3f;   // the paw slides over it
                score += Mathf.Min(Mathf.Abs(y - a.y), Mathf.Abs(y - b.y)) * 0.001f;    // rather close to what it talks about
                if (score < best) { best = score; bestY = y; }
            }
            bubble.anchoredPosition = new Vector2(0f, bestY);
        }

        static bool Hides(float y, Vector2 a, Vector2 b) => HidesPoint(y, a.y) || HidesPoint(y, b.y);
        static bool HidesPoint(float y, float p) => y - BubbleH * 0.5f < p + 72f && y + BubbleH * 0.5f > p - 125f;   // the paw hangs below the point
    }
}
