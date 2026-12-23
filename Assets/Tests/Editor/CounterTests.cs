using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    /// <summary>Kara Pati on the shop counter: what she shows, whom she never covers, when she sleeps and is glad.</summary>
    public class CounterTests : GameTest
    {
        static void CatSet(string field, object value) => typeof(CounterCat).GetField(field, F).SetValue(Cat, value);
        static RectTransform Body => (RectTransform)Cat.transform.Find("Picture");
        static Image Picture => Body.GetComponent<Image>();
        static bool PawShown => Find("Pointer") && Find("Pointer").Find("Paw").GetComponent<Image>().enabled;
        static ItemData Pot { get { GM.Board.FindFirst(d => Chains.IsStation(d.chain), out var c); return GM.Board.Get(c); } }
        static NextJob.Kind Job => NextJob.Find(GM).kind;
        static IEnumerator TapCat() => Finger.Tap(Finger.Middle(Cat.TouchArea));
        static RectTransform Part(int slot, string layer, string name) =>
            Cat.transform.parent.Find(layer + slot).GetComponentsInChildren<RectTransform>(true).First(t => t.name == name);

        static void Cook(int recipe, bool ready)
        {
            var pot = Pot;
            pot.mix = "";
            pot.brew = recipe;
            pot.brewUntil = recipe == 0 ? 0 : DateTime.UtcNow.Ticks + (ready ? -Minute : Minute);
            pot.readyNotified = true;
            GM.Board.RefreshView(BoardController.PotCell);
        }

        IEnumerator Table(params OrderSave[] orders)
        {
            ClearTable();
            Cook(0, false);
            for (int i = 0; i < 3; i++) PutOrder(i, i < orders.Length ? orders[i] : Order(i == 1 ? "kurbaga" : "sis", (Chains.Kristal, 5)));
            yield return Wait(0.3f);
        }

        /// <summary>Rides out the hint that is still being shown.</summary>
        static IEnumerator HintOver() => Wait(2f);

        [UnityTest, Timeout(300000)]
        public IEnumerator ShowsTheNextJob() => Play(JobBody());

        IEnumerator JobBody()
        {
            yield return StartOld("48");
            yield return GoToTable();
            NoKittens();
            SetEnergy(50);

            // everything at once: the ready order comes first, then the potion, then the merge an order needs
            yield return Table(Order("boo", (Chains.Ot, 4)), Order("kurbaga", (Chains.Mantar, 3)));
            Add(Chains.Ot, 4);
            Add(Chains.Ag, 3);
            Add(Chains.Ag, 3);
            Add(Chains.Mantar, 2);
            Add(Chains.Mantar, 2);
            Cook(1, true);
            GM.OnBoardChanged();
            yield return Wait(0.3f);
            Check(Job == NextJob.Kind.Give, "a ready order, but she shows " + Job);
            int things = Things(), energy = GM.Energy, gold = GM.Gold;
            var give = (RectTransform)Button(GM.Orders, "Give").transform;
            yield return TapCat();
            Check(Cat.Now == CounterCat.Mood.Point, "tapped and she is " + Cat.Now);
            float big = 1f;
            for (float t = 0f; t < 0.6f; t += Time.deltaTime) { big = Mathf.Max(big, give.localScale.x); yield return null; }
            Check(big > 1.1f, "\"Ver\" does not swell: " + big);
            Check(Things() == things && GM.Energy == energy && GM.Gold == gold && Orders[0] != null, "her hint changed something");
            yield return HintOver();
            Check(Cat.Now == CounterCat.Mood.Wait, "after the hint she is " + Cat.Now);

            GM.Board.Remove(GM.Board.Cells(d => d.chain == Chains.Ot)[0]);
            GM.OnBoardChanged();
            Check(Job == NextJob.Kind.Potion, "a potion is ready, but she shows " + Job);
            var pot = GM.Board.ViewRect(BoardController.PotCell);
            yield return TapCat();
            big = 1f;
            for (float t = 0f; t < 0.6f; t += Time.deltaTime) { big = Mathf.Max(big, pot.localScale.x); yield return null; }
            Check(big > 1.1f && !PawShown, "the pot does not swell: " + big);
            yield return HintOver();

            Cook(0, false);
            var job = NextJob.Find(GM);
            Check(job.kind == NextJob.Kind.Merge && GM.Board.Get(job.from).chain == Chains.Mantar && GM.Board.Get(job.to).chain == Chains.Mantar, "the merge for the order, but she shows " + job.kind);
            yield return TapCat();
            yield return Wait(0.5f);
            Check(PawShown, "no paw slides");
            yield return Finger.Down(Finger.Middle(GM.Board.ViewRect(job.from)));
            yield return Finger.Move(Finger.Middle(GM.Board.ViewRect(job.to)), 6);
            Check(!PawShown, "the paw is in the way while the player drags");
            yield return Finger.Up();
            // one merge in ten also gives a ghost bubble with the same thing in it: that one does not count
            var made = GM.Board.Get(job.to);
            Check(made != null && !made.bubble && made.chain == Chains.Mantar && made.level == 3 && GM.Board.Cells(d => d.chain == Chains.Mantar && !d.bubble).Count == 1, "the shown merge did not work");
            yield return HintOver();

            // what an order waits for (green tick) is never offered: not alone and not as one of two
            yield return Table(Order("boo", (Chains.Ag, 2), (Chains.Kristal, 5)));
            Add(Chains.Ag, 2);
            Add(Chains.Ag, 2);
            GM.OnBoardChanged();
            Check(Job == NextJob.Kind.Source, "a ticked thing would be merged away: " + Job);

            // a potion: first its ingredients, then into the pot; what lies ready for it is not merged away
            yield return Table(Order("boo", (Chains.Iksir, 1)));
            Add(Chains.Ot, 2);
            Add(Chains.Ot, 2);
            Add(Chains.Ot, 2);
            Add(Chains.Mantar, 1);
            Add(Chains.Mantar, 1);
            GM.OnBoardChanged();
            job = NextJob.Find(GM);
            Check(job.kind == NextJob.Kind.Merge && GM.Board.Get(job.from).chain == Chains.Mantar, "the potion's missing half: " + job.kind);
            foreach (var c in GM.Board.Cells(d => d.chain == Chains.Mantar).ToArray()) GM.Board.Remove(c);
            Check(Job == NextJob.Kind.Brew, "into the pot: " + Job);
            Cook(3, false);
            Check(Job == NextJob.Kind.MergeAny, "the pot is busy, two spare ones are left: " + Job);
            GM.Board.Remove(GM.Board.Cells(d => d.chain == Chains.Ot)[0]);
            Check(Job == NextJob.Kind.Source, "one is kept for the potion, one is left: " + Job);

            // nothing to merge: the basket or the pantry of what is missing; without energy only a kind word
            yield return Table();
            job = NextJob.Find(GM);
            Check(job.kind == NextJob.Kind.Source && GM.Board.Get(job.to).chain == Chains.Sandik, "crystal comes from the pantry: " + job.kind);
            SetEnergy(0);
            Check(Job == NextJob.Kind.Rest, "no energy: " + Job);
            yield return TapCat();
            yield return Wait(0.2f);
            Check(Get<Text>("toastText").text == L.T("Biraz dinlenelim, enerji dolunca devam ederiz.") && Cat.Now == CounterCat.Mood.Wait, "she says: " + Get<Text>("toastText").text);
            SetEnergy(50);
            int n = 0;
            foreach (var c in GM.Board.EmptyCells().ToArray()) { GM.Board.Set(c, new ItemData(Chains.Ingredients[n % 4], 1 + n / 4 % 6)); n++; }
            foreach (var c in GM.Board.Cells(d => Chains.IsIngredient(d.chain)).ToArray()) GM.Board.Get(c).nap = true;   // nothing can be merged
            GM.OnBoardChanged();
            Check(Job == NextJob.Kind.TableFull, "a full table: " + Job);
        }

        // ------------------------------------------------------------------ whom she never covers
        static Rect Drawn(Image img, Transform on)
        {
            // the mesh of a picture follows the edge of the drawing
            var s = img.sprite;
            var rt = img.rectTransform;
            float k = rt.rect.height * s.pixelsPerUnit / s.rect.height;
            var lo = new Vector2(float.MaxValue, float.MaxValue);
            var hi = -lo;
            foreach (var v in s.vertices)
            {
                Vector2 p = on.InverseTransformPoint(rt.TransformPoint(rt.rect.center + v * k));
                lo = Vector2.Min(lo, p);
                hi = Vector2.Max(hi, p);
            }
            return Rect.MinMaxRect(lo.x, lo.y, hi.x, hi.y);
        }

        static Rect Box(RectTransform rt, Transform on)
        {
            Vector2 a = on.InverseTransformPoint(rt.TransformPoint(rt.rect.min)), b = on.InverseTransformPoint(rt.TransformPoint(rt.rect.max));
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }

        static string Top(Vector2 at) => Finger.Under(at).Split(new[] { ": " }, StringSplitOptions.None)[1].Split(new[] { " in " }, StringSplitOptions.None)[0];

        [UnityTest, Timeout(300000)]
        public IEnumerator CoversNobody() => Play(CoverBody());

        IEnumerator CoverBody()
        {
            foreach (int height in new[] { 2160, 2400 })
            {
                Finger.Height = height;
                string tall = height == 2160 ? "18:9 " : "20:9 ";
                yield return StartOld("48");
                yield return GoToTable();
                NoKittens();
                var root = GM.Root;
                yield return Table(Order("boo", (Chains.Ot, 4), (Chains.Ag, 4)), Order("kurbaga", (Chains.Mantar, 4), (Chains.Ag, 3)));
                Add(Chains.Ot, 4);
                Add(Chains.Ag, 4);
                Add(Chains.Ag, 3);
                Add(Chains.Mantar, 4);
                Stat("day_five", 0);
                GM.OnBoardChanged();
                yield return Wait(0.6f);

                // every picture of hers, also at the top of a hop
                var shown = new Rect(0, 0, 0, 0);
                foreach (var pose in new[] { "sit", "sleep", "blink", "look", "happy", "cheer", "point" })
                    foreach (float side in new[] { 1f, -1f })
                    {
                        var art = Resources.Load<Sprite>("Cats/karapati_" + pose);
                        Check(art, "no picture for " + pose);
                        Cat.enabled = false;
                        Picture.sprite = art;
                        Body.localScale = new Vector3(side, 1f, 1f);
                        var r = Drawn(Picture, root);
                        shown = shown.width == 0f ? r : Rect.MinMaxRect(Mathf.Min(r.xMin, shown.xMin), Mathf.Min(r.yMin, shown.yMin), Mathf.Max(r.xMax, shown.xMax), Mathf.Max(r.yMax, shown.yMax));
                    }
                Cat.enabled = true;
                shown.yMax += 12f;
                for (int i = 0; i < 2; i++)
                {
                    foreach (var (layer, name) in new[] { ("Order", "Bubble"), ("Desk", "Plate"), ("Desk", "Give"), ("Desk", "Reward") })
                        Check(!Box(Part(i, layer, name), root).Overlaps(new Rect(shown.x, shown.y + 1f, shown.width, shown.height)), tall + "she covers the " + name + " of customer " + i + ": " + Box(Part(i, layer, name), root) + " " + shown);
                }

                // every customer beside her, in both places, met and unmet
                foreach (var c in Customers.All)
                    for (int slot = 0; slot < 2; slot++)
                    {
                        var ghost = Part(slot, "Customer", "Ghost").GetComponent<Image>();
                        var was = ghost.sprite;
                        foreach (bool full in new[] { false, true })
                        {
                            ghost.sprite = ProcArt.Customer(c.id, full);
                            var r = Drawn(ghost, root);
                            float over = slot == 0 ? r.xMax - shown.xMin : shown.xMax - r.xMin;
                            Check(over <= 4f, tall + "she covers " + over.ToString("0") + " of " + c.id + " in place " + slot);
                        }
                        ghost.sprite = was;
                    }

                // the fingers: hers is only hers, theirs is only theirs
                for (int i = 0; i < 2; i++)
                {
                    var ghost = Part(i, "Customer", "Ghost").GetComponent<Image>();
                    var r = Drawn(ghost, root);
                    float x = i == 0 ? r.xMax - 4f : r.xMin + 4f;
                    Check(Top(Finger.Of(root, new Vector2(x, r.center.y))) == "Ghost", tall + "the edge of customer " + i + ": " + Finger.Under(Finger.Of(root, new Vector2(x, r.center.y))));
                    var bubble = Box(Part(i, "Order", "Bubble"), root);
                    float bx = i == 0 ? bubble.xMax - 6f : bubble.xMin + 6f;
                    foreach (float by in new[] { bubble.center.y, bubble.yMin - 10f })
                        Check(Top(Finger.Of(root, new Vector2(bx, by))).StartsWith("Req"), tall + "the bubble of customer " + i + ": " + Finger.Under(Finger.Of(root, new Vector2(bx, by))));
                    var give = Box(Part(i, "Desk", "Give"), root);
                    float gx = i == 0 ? give.xMax - 4f : give.xMin + 4f;
                    Check(Top(Finger.Of(root, new Vector2(gx, give.yMax - 4f))) == "Give", tall + "\"Ver\" of customer " + i + ": " + Finger.Under(Finger.Of(root, new Vector2(gx, give.yMax - 4f))));
                }
                Check(Top(Finger.Middle(Cat.TouchArea)) == "Touch", tall + "she does not feel the finger: " + Finger.Under(Finger.Middle(Cat.TouchArea)));
                Check(Cat.TouchArea.rect.width >= 120f && Cat.TouchArea.rect.height >= 120f, "too small for a thumb");
                yield return Finger.Tap(Finger.Middle(Part(1, "Desk", "Give")));
                Check(Orders[1] == null && Cat.Now == CounterCat.Mood.Glad, tall + "\"Ver\" beside her: " + Cat.Now);
            }
        }

        // ------------------------------------------------------------------ asleep and awake
        [UnityTest, Timeout(300000)]
        public IEnumerator DozesAndWakes() => Play(DozeBody());

        IEnumerator DozeBody()
        {
            yield return StartOld("48");
            yield return GoToTable();
            NoKittens();
            yield return Table();
            Add(Chains.Ot, 1);
            GM.OnBoardChanged();
            yield return Wait(0.3f);
            CatSet("touchedAt", Time.unscaledTime - 28f);
            yield return null;
            Check(Cat.Now == CounterCat.Mood.Wait, "28 seconds and she is " + Cat.Now);
            CatSet("touchedAt", Time.unscaledTime - 31f);
            yield return null;
            yield return null;
            Check(Cat.Now == CounterCat.Mood.Doze && Picture.sprite == ProcArt.SideCat(0, 5), "31 seconds and she is " + Cat.Now);
            // the first touch wakes her and does its own work too
            var herb = GM.Board.Cells(d => d.chain == Chains.Ot)[0];
            yield return Finger.Tap(Finger.Middle(GM.Board.ViewRect(herb)));
            Check(Cat.Now == CounterCat.Mood.Wake && GM.Board.Selected == herb, "touched the table: " + Cat.Now + ", chosen " + GM.Board.Selected);
            yield return Wait(0.5f);
            Check(Cat.Now == CounterCat.Mood.Wait, "awake: " + Cat.Now);
            CatSet("touchedAt", Time.unscaledTime - 31f);
            yield return null;
            yield return null;
            yield return TapCat();
            yield return Wait(0.5f);
            Check(Cat.Now == CounterCat.Mood.Point, "tapped in her sleep: " + Cat.Now);
            yield return HintOver();
            // an open window stops the clock, and it begins again afterwards
            GM.OpenSettings();
            CatSet("touchedAt", Time.unscaledTime - 60f);
            yield return Wait(0.2f);
            Check(Cat.Now == CounterCat.Mood.Wait, "asleep behind a window");
            GM.CloseSettings();
            yield return Wait(0.2f);
            Check(Cat.Now == CounterCat.Mood.Wait, "asleep right after a window");
        }

        // ------------------------------------------------------------------ glad
        [UnityTest, Timeout(300000)]
        public IEnumerator IsGlad() => Play(GladBody());

        IEnumerator GladBody()
        {
            yield return StartOld("48");
            yield return GoToTable();
            NoKittens();
            foreach (var c in Customers.All) GM.AddFriendship(c.id, c.PointsFor(1));   // everybody is known already
            yield return CloseDialogs();
            yield return Wait(2.5f);

            // three quick orders: glad three times, but only one hop
            yield return Table(Order("boo", (Chains.Ot, 1)), Order("kurbaga", (Chains.Ot, 2)), Order("sis", (Chains.Ot, 3)));
            for (int i = 1; i <= 3; i++) Add(Chains.Ot, i);
            GM.OnBoardChanged();
            yield return Wait(0.3f);
            float home = Body.anchoredPosition.y;
            int hops = 0;
            bool up = false;
            for (int i = 2; i >= 0; i--)
            {
                yield return Finger.Tap(Finger.Middle(Part(i, "Desk", "Give")));
                Check(Orders[i] == null && Cat.Now >= CounterCat.Mood.Glad, "order " + i + " and she is " + Cat.Now);
                for (float t = 0f; t < 0.25f; t += Time.deltaTime)
                {
                    bool high = Body.anchoredPosition.y > home + 3f;
                    if (high && !up) hops++;
                    up = high;
                    yield return null;
                }
                yield return CloseDialogs();
            }
            Check(hops <= 1, "hops in less than 2.5 seconds: " + hops);
            yield return Wait(4f);
            yield return CloseDialogs();
            yield return Wait(2.5f);

            // a hard order: very glad; the picture moves in small steps, never sideways
            yield return Table(Order("boo", (Chains.Ot, 1)), Order("kurbaga", (Chains.Ot, 6)));
            Add(Chains.Ot, 6);
            GM.OnBoardChanged();
            yield return Wait(0.3f);
            yield return Finger.Tap(Finger.Middle(Part(1, "Desk", "Give")));
            yield return CloseDialogs();
            yield return null;
            yield return null;
            Check(Cat.Now == CounterCat.Mood.Cheer, "a hard order and she is " + Cat.Now);
            float top = 0f;
            for (float t = 0f; t < 2.2f; t += Time.deltaTime)
            {
                top = Mathf.Max(top, Body.anchoredPosition.y - home);
                Check(Mathf.Abs(Body.anchoredPosition.x + 156f) < 0.01f && Body.localScale.x == 1f, "she slides or turns while she cheers");
                yield return null;
            }
            Check(top > 8f && top <= 12.01f, "the hop is " + top + " high");
            Check(Cat.Now != CounterCat.Mood.Cheer && Mathf.Abs(Body.anchoredPosition.y - home) < 0.01f, "she does not come down again");

            // a Big Wish: she waits for the end of the talk
            yield return Wait(2f);
            Stat("wish_chain", 1);
            Stat("wish_cust", 1);
            Stat("wish_units", Economy.WishUnits - 1);
            GM.RefreshWish();
            Add(Chains.Ot, 1, 1);
            Check(GM.GiveWish(GM.Board.Cells(d => d.chain == Chains.Ot && d.own == 1)[0]), "the wish does not take it");
            yield return Wait(0.5f);
            Check(DialogOpen && Cat.Now != CounterCat.Mood.Cheer, "she cheers behind the window");
            yield return CloseDialogs();
            yield return Wait(0.1f);
            Check(Cat.Now == CounterCat.Mood.Cheer, "the wish came true and she is " + Cat.Now);

            // forgotten when the player comes back much later
            yield return Wait(2f);
            GM.GoHome();
            yield return Wait(1f);
            Cat.Cheer();
            CatSet("leftAt", Time.unscaledTime - 11f);
            GM.GoBoard();
            yield return Wait(0.5f);
            Check(Cat.Now != CounterCat.Mood.Cheer, "cheers about something long ago");
        }

        /// <summary>She says once that she can be asked, after the fifth order; older games hear it too.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator SaysItOnce() => Play(TellBody());

        IEnumerator TellBody()
        {
            yield return StartOld("36");
            GM.Tut.Step = Tutorial.Done;   // this save is from the middle of the guide
            Prop("Served", 4);
            GM.GoBoard();
            yield return Wait(1f);
            yield return CloseAll();
            yield return Wait(3f);
            Check(!GM.Tut.HintActive && !GM.Seen("kp_tap"), "too early: four orders");
            Prop("Served", 5);
            for (float t = 0f; t < 8f && !GM.Tut.HintActive; t += Time.deltaTime) yield return null;
            Check(GM.Tut.HintActive && GM.Seen("kp_tap"), "she never says it");
            // the guide's paw and frame leave the names, hearts and bubbles beside her alone
            yield return Wait(0.3f);
            var guide = Find("Tutorial");
            foreach (var part in new[] { "Paw", "Ring" })
                for (int i = 0; i < 2; i++)
                    foreach (var (layer, name) in new[] { ("Order", "Bubble"), ("Desk", "Plate"), ("Desk", "Heart") })
                    {
                        var hers = Box((RectTransform)guide.Find(part), GM.Root);
                        hers.yMin += 8f;   // the lower line of the frame may touch the round top of a heart, no more
                        Check(!hers.Overlaps(Box(Part(i, layer, name), GM.Root)), "the hint's " + part + " covers the " + name + " of customer " + i);
                    }
            yield return TapCat();
            yield return null;
            Check(!GM.Tut.HintActive && Cat.Now == CounterCat.Mood.Point, "tapped: " + Cat.Now + ", the hint is still there: " + GM.Tut.HintActive);
            yield return Reload();
            yield return Quiet();
            GM.GoBoard();
            yield return Wait(5f);
            Check(!GM.Tut.HintActive, "she says it again");
        }
    }

    /// <summary>The setting "Reduce motion".</summary>
    public class MotionTests : GameTest
    {
        [UnityTest, Timeout(300000)]
        public IEnumerator SavedAndCalm() => Play(Body());

        IEnumerator Body()
        {
            yield return StartOld("48");
            Check(!Motion.Calm, "on from the start");
            GM.OpenSettings();
            yield return Wait(0.5f);
            var row = Find("CalmMotion");
            Check(row, "no switch");
            var state = row.GetComponentsInChildren<Text>().First(t => t.name == "State");
            Check(state.text == "Off", "it says " + state.text);
            yield return Finger.Tap(Finger.Middle(row));
            Check(Motion.Calm && state.text == "On", "switched on: " + Motion.Calm + ", it says " + state.text);
            GM.CloseSettings();
            Call("Save");
            Motion.SetCalm(true);
            yield return Restart();
            Check(Motion.Calm, "forgotten at the next start");
            yield return Quiet();
            yield return GoToTable();
            NoKittens();

            // calm, but nothing that says something is gone
            ClearTable();
            PutOrder(0, Order("boo", (Chains.Ot, 6)));
            PutOrder(1, Order("kurbaga", (Chains.Mantar, 3)));
            PutOrder(2, Order("sis", (Chains.Kristal, 5)));
            Add(Chains.Mantar, 2);
            Add(Chains.Mantar, 2);
            GM.OnBoardChanged();
            yield return Wait(0.5f);
            yield return Finger.Tap(Finger.Middle(Cat.TouchArea));
            yield return Wait(0.3f);
            var pointer = Find("Pointer");
            Check(pointer.GetComponentsInChildren<Image>().Count(i => i.enabled && i.name == "Ring") == 2 && !pointer.Find("Paw").GetComponent<Image>().enabled, "two rings and no sliding paw");
            Check(Cat.Now == CounterCat.Mood.Point, "she does not point");
            yield return Wait(2f);

            var pair = GM.Board.Cells(d => d.chain == Chains.Mantar);
            var from = pair[0];
            var to = pair[1];
            yield return Finger.Drag(GM.Board.ViewRect(from), GM.Board.ViewRect(to));
            Check(GM.Board.Get(to)?.level == 3, "the merge");
            int sparks = GM.Board.FxLayer.GetComponentsInChildren<Image>().Count(i => i.name == "Spark");
            Check(GM.Board.Sparks.Busy == 3 && (sparks == 0 || sparks == 4), "sparkles: " + GM.Board.Sparks.Busy + " and " + sparks);   // four more when a ghost bubble came out of it
            var made = GM.Board.ViewAt(to).Icon;
            for (float t = 0f; t < 0.4f; t += Time.deltaTime) { Check(made.localScale.x > 0.85f && made.localScale.x < 1.06f, "it springs: " + made.localScale.x); yield return null; }

            Add(Chains.Ot, 6);
            GM.OnBoardChanged();
            yield return Wait(0.4f);
            var give = Button(GM.Orders, "Give");
            Check(give && Mathf.Approximately(give.transform.localScale.x, 1f), "\"Ver\" is missing or still breathes");
            var body = (RectTransform)Cat.transform.Find("Picture");
            float home = body.anchoredPosition.y;
            yield return Finger.Tap(Finger.Middle((RectTransform)give.transform));
            yield return CloseDialogs();
            yield return null;
            yield return null;
            Check(Cat.Now >= CounterCat.Mood.Glad && body.GetComponent<Image>().sprite != ProcArt.SideCat(0, 4), "she is not glad: " + Cat.Now);
            for (float t = 0f; t < 1f; t += Time.deltaTime) { Check(body.anchoredPosition.y == home && body.localScale == Vector3.one, "she hops or turns"); yield return null; }

            Motion.SetCalm(false);
            yield return Restart();
            Check(!Motion.Calm, "off is forgotten");
        }
    }
}
