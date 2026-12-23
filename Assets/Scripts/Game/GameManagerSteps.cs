using System;
using System.Collections;
using UnityEngine;

namespace KaraPati
{
    /// <summary>The first hour of a new game (see <see cref="FirstSteps"/>): what the player can see already, and the next thing to bring.</summary>
    public partial class GameManager
    {
        /// <summary>This game began with the one-by-one opening. Older saves never carry the flag.</summary>
        public bool Ftue => hintsSeen.Contains(FirstSteps.Flag);

        /// <summary>The fire burns in the shop, so the alchemy pot on the counter works too.</summary>
        public bool PotLit => !Ftue || TasksDone >= FirstSteps.FireAt;

        /// <summary>Is this button there yet? What was opened once stays; a save without the flag has everything.</summary>
        public bool Shows(string id) => !Ftue || hintsSeen.Contains("show_" + id);

        /// <summary>Opened, but the player has never pressed it.</summary>
        public bool Untouched(string id) => Ftue && hintsSeen.Contains("show_" + id) && !hintsSeen.Contains("open_" + id);

        /// <summary>The player pressed the button of this step.</summary>
        public void Touched(string id) { if (Ftue && Seen("show_" + id)) FirstTime("open_" + id); }

        bool stepShown;   // one new button per visit of the home screen

        /// <summary>The next visit may bring the next button (back from the table or the tower, or a repair was made).</summary>
        void NewVisit() => stepShown = false;

        void ShowStep(string id)
        {
            if (Shows(id)) return;
            hintsSeen.Add("show_" + id);
            if (id == "event") eventStart = DateTime.UtcNow.Ticks;   // its seven days begin when the player sees it
            MarkDirty();
        }

        bool StepDue(string id)
        {
            if (TasksDone < FirstSteps.TasksFor(id)) return false;
            switch (id)
            {
                case "friendbook": return AnyFriendNew;
                case "album": return stickers.Count > 0;
                case "achievements": return AnyAchReady;
                case "usta": return Cats != null && (Cats.HasApprentice || Cats.HasAnyMaster);
                case "gameroom": return GameRoomUnlocked;
                default: return true;
            }
        }

        /// <summary>Called again and again while the home screen is quiet: brings the next button that is due.</summary>
        public void NextStep()
        {
            if (stepShown || !Ftue || OnBoard || OnTower || ModalOpen || StoryTalking || !home || !home.Quiet) return;
            foreach (var id in FirstSteps.Order)
            {
                if (Shows(id) || !StepDue(id)) continue;
                stepShown = true;
                ShowStep(id);
                RefreshEventButton();
                home.Refresh(false);
                home.FlyIn(id, id == "event" ? eventBtn : null);
                Sfx.Play("gift", 1.15f);
                return;
            }
        }

        /// <summary>The two helpers that come when they are needed: the "+" at low energy, the storage box on a full table.</summary>
        void NeedSteps()
        {
            if (!Shows("plus") && Energy < FirstSteps.LowEnergy) { ShowStep("plus"); Tween.Pop(plusBtn, 0.4f); }
            if (OnBoard && !Shows("storage") && (Storage.Count > 0 || Board.EmptyCells().Count <= FirstSteps.FewCells))
            {
                ShowStep("storage");
                Tween.Pop(storageBtn, 0.4f);
                Toast(L.T("Masa doluyor! Bir malzemeyi sol alttaki depo kutusuna sürükleyip saklayabilirsin."), UIKit.Orange, 4.5f);
            }
            ShowNeeds();
        }

        void ShowNeeds()
        {
            bool plus = Shows("plus"), box = Shows("storage");
            if (plusBtn.gameObject.activeSelf != plus) plusBtn.gameObject.SetActive(plus);
            if (storageBtn.gameObject.activeSelf != box) storageBtn.gameObject.SetActive(box);
            LayInfoPanel();
            Board.CushionRect.gameObject.SetActive(Shows("usta") || Cats.HasAnyMaster);   // nobody to sit on it yet
        }

        void LayInfoPanel() => infoPanelRt.offsetMin = new Vector2(!Shows("storage") ? 22f : Cats != null && Cats.UstaAway ? 312f : 186f, infoPanelRt.offsetMin.y);

        /// <summary>The first customers stand at the counter: Kara Pati says what they are good for, then the guide begins.</summary>
        IEnumerator FirstCustomers()
        {
            yield return new WaitForSeconds(0.7f);
            while (ModalOpen) yield return null;
            if (!OnBoard) yield break;   // the next visit says it
            ShowDialog(L.T("Kara Pati"), Story.SealsLine, () => { FirstTime("say_seals"); Tut.Begin(); });
        }

        /// <summary>The fire was lit in the shop: the pot on the counter wakes up too.</summary>
        void WakePot()
        {
            Board.RefreshView(BoardController.PotCell);
            if (!Ftue || !PotLit || !FirstTime("pot_lit")) return;
            FX.Burst(Board.FxLayer, BoardController.CellPos(BoardController.PotCell), UIKit.Orange, 14);
            Sfx.Play("brew");
        }

        public void PotIsCold() => Toast(L.T("Kazan soğuk. Dükkândaki ateşi yakınca burada da iksir kaynar."));
    }
}
