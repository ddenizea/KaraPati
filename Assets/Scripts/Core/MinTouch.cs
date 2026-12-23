using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>
    /// Small buttons answer to a finger on at least 120 x 120 units (about 44 pt), without their picture growing.
    /// The padding follows the size of the button.
    /// </summary>
    [RequireComponent(typeof(Graphic))]
    public class MinTouch : UIBehaviour
    {
        public const float Size = 120f;
        float size = Size;
        Graphic graphic;

        /// <summary>For things that breathe or stand in a scaled scene: a little more, so that it is still enough when they are small.</summary>
        public void Reach(float units) { size = units; Fit(); }

        protected override void OnEnable() { base.OnEnable(); Fit(); }
        protected override void OnRectTransformDimensionsChange() => Fit();

        /// <summary>A button in a tight place gets its own reach (negative numbers: left, bottom, right, top).</summary>
        public static void Manual(Component button, Vector4 padding)
        {
            if (button.TryGetComponent<MinTouch>(out var m)) m.enabled = false;
            button.GetComponent<Graphic>().raycastPadding = padding;
        }

        void Fit()
        {
            if (!enabled) return;
            if (!graphic && !TryGetComponent(out graphic)) return;
            var r = ((RectTransform)transform).rect;
            float x = Mathf.Max(0f, (size - r.width) * 0.5f), y = Mathf.Max(0f, (size - r.height) * 0.5f);
            graphic.raycastPadding = new Vector4(-x, -y, -x, -y);   // negative: outside the picture
        }
    }
}
