using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// The hands-on part of the story tasks: "Yap" opens the task's action over the scene, and only when it is
    /// finished (or skipped) DoTask pays the seals. Everything an action moves in the scene is remembered and put
    /// back when it ends, so leaving half-way changes nothing.
    /// </summary>
    public partial class HomeScreen
    {
        CanvasGroup headerCg, tasksCg, bottomCg;
        readonly List<GameObject> roundButtons = new List<GameObject>();
        TaskAction action;
        /// <summary>A hands-on task is open.</summary>
        public bool Working => action;
        RectTransform actionLayer;
        bool doneByHand;
        System.Action leave;   // what a stage has to tidy up when its action ends
        float fireGrow;   // 0 to 1: the fire under the shop cauldron while it is being lit

        // the scene before the action
        struct Was { public RectTransform rt; public Image img; public bool on; public Vector2 pos, size; public Vector3 turn, scale; public Color color; public Sprite sprite; public Image.Type type; }
        readonly List<Was> was = new List<Was>();

        RectTransform Keep(Component c)
        {
            var rt = (RectTransform)c.transform;
            var img = c.GetComponent<Image>();
            was.Add(new Was
            {
                rt = rt, img = img, on = c.gameObject.activeSelf, pos = rt.anchoredPosition, size = rt.sizeDelta, turn = rt.localEulerAngles, scale = rt.localScale,
                color = img ? img.color : Color.white, sprite = img ? img.sprite : null, type = img ? img.type : Image.Type.Simple
            });
            return rt;
        }

        void PutBack()
        {
            for (int i = was.Count - 1; i >= 0; i--)
            {
                var w = was[i];
                if (!w.rt) continue;
                Tween.Stop(Tween.Key(w.rt, "m"));
                Tween.Stop(Tween.Key(w.rt, "r"));
                Tween.Stop(Tween.Key(w.rt, "s"));
                w.rt.anchoredPosition = w.pos;
                w.rt.sizeDelta = w.size;
                w.rt.localEulerAngles = w.turn;
                w.rt.localScale = w.scale;
                if (w.img) { w.img.sprite = w.sprite; w.img.color = w.color; w.img.type = w.type; }
                w.rt.gameObject.SetActive(w.on);
            }
            was.Clear();
        }

        /// <summary>"Yap" was pressed: hands-on tasks open their action, the others are done at once.</summary>
        public void BeginTask(int idx)
        {
            if (action) return;
            var task = idx == GM.TasksDone && idx < Story.TotalTasks ? Story.TaskAt(idx) : null;
            // without the drawn pictures there is nothing to work on: the button alone does it
            bool drawn = view == 0 ? shopArt : extra[view] != null && task != null && extra[view].drawn && extra[view].targets.ContainsKey(task.id);
            var def = task != null && task.kind != TaskKind.Tap && drawn ? TaskActions.Get(task.id) : null;
            if (def == null || GM.Stamps < task.cost) { GM.DoTask(idx); return; }   // DoTask also says how many seals are missing
            if (GM.StoryTalking) return;   // let the last task finish speaking

            settings.gameObject.SetActive(false);
            foreach (var b in roundButtons) b.SetActive(false);
            clueLayers[view].gameObject.SetActive(false);
            headerCg.alpha = bottomCg.alpha = 0.35f;
            tasksCg.alpha = 0f;
            headerCg.blocksRaycasts = bottomCg.blocksRaycasts = tasksCg.blocksRaycasts = false;
            eyeUntil = 0f;

            actionLayer = UIKit.Fill(GM.Root, "TaskAction");
            actionLayer.SetSiblingIndex(GM.ToastIndex);   // messages stay on top
            var block = UIKit.ImgArt("Block", actionLayer, null, Color.clear);   // nothing behind answers to a touch
            block.rectTransform.sizeDelta = new Vector2(4000f, 6000f);
            block.raycastTarget = true;

            // the same card as the scene below
            var area = UIKit.Section(actionLayer, "Area", 272f, 940f);
            var clip = UIKit.ImgArt("Clip", area, ProcArt.Rounded, Color.white, true);
            clip.pixelsPerUnitMultiplier = 0.5f;
            clip.rectTransform.At(Vector2.zero, new Vector2(1004f, 924f));
            clip.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var play = UIKit.ImgArt("Play", clip.transform, null, Color.clear);
            play.rectTransform.sizeDelta = new Vector2(1020f, 940f);
            play.raycastTarget = true;
            var frame = UIKit.ImgArt("Frame", area, ProcArt.FrameInk, Color.white, true);
            frame.pixelsPerUnitMultiplier = 0.5f;
            frame.rectTransform.At(Vector2.zero, new Vector2(1020f, 940f));

            // the panel takes the place of the task list
            var section = UIKit.Section(actionLayer, "Panel", 1228f, 515f);
            var panel = UIKit.Img("Bg", section, ProcArt.Rounded, UIKit.Panel, true);
            UIKit.Stretch(panel.rectTransform, 30f, 30f);
            var title = UIKit.Txt("Title", panel.transform, task.title, 36, UIKit.Orange, TextAnchor.MiddleCenter);
            title.fontStyle = FontStyle.Bold;
            title.rectTransform.Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f)).At(new Vector2(0f, -16f), new Vector2(940f, 52f));
            bool find = task.kind == TaskKind.Find || task.kind == TaskKind.Melody;   // both show something in a row under the sentence
            float headSize = find ? 104f : 170f, y = find ? -72f : -130f;
            var head = UIKit.Img("Head", panel.transform, ProcArt.KaraPatiHead, Color.white);
            head.rectTransform.Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(find ? 44f : 60f, y), new Vector2(headSize, headSize));
            var says = UIKit.Txt("Says", panel.transform, def.hint, find ? 32 : 38, UIKit.Cream, TextAnchor.MiddleLeft);
            says.rectTransform.Anchor(new Vector2(0f, 1f), new Vector2(0f, 1f)).At(new Vector2(find ? 170f : 260f, y), new Vector2(find ? 800f : 700f, headSize));
            var slots = UIKit.Rect("Slots", panel.transform);
            slots.Anchor(new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f)).At(new Vector2(0f, -278f), new Vector2(960f, 180f));
            var back = UIKit.Btn("Back", panel.transform, L.T("Vazgeç"), UIKit.Disabled, () => EndAction(idx, false), 34);
            ((RectTransform)back.transform).Anchor(new Vector2(0f, 0f), new Vector2(0f, 0f)).At(new Vector2(30f, 24f), new Vector2(260f, 96f));
            var skip = UIKit.Btn("Skip", panel.transform, L.T("Atla"), UIKit.Disabled, () => EndAction(idx, true), 34);
            ((RectTransform)skip.transform).Anchor(new Vector2(1f, 0f), new Vector2(1f, 0f)).At(new Vector2(-30f, 24f), new Vector2(260f, 96f));
            Tween.Pop(panel.transform, 0.25f);

            var over = UIKit.Rect("Over", area).At(Vector2.zero, new Vector2(1020f, 940f));
            area.SetAsLastSibling();   // things may fly from the scene down into the panel

            var stage = new ActionStage { play = play.rectTransform, over = over, slots = slots, says = says };
            action = TaskAction.Create(task.kind, actionLayer.gameObject);
            Keep(dims[view]);
            var dust = dims[view].color;
            dims[view].color = new Color(dust.r, dust.g, dust.b, dust.a * 0.35f);   // more light to work by
            if (view == 0) SetStage(task.id, stage); else SetDrawnStage(task.id, def, stage);
            action.Begin(def, stage, !GM.Seen(HowTo(task)), () => EndAction(idx, true));
            Sfx.Play("page");
        }

        static string HowTo(StoryTask t) => "act_" + t.kind + (t.id == "yatak" ? "_pet" : "");

        /// <summary>Finished, skipped (pay) or left (nothing happened).</summary>
        void EndAction(int idx, bool pay)
        {
            if (!action) return;
            bool finished = action.Ended;
            pay |= finished;   // already finished by hand: leaving during the last beat still counts
            action = null;
            leave?.Invoke();
            leave = null;
            fireGrow = 0f;
            actionLayer.gameObject.SetActive(false);
            Destroy(actionLayer.gameObject);
            PutBack();
            foreach (var b in roundButtons) b.SetActive(titleCards == 0);
            foreach (var c in clueLayers) c.gameObject.SetActive(true);
            headerCg.alpha = bottomCg.alpha = tasksCg.alpha = 1f;
            headerCg.blocksRaycasts = bottomCg.blocksRaycasts = tasksCg.blocksRaycasts = true;
            if (pay)
            {
                var task = Story.TaskAt(idx);
                GM.FirstTime(HowTo(task));
                doneByHand = true;
                if (extra[view] != null) extra[view].byHand = finished;
                GM.DoTask(idx);   // checks again, pays once, saves
                if (extra[view] != null) extra[view].byHand = false;
                doneByHand = false;
                if (task.id == "yatak" && GM.TasksDone > idx) CatSleep(); else CatSit(2f);
                if (GM.TasksDone > idx) return;
            }
            else CatSit(2f);
            Refresh(false);
        }

        /// <summary>Kara Pati waits at a place where she is not in the way.</summary>
        void ParkCat(float x)
        {
            catX = x;
            catFace = x <= 0f ? 1 : -1;
            CatSit(2f);
            karaPati.rectTransform.localScale = Vector3.one;
            karaPati.rectTransform.localEulerAngles = new Vector3(0f, catFace > 0 ? 0f : 180f, 0f);
        }

        // ------------------------------------------------------------------ chapter 1
        void SetStage(string id, ActionStage s)
        {
            switch (id)
            {
                case "ag": StageWebs(s); break;
                case "pencere": StageWindow(s); break;
                case "raf": StageShelves(s); break;
                case "kazan": StageFire(s); break;
                case "hali": StageRug(s); break;
                case "fener": StageLanterns(s); break;
                case "tezgah": StageDrawer(s); break;
                case "yatak": StageBed(s); break;
            }
        }

        void StageWebs(ActionStage s)
        {
            ParkCat(-250f);
            RectTransform[] web = { Keep(webs.transform.GetChild(0)), Keep(webs.transform.GetChild(1)) };   // right, left
            s.outro = 0.7f;
            s.onStep = (i, n) =>
            {
                var rt = web[i];
                var img = rt.GetComponent<Image>();
                float side = i == 0 ? -1f : 1f;
                Vector2 a = rt.anchoredPosition;
                float r = Mathf.DeltaAngle(0f, rt.localEulerAngles.z);
                if (n == 1)   // one thread lets go: it sags and swings
                    Tween.Run(0.6f, t =>
                    {
                        if (!rt) return;
                        rt.anchoredPosition = a + new Vector2(side * 14f, -34f) * Tween.OutCubic(t);
                        rt.localEulerAngles = new Vector3(0f, 0f, side * (12f * t + Mathf.Sin(t * Mathf.PI * 4f) * 9f * (1f - t)));
                    }, null, Tween.Key(rt, "m"));
                else
                {
                    Sfx.Play("whoosh", 1.2f, 0.6f);
                    Tween.Run(0.65f, t =>
                    {
                        if (!rt) return;
                        rt.anchoredPosition = a + new Vector2(side * 60f * t, -560f * t * t);
                        rt.localEulerAngles = new Vector3(0f, 0f, r + side * 70f * t);
                        img.color = new Color(1f, 1f, 1f, 1f - t * t);
                    }, null, Tween.Key(rt, "m"));
                }
            };
            s.onDone = () => Tween.Run(0.3f, t => { }, () =>
            {
                // hapşu!
                if (!action) return;
                Tween.Punch(karaPati.transform, 0.22f, 0.3f);
                Sfx.Play("hiss", 1.5f, 0.4f);
                FX.Burst(s.play, new Vector2(catX + 60f, CatFloorY + 20f), new Color(1f, 0.96f, 0.88f), 8);
            });
        }

        void StageWindow(ActionStage s)
        {
            ParkCat(-250f);
            Keep(dirt.transform);
            s.cover = dirt.GetComponent<Image>();
            s.outro = 0.9f;
            s.onDone = () =>
            {
                // moonlight falls in
                var light = Part("Moonlight", s.play, ProcArt.GlowSprite, Color.clear, new Vector2(-255f, 170f), new Vector2(620f, 620f));
                Tween.Run(0.9f, t => { if (light) light.color = new Color(0.75f, 0.85f, 1f, Mathf.Sin(t * Mathf.PI) * 0.4f); });
                Tween.Punch(karaPati.transform, 0.1f, 0.3f);
            };
        }

        void StageShelves(ActionStage s)
        {
            ParkCat(-405f);
            s.pieces = new Image[2];
            Image[] planks = { plankTop, plankBottom };
            for (int i = 0; i < 2; i++)
            {
                // the loose shelves come off the wall as the work starts
                var from = Keep(planks[i]);
                s.pieces[i] = Part("Shelf", s.play, planks[i].sprite, Color.white, from.anchoredPosition, from.sizeDelta);
                s.pieces[i].rectTransform.localEulerAngles = from.localEulerAngles;
                planks[i].gameObject.SetActive(false);
            }
            s.outro = 1.1f;
            s.onDone = () =>
            {
                // the bottles hop onto the shelves, one after another
                for (int i = 0; i < bottles.transform.childCount; i++)
                {
                    var b = Keep(bottles.transform.GetChild(i));
                    var img = UIKit.ImgArt("Bottle", s.play, b.GetComponent<Image>().sprite, Color.white);
                    img.rectTransform.At(b.anchoredPosition, b.sizeDelta);
                    img.rectTransform.localScale = Vector3.zero;
                    int n = i;
                    Tween.Run(0.15f + i * 0.08f, t => { }, () => { if (!img) return; Tween.Pop(img.transform, 0.3f); Sfx.Play("pop", 1f + n * 0.06f, 0.6f); });
                }
                // and a crumpled note slips out from behind
                var note = Part("Note", s.play, ProcArt.ClueIcon("c1_not"), Color.clear, new Vector2(330f, 100f), new Vector2(80f, 80f));
                note.transform.SetAsFirstSibling();
                Tween.Run(1f, t =>
                {
                    if (!note) return;
                    float k = Mathf.Clamp01((t - 0.35f) / 0.65f);
                    note.color = new Color(1f, 1f, 1f, k > 0f ? 1f : 0f);
                    note.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(330f, 410f, k) + Mathf.Sin(k * 9f) * 16f, Mathf.Lerp(100f, -396f, k * k));
                    note.rectTransform.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(k * 9f) * 18f);
                });
            };
        }

        void StageFire(ActionStage s)
        {
            ParkCat(-385f);
            s.knob = firePics[0];
            s.onProgress = k => fireGrow = Mathf.Lerp(0.15f, 1f, k);
            s.outro = 0.45f;
        }

        void StageRug(ActionStage s)
        {
            ParkCat(-405f);
            Keep(rug.transform);
            var cloth = rug.transform.GetChild(0).GetComponent<Image>();
            var rt = Keep(cloth);
            rug.SetActive(true);
            cloth.type = Image.Type.Filled;
            cloth.fillMethod = Image.FillMethod.Horizontal;
            cloth.fillOrigin = (int)Image.OriginHorizontal.Left;
            cloth.fillAmount = 0f;
            // the rolled-up rest, its end towards the player
            var roll = Part("Roll", rug.transform, ProcArt.Room("shop_rug_roll") ?? cloth.sprite, Color.white, Vector2.zero, Vector2.one);
            roll.preserveAspect = false;
            roll.rectTransform.localEulerAngles = new Vector3(0f, 0f, 90f);
            float shown = 0f, w = rt.sizeDelta.x, h = rt.sizeDelta.y;
            void Lay(float k)
            {
                if (!cloth || !roll) return;
                cloth.fillAmount = k;
                float x = (k - 0.5f) * 2f;
                roll.rectTransform.At(rt.anchoredPosition + new Vector2(x * w * 0.5f, 6f),
                    new Vector2(Mathf.Max(170f, h * Mathf.Sqrt(Mathf.Max(0f, 1f - x * x)) + 20f), Mathf.Lerp(92f, 44f, k)));
            }
            Lay(0f);
            s.onProgress = k => { float a = shown; shown = k; Tween.Run(0.12f, t => { if (action) Lay(Mathf.Lerp(a, k, t)); }, null, "rug_lay"); };
            s.outro = 0.5f;
            var made = roll.gameObject;
            s.onDone = () => { Tween.Run(0.15f, t => { }, () => { if (made) Destroy(made); }); };
            leave = () => { Tween.Stop("rug_lay"); if (made) Destroy(made); };
        }

        void StageLanterns(ActionStage s)
        {
            ParkCat(-250f);
            Image[] lamp = { lanternA, lanternB }, glow = { glowA, glowB };
            for (int i = 0; i < 2; i++) { Keep(lamp[i]); Keep(glow[i]); }
            s.outro = 0.8f;
            s.onStep = (i, n) =>
            {
                lamp[i].sprite = ProcArt.Lantern(true);
                glow[i].gameObject.SetActive(true);
                var rt = lamp[i].rectTransform;
                var g = glow[i].rectTransform;
                Tween.Run(0.7f, t => { if (rt) rt.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * Mathf.PI * 4f) * 9f * (1f - t)); }, null, Tween.Key(rt, "r"));
                Tween.Run(0.45f, t => { if (g) g.localScale = Vector3.one * Mathf.LerpUnclamped(0.2f, 1f, Tween.OutBack(t)); }, null, Tween.Key(g, "s"));
            };
        }

        void StageDrawer(ActionStage s)
        {
            ParkCat(-250f);
            var top = Keep(counterTop);
            Keep(counterBody);
            var find = (FindAction)action;
            s.outro = 1.6f;
            s.onDone = () => Tween.Run(0.65f, t => { }, () =>
            {
                // the drawer slides in, and the board on top drops flat again
                if (action != find) return;
                find.Close();
                float a = Mathf.DeltaAngle(0f, top.localEulerAngles.z);
                Tween.Run(0.45f, t => { if (top) top.localEulerAngles = new Vector3(0f, 0f, Mathf.LerpUnclamped(a, 0f, Tween.OutBack(Mathf.Clamp01(t * 1.6f - 0.6f)))); }, () =>
                {
                    if (action != find) return;
                    counterBody.color = Color.white;
                    Sfx.Play("stamp", 0.8f);
                    FX.Burst(s.play, top.anchoredPosition, UIKit.Orange, 10);
                }, Tween.Key(top, "r"));
            });
        }

        void StageBed(ActionStage s)
        {
            Keep(bed.transform);
            var b = bed.transform.GetChild(0);
            var basket = Keep(b);
            var to = basket.anchoredPosition;
            ParkCat(-60f);
            catFace = -1;
            var cat = Keep(karaPati);
            Vector2 from = cat.anchoredPosition, seat = new Vector2(BedX, BedSleepY + 20f);
            bed.SetActive(true);
            // the bed drops in, she hops onto it
            Tween.Run(0.45f, t => { if (basket) basket.anchoredPosition = to + new Vector2(0f, 620f * (1f - t * t)); }, () =>
            {
                if (!action) return;
                Tween.Punch(basket, 0.12f, 0.3f);
                Sfx.Play("stamp", 0.7f, 0.6f);
                Tween.Run(0.45f, t =>
                {
                    if (!cat) return;
                    cat.anchoredPosition = Vector2.Lerp(from, seat, t) + new Vector2(0f, Mathf.Sin(t * Mathf.PI) * 110f);
                }, () => { if (action) Sfx.Play("paw"); }, Tween.Key(cat, "m"));
            }, Tween.Key(basket, "m"));
            int hearts = 0;
            s.onProgress = k =>
            {
                if (!cat) return;
                float lean = Mathf.Sin(Time.unscaledTime * 9f);   // she leans into the hand
                cat.localEulerAngles = new Vector3(0f, 0f, lean * 4f);
                cat.localScale = new Vector3(1f + 0.03f * k, 1f - 0.05f * k, 1f);
                if ((int)(k * 6f) <= hearts) return;
                hearts = (int)(k * 6f);
                Heart(s.play, seat + new Vector2(Random.Range(-60f, 60f), 90f));
            };
            s.outro = 1f;
            s.onDone = () =>
            {
                Tween.Stop(Tween.Key(cat, "m"));
                karaPati.sprite = ProcArt.SideCat(0, 5);
                cat.anchoredPosition = new Vector2(BedX, BedSleepY);
                cat.localEulerAngles = Vector3.zero;
                Tween.Punch(cat, 0.1f, 0.35f);
                Sfx.Play("meow", 0.8f, 0.6f);
                for (int i = 0; i < 3; i++) Heart(s.play, seat + new Vector2(-70f + i * 70f, 80f));
            };
        }

        public static void Heart(RectTransform layer, Vector2 at)
        {
            var img = UIKit.ImgArt("Heart", layer, ProcArt.Heart, Color.white);
            var rt = img.rectTransform;
            rt.At(at, new Vector2(54f, 54f));
            Tween.Run(1f, t =>
            {
                if (!rt) return;
                rt.anchoredPosition = at + new Vector2(Mathf.Sin(t * 6f) * 14f, t * 130f);
                rt.localScale = Vector3.one * Mathf.Min(1f, t * 5f);
                img.color = new Color(1f, 1f, 1f, Mathf.Clamp01((1f - t) * 3f));
            }, () => { if (rt) Destroy(rt.gameObject); });
        }
    }
}
