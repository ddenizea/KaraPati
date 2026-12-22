using System.Collections.Generic;
using UnityEngine;

namespace KaraPati
{
    /// <summary>How the player does a story task with a finger. Tap: the "Yap" button alone does it.</summary>
    public enum TaskKind { Tap, Touch, Rub, Place, Turn, Trace, Find }

    /// <summary>One thing lying in the picture of a Find task. Only the wanted ones have a name.</summary>
    public class FindItem
    {
        string name_, line_;
        public string art;               // see FindAction.Art
        public float x, y, size, turn;   // scene units; turn in degrees
        public string name { get => L.T(name_); set => name_ = value; }
        public string line { get => L.T(line_); set => line_ = value; }   // what Kara Pati says when it is found
        public bool Wanted => !string.IsNullOrEmpty(name_);
    }

    /// <summary>Where and how a hands-on task is done. Positions are scene units (centre 0,0, y up), like the clues.</summary>
    public class TaskActionDef
    {
        string hint_;
        public string hint { get => L.T(hint_); set => hint_ = value; }
        public Vector2[] spots;       // Touch: places to touch. Place: the slots. Rub, Turn: the middle
        public float reach = 120f;    // how near the finger (or the piece) must be; never under 60 (a touch area is at least 120 wide)
        public int taps = 1;          // Touch: touches per spot
        public Vector2 size;          // Rub: the dirty picture. Place: one piece. Turn: the ring
        public float stroke;          // Rub without dirt: how far the finger strokes
        public Vector2[] from;        // Place: where the pieces lie at first
        public float turns;           // Turn: full circles
        public Vector2[] path;        // Trace: the line to follow
        public FindItem[] items;      // Find: from the bottom of the pile to the top
    }

    /// <summary>The hands-on tasks by task id. A task without an entry is done by its button alone.</summary>
    public static class TaskActions
    {
        // the finger clears this much of a dirty picture, the rest clears by itself
        public const float RubEnough = 0.8f;
        // seconds without a touch before the next place glows, and before the paw shows the movement again
        public const float GlowAfter = 5f, ShowAfter = 10f;
        // Find: seconds without a find before the hint button hops
        public const float FindNudgeAfter = 12f;

        static readonly Dictionary<string, TaskActionDef> all = new Dictionary<string, TaskActionDef>
        {
            { "ag", new TaskActionDef { hint = L.N("Köşelerdeki ağlara dokun, düşsünler."),
                spots = new[] { new Vector2(420f, 380f), new Vector2(-420f, 380f) }, reach = 170f, taps = 2 } },
            { "pencere", new TaskActionDef { hint = L.N("Kirli camı parmağınla ov."),
                spots = new[] { new Vector2(-255f, 190f) }, size = new Vector2(240f, 227f), reach = 60f } },
            { "raf", new TaskActionDef { hint = L.N("Rafları duvardaki yerlerine sürükle."),
                spots = new[] { new Vector2(250f, 241f), new Vector2(250f, 103f) }, size = new Vector2(380f, 107f), reach = 120f,
                from = new[] { new Vector2(255f, -385f), new Vector2(-150f, -385f) } } },
            { "kazan", new TaskActionDef { hint = L.N("Alevi kazanın çevresinde döndür."),
                spots = new[] { new Vector2(0f, -225f) }, size = new Vector2(430f, 430f), turns = 2f } },
            { "hali", new TaskActionDef { hint = L.N("Işıklı yolu izle, halı açılsın."), reach = 130f,
                path = new[] { new Vector2(-250f, -370f), new Vector2(-130f, -410f), new Vector2(0f, -420f), new Vector2(130f, -410f), new Vector2(250f, -370f) } } },
            { "fener", new TaskActionDef { hint = L.N("İki fenere de dokun."),
                spots = new[] { new Vector2(-75f, 335f), new Vector2(15f, 335f) }, reach = 130f } },
            { "tezgah", new TaskActionDef { hint = L.N("Çekmece sıkışmış, içini boşaltalım. Üç eşyayı bul!"),
                items = new[]
                {
                    new FindItem { art = "chain", x = -300f, y = 268f, size = 235f, turn = 20f },
                    new FindItem { art = "ag_5", x = 60f, y = 250f, size = 270f, turn = -14f },
                    new FindItem { art = "ui_redcap", x = 330f, y = 250f, size = 220f, turn = 12f },
                    new FindItem { art = "sihir_2", x = -120f, y = 213f, size = 210f, turn = -24f },
                    new FindItem { art = "ot_4", x = 215f, y = 91f, size = 235f, turn = 64f },
                    new FindItem { art = "witem_w_kitap", x = -235f, y = 91f, size = 240f, turn = 16f,
                        name = L.N("Günlük"), line = L.N("Cadının günlüğü! Son sayfasını okumalıyız.") },
                    new FindItem { art = "candle_0", x = 345f, y = 85f, size = 200f, turn = -32f,
                        name = L.N("Mum"), line = L.N("Mum da lazım, karanlıkta yazılar okunmuyor.") },
                    new FindItem { art = "feather", x = 30f, y = 55f, size = 255f, turn = 38f,
                        name = L.N("Tüy kalem"), line = L.N("Tüy kalem! Günlüğü bununla yazmış.") },
                    new FindItem { art = "ui_toyball", x = -365f, y = 134f, size = 140f, turn = 30f },
                    new FindItem { art = "ui_crate", x = -350f, y = -92f, size = 195f, turn = -9f },
                    new FindItem { art = "mg_hourglass", x = -80f, y = -92f, size = 210f, turn = 74f },
                    new FindItem { art = "ui_lock", x = 135f, y = -67f, size = 165f, turn = -18f },
                    new FindItem { art = "ag_1", x = 330f, y = -86f, size = 195f, turn = 14f },
                    new FindItem { art = "bottle_0", x = -215f, y = -128f, size = 175f, turn = -58f },
                    new FindItem { art = "ag_2", x = 225f, y = -134f, size = 175f, turn = 10f },
                    new FindItem { art = "ui_coin", x = 45f, y = -147f, size = 125f, turn = 0f },
                    new FindItem { art = "ui_coin", x = 175f, y = 201f, size = 110f, turn = 25f },
                } } },
            { "yatak", new TaskActionDef { hint = L.N("Kara Pati'nin başını okşa."),
                spots = new[] { new Vector2(-330f, -240f) }, reach = 150f, stroke = 1300f } },
        };

        public static TaskActionDef Get(string id) => all.TryGetValue(id, out var d) ? d : null;
    }
}
