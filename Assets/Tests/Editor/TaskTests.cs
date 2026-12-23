using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    /// <summary>The whole story, one task after the other, from a new game to the last scene.</summary>
    public class TaskTests : GameTest
    {
        /// <summary>With the "Skip" button: every task opens, costs exactly its price once and counts once.</summary>
        [UnityTest, Timeout(1200000)]
        public IEnumerator AllTasksInOrder() => Play(Story96(false, 3f));

        /// <summary>The same with a finger that really wipes, turns, drags and searches. About ten minutes, so only when it is asked for.</summary>
        [UnityTest, Explicit, Category("Uzun"), Timeout(3600000)]
        public IEnumerator AllTasksByFinger() => Play(Story96(true, 1f));

        static int Bonus(int task)
        {
            int c = Story.CurrentChapter(task);
            return task == Story.ChapterEnd(c) - 1 && Story.Chapters[c].epilogue != null ? 10 : 0;
        }

        IEnumerator TapButton(string name)
        {
            var b = Find(name);
            Check(b, "no button " + name + " at task " + (GM.TasksDone + 1));
            if (b) yield return Finger.Tap(Finger.Middle(b));
        }

        IEnumerator Story96(bool byFinger, float speed)
        {
            yield return Start(null);
            // as an old player: the first hour with its own steps is another story
            yield return Reload(s => { if (!s.hints.Contains("first_cirak")) s.hints.Add("first_cirak"); });
            yield return Wait(3f);   // what the home screen still wants to say
            yield return Quiet();
            Time.timeScale = speed;
            for (int i = 0; i < Story.TotalTasks; i++)
            {
                var task = Story.TaskAt(i);
                string id = (i + 1) + " " + task.id;
                yield return Settle();
                if (i % 8 == 0 && i > 0)
                {
                    yield return Quiet();
                    Check(Secret && Secret.Find("Question").GetComponent<Text>().text.EndsWith(Story.Chapters[i / 8 - 1].secret), "no question after chapter " + i / 8);
                    yield return GoOn();   // the new chapter is shown
                    yield return Wait(4f);
                }
                yield return CloseAll();
                yield return Settle();
                Home.ShowChapter(i / 8);
                int level = GM.Level;

                if (task.kind != TaskKind.Tap)
                {
                    SetStamps(task.cost - 1);
                    Home.Refresh(false);
                    yield return TapButton("Do");
                    Check(!Finger.TaskOpen && GM.TasksDone == i && GM.Stamps == task.cost - 1, id + " opens with one seal too few");
                }
                SetStamps(task.cost);
                Home.Refresh(false);
                yield return TapButton("Do");
                if (task.kind != TaskKind.Tap)
                {
                    Check(Finger.TaskOpen, $"{id} does not open: talking {GM.StoryTalking}, window {GM.ModalOpen}, table {GM.OnBoard}, seals {GM.Stamps}, finger on {(Find("Do") ? Finger.Under(Finger.Middle(Find("Do"))) : "nothing")}");
                    yield return Wait(byFinger ? 1.15f : 0.4f);
                    if (byFinger)
                    {
                        yield return Finger.DoTask(task);
                        Check(Finger.TaskEnded, id + " is not finished by the finger");
                        float t0 = Time.realtimeSinceStartup;
                        while (Finger.TaskOpen && Time.realtimeSinceStartup - t0 < 5f) yield return null;
                    }
                    else yield return TapButton("Skip");
                    Check(!Finger.TaskOpen, id + " stays open");
                }
                int left = GM.Level - level + Bonus(i);   // a new level and the end of a chapter bring seals of their own
                Check(GM.TasksDone == i + 1 && GM.Stamps == left, $"{id}: {GM.TasksDone} tasks done, {GM.Stamps} seals left, not {left}");
                if (GM.TasksDone != i + 1) yield break;   // nothing after this would mean anything
                float t1 = Time.realtimeSinceStartup;
                while (!DialogOpen && !GM.StoryTalking && Time.realtimeSinceStartup - t1 < 2f / speed) yield return null;
            }
            yield return Settle();
            yield return Wait(4f);
            yield return Quiet();
            Check(Story.Chapters.SelectMany(c => c.tasks).All(t => Story.IsDone(t.id, GM.TasksDone)), "something is left to do");
            Call("Save");
            yield return Restart();
            Check(GM.TasksDone == Story.TotalTasks, "after a restart " + GM.TasksDone + " tasks are done");
        }
    }
}
