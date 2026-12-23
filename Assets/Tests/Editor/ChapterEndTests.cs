using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    /// <summary>What the player sees when a chapter ends: its open question, alone, until the next chapter is asked for.</summary>
    public class ChapterEndTests : GameTest
    {
        static int View => (int)typeof(HomeScreen).GetField("view", F).GetValue(Home);
        static RectTransform FileList => (RectTransform)typeof(CaseFilePanel).GetField("list", F).GetValue(Get<CaseFilePanel>("caseFile"));

        /// <summary>The tiles a rebuild has thrown away live until the end of the frame.</summary>
        IEnumerator OpenTab(int ch)
        {
            typeof(CaseFilePanel).GetMethod("SelectTab", F).Invoke(Get<CaseFilePanel>("caseFile"), new object[] { ch });
            yield return null;
            yield return null;
        }

        static bool Fits(RectTransform card)
        {
            var t = card.Find("Question").GetComponent<Text>();
            return t.preferredHeight <= t.rectTransform.rect.height + 0.5f;
        }

        /// <summary>Its first words are said, if it has any.</summary>
        static bool Begun(int ch) => string.IsNullOrEmpty(Story.Chapters[ch].opening) || GM.Seen("open_" + Story.Chapters[ch].id);

        [Test]
        public void ElevenQuestions()
        {
            for (int ch = 0; ch < Story.Chapters.Length; ch++)
                Assert.AreEqual(ch < 11, !string.IsNullOrEmpty(Story.Chapters[ch].secret), "chapter " + (ch + 1));
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator QuestionAfterEveryChapter() => Play(EndBody());

        IEnumerator EndBody()
        {
            yield return StartOld("begun");
            if (GM.Tut.Step != 0) GM.Tut.Step = Tutorial.Done;
            Time.timeScale = 2f;
            for (int ch = 0; ch < Story.Chapters.Length; ch++)
            {
                string id = "chapter " + (ch + 1) + ": ";
                bool last = ch == Story.Chapters.Length - 1;
                int task = Story.ChapterEnd(ch) - 1;
                SetTasks(task);
                yield return Quiet();
                Check(!Secret, id + "a question before its end");
                SetStamps(Story.TaskAt(task).cost);
                GM.DoTask(task);
                yield return null;
                yield return null;
                Check(!Secret, id + "the question comes before the last words");
                yield return Settle();
                yield return Quiet();
                Check(View == ch, id + "the screen shows chapter " + (View + 1));
                Check(Secret != null == !last, id + (last ? "a question at the very end" : "no question"));
                if (last) break;
                Check(Fits(Secret), id + "the question is cut off");
                string open = "open_" + Story.Chapters[ch + 1].id;
                Check(!GM.Seen(open), id + "the next chapter talks already");
                if (ch == 2)
                {
                    // to the table and back: the question is still there and nothing talks over it
                    GM.GoBoard();
                    yield return Wait(1f);
                    yield return CloseAll();
                    GM.GoHome();
                    yield return Wait(1.5f);
                    yield return CloseAll();
                    Check(Secret && !GM.StoryTalking && !GM.Seen(open), id + "the question is lost on the way to the table");
                }
                if (ch == 6)
                {
                    // the game is closed here: the question is not asked a second time, the next chapter just begins
                    Call("Save");
                    yield return Restart();
                    yield return Quiet();
                    yield return Wait(3f);
                    yield return Quiet();
                    Check(View == ch + 1 && !Secret && Begun(ch + 1), id + "closed at the question: chapter " + (View + 1));
                    continue;
                }
                yield return GoOn();
                yield return Wait(3.6f);
                yield return Settle();
                Check(View == ch + 1 && !Secret, id + "\"Next chapter\" shows chapter " + (View + 1));
                Check(Begun(ch + 1), id + "the next chapter does not begin");
            }
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator OldSavesFindThemInTheFile([ValueSource(nameof(Saves))] string name) => Play(FileBody(name));
        static readonly string[] Saves = { "20", "72", "96" };

        IEnumerator FileBody(string name)
        {
            yield return StartOld(name);
            GM.Tut.Step = Tutorial.Done;   // these saves are from the middle of the guide
            Home.Refresh(false);
            yield return Wait(1.5f);   // the picture of the two old friends, which these players have not seen yet
            yield return CloseAll();       // it waits for an open window
            yield return Quiet();
            Check(!GM.ModalOpen && !GM.StoryTalking, "something still asks");
            Check(Secret != null == (name == "72"), "the question on the home screen: " + (Secret != null));   // only of a chapter that ends just now
            foreach (var lang in new[] { "tr", "en" })
            {
                L.SetLanguage(lang);
                GM.OpenCaseFile();
                int current = Story.CurrentChapter(GM.TasksDone);
                for (int ch = 0; ch <= current; ch++)
                {
                    yield return OpenTab(ch);
                    var card = FileList.Find("Secret") as RectTransform;
                    bool want = ch < 11 && GM.TasksDone >= Story.ChapterEnd(ch);
                    Check(card != null == want, $"{lang} chapter {ch + 1}: a question {card != null}");
                    if (!card) continue;
                    Check(Fits(card), $"{lang} chapter {ch + 1}: the question is cut off");
                    var clues = Enumerable.Range(0, FileList.childCount).Select(i => (RectTransform)FileList.GetChild(i)).Where(r => r.name == "Clue").ToArray();
                    float under = card.anchoredPosition.y - card.rect.height;
                    Check(clues.All(r => r.anchoredPosition.y <= under && -r.anchoredPosition.y + r.rect.height <= FileList.rect.height + 0.5f), $"{lang} chapter {ch + 1}: the clues do not fit under the question");
                }
                yield return CloseAll();
            }
        }
    }
}
