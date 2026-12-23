using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KaraPati.Tests
{
    /// <summary>The window changes its size while the game runs: a browser window, a split screen, a turned tablet.</summary>
    public class ScreenTests : GameTest
    {
        static readonly FieldInfo LastSettings = typeof(TextGenerator).GetField("m_LastSettings", F);

        /// <summary>Texts whose letters were made for another size of the screen: they look blurred or jagged.</summary>
        static string[] Blurred() => GM.GetComponentsInChildren<Text>()
            .Where(t => t.isActiveAndEnabled && t.text.Length > 0 && t.cachedTextGenerator.vertexCount > 0)
            .Where(t => Mathf.Abs(((TextGenerationSettings)LastSettings.GetValue(t.cachedTextGenerator)).scaleFactor / t.pixelsPerUnit - 1f) > 0.02f)
            .Select(t => t.name + " \"" + t.text + "\" made for " + ((TextGenerationSettings)LastSettings.GetValue(t.cachedTextGenerator)).scaleFactor.ToString("0.00") + ", shown at " + t.pixelsPerUnit.ToString("0.00"))
            .ToArray();

        [UnityTest, Timeout(300000)]
        public IEnumerator TextsStaySharp() => Play(Body());

        IEnumerator Body()
        {
            yield return StartOld("48");
            yield return GoToTable();
            foreach (var (w, h) in new[] { (540, 1170), (1080, 2340), (720, 1280), (1440, 1600) })
            {
                Finger.Width = w;
                Finger.Height = h;
                Finger.Look();
                yield return Wait(0.3f);
                var bad = Blurred();
                Check(bad.Length == 0, w + " x " + h + ": " + bad.Length + " texts, " + string.Join("; ", bad.Take(4)));
            }
            // a screen that was closed meanwhile
            GM.GoHome();
            yield return Wait(1f);
            Check(Blurred().Length == 0, "on the home screen: " + string.Join("; ", Blurred().Take(4)));
        }
    }
}
