using UnityEngine;
using UnityEngine.UI;

namespace KaraPati
{
    /// <summary>Builds the ornaments that go into decoration slots, from the drawn pictures (Resources/Rooms, Icons).</summary>
    public static class DecorArt
    {
        static Image P(string name, Transform parent, Sprite s, Color c, Vector2 pos, Vector2 size, bool sliced = false)
        {
            var img = UIKit.ScenePart(name, parent, s, c, size, sliced);
            img.rectTransform.At(pos, size);
            img.raycastTarget = false;
            return img;
        }

        static readonly string[][] pictures =
        {
            new[] { "", "tower_flags", "zincir_balkabagi", "zincir_yildiz" },
            new[] { "", "saksi_ay_cicegi", "saksi_peri_mantari", "saksi_kristal" },
            new[] { "", "realm_cushion", "kose_yumak_sepeti", "kose_kedi_kulesi" },
        };

        /// <summary>The picture on the card is the ornament itself.</summary>
        public static Sprite Icon(int slot, int variant)
        {
            if (variant == 0) return ProcArt.Lock;
            if (slot < pictures.Length) return ProcArt.Room(pictures[slot][variant]);
            return variant == 1 ? ProcArt.Candle(true) : variant == 2 ? ProcArt.Lantern(true) : ProcArt.WitchItem("w_kure");
        }

        /// <summary>Touch area for a placed tower ornament.</summary>
        public static Vector2 HitSize(int slot) => slot == 0 ? new Vector2(440f, 110f) : slot == 2 ? new Vector2(190f, 170f) : new Vector2(170f, 210f);

        /// <summary>Where the touch area sits relative to the ornament's origin.</summary>
        public static Vector2 HitOffset(int slot) => slot == 0 ? new Vector2(0f, -25f) : slot == 1 ? new Vector2(0f, 20f) : slot == 2 ? new Vector2(0f, 25f) : new Vector2(0f, 10f);

        /// <summary>Builds the ornament under `parent` at the slot's place. Returns null for "none".</summary>
        public static RectTransform Build(Transform parent, int slot, int variant, Vector3 place)
        {
            if (variant <= 0) return null;
            var g = UIKit.Rect("Decor_" + slot + "_" + variant, parent).At(new Vector2(place.x, place.y), new Vector2(10f, 10f));
            switch (slot)
            {
                case 0: Garland(g, variant, place.z > 0f ? place.z : 500f); break;
                case 1: Plant(g, variant); break;
                case 2: CatCorner(g, variant); break;
                default: Light(g, variant); break;
            }
            return g;
        }

        static void Garland(RectTransform g, int v, float width)
        {
            // one drawing, string and all
            if (v == 1) { P("Flags", g, Icon(0, v), Color.white, new Vector2(0f, -40f), new Vector2(width, width * 108f / 420f)); return; }
            if (v == 3) P("Glow", g, ProcArt.GlowSprite, new Color(1f, 0.9f, 0.5f, 0.3f), new Vector2(0f, -30f), new Vector2(width * 1.1f, 190f));
            float h = width * (v == 2 ? 84f : 85f) / 420f;
            P("Garland", g, Icon(0, v), Color.white, new Vector2(0f, 14f - h * 0.5f), new Vector2(width, h));
        }

        /// <summary>A picture standing on the floor: the middle of its lower edge lies at y = foot.</summary>
        static void Stand(RectTransform g, int slot, int v, float foot, Vector2 size) =>
            P("Picture", g, Icon(slot, v), Color.white, new Vector2(0f, foot + size.y * 0.5f), size);

        static void Plant(RectTransform g, int v)
        {
            if (v == 1) P("Glow", g, ProcArt.GlowSprite, new Color(0.9f, 1f, 0.7f, 0.35f), new Vector2(0f, 60f), new Vector2(170f, 170f));
            if (v == 3) P("Glow", g, ProcArt.GlowSprite, new Color(0.5f, 0.85f, 1f, 0.45f), new Vector2(0f, 40f), new Vector2(190f, 190f));
            Stand(g, 1, v, -62f, v == 1 ? new Vector2(93f, 168f) : v == 2 ? new Vector2(94f, 154f) : new Vector2(95f, 156f));
        }

        static void CatCorner(RectTransform g, int v)
        {
            if (v == 1) P("Shadow", g, ProcArt.GlowSprite, new Color(0f, 0f, 0f, 0.3f), new Vector2(0f, -46f), new Vector2(200f, 50f));
            Stand(g, 2, v, v == 1 ? -50f : -60f, v == 1 ? new Vector2(170f, 69f) : v == 2 ? new Vector2(150f, 116f) : new Vector2(125f, 194f));
        }

        static void Light(RectTransform g, int v)
        {
            if (v == 1)
            {
                P("Glow", g, ProcArt.GlowSprite, new Color(1f, 0.75f, 0.35f, 0.55f), new Vector2(0f, 20f), new Vector2(230f, 230f));
                P("Candle", g, ProcArt.Candle(true), Color.white, new Vector2(-24f, 0f), new Vector2(84f, 96f));
                P("Candle", g, ProcArt.Candle(true), Color.white, new Vector2(28f, -14f), new Vector2(66f, 76f));
            }
            else if (v == 2)
            {
                P("Glow", g, ProcArt.GlowSprite, new Color(1f, 0.8f, 0.4f, 0.55f), Vector2.zero, new Vector2(240f, 240f));
                P("Hook", g, null, new Color(0.2f, 0.15f, 0.2f), new Vector2(0f, 62f), new Vector2(4f, 50f));
                P("Lantern", g, ProcArt.Lantern(true), Color.white, Vector2.zero, new Vector2(86f, 96f));
            }
            else
            {
                P("Glow", g, ProcArt.GlowSprite, new Color(0.55f, 0.8f, 1f, 0.6f), new Vector2(0f, 10f), new Vector2(230f, 230f));
                P("Ball", g, ProcArt.WitchItem("w_kure"), Color.white, new Vector2(0f, 4f), new Vector2(100f, 100f));
            }
        }
    }
}
