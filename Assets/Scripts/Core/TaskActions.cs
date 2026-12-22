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
        public string tag;               // a small second picture tied to it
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
        public Vector2[] spots;       // Touch: places to touch. Place: the slots. Rub: the places to clean. Turn: the middle
        public float reach = 120f;    // how near the finger (or the piece) must be; never under 60 (a touch area is at least 120 wide)
        public int taps = 1;          // Touch: touches per spot
        public bool inTurn;           // Touch: one place after the other
        public Vector2 size;          // Rub: the dirty picture, or one of its places. Place: one piece. Turn: the ring
        public string[] pieces;       // Place: a picture in Rooms per piece; piece 0 then belongs to spot 0 and so on
        public Vector2[] sizes;       // Place: their sizes
        public Vector2[] openAt;      // the part of the finished picture a step brings out (none: around its spot)
        public Vector2 open;          // half the width and height of that part (none: nothing before the end)
        public float stroke;          // Rub without dirt: how far the finger strokes. Trace: how wide the picture opens behind the finger
        public Vector2[] from;        // Place: where the pieces lie at first
        public float turns;           // Turn: full circles. 0: a pointer that has to come round from "start" to "aim"
        public float start, aim;      // Turn: degrees, 0 is to the right, 90 is up
        public Vector2[] path;        // Trace: the line to follow
        public FindItem[] items;      // Find: from the bottom of the pile to the top
        public string back;           // Find: the picture they lie in (none: the shop's drawer)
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

        static Vector2 V(float x, float y) => new Vector2(x, y);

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
                    new FindItem { art = "ag_5", x = 40f, y = 265f, size = 250f, turn = -14f },
                    new FindItem { art = "chain", x = -90f, y = 285f, size = 230f, turn = 8f },
                    new FindItem { art = "prop_letter", x = 215f, y = 235f, size = 230f, turn = -12f },
                    new FindItem { art = "ot_4", x = 325f, y = 140f, size = 235f, turn = 30f },
                    new FindItem { art = "ag_1", x = -5f, y = 55f, size = 230f, turn = 14f },
                    new FindItem { art = "prop_diary", x = -180f, y = 150f, size = 235f, turn = 14f,
                        name = L.N("Günlük"), line = L.N("Cadının günlüğü! Son sayfasını okumalıyız.") },
                    new FindItem { art = "prop_quill", x = 85f, y = 160f, size = 270f, turn = 20f,
                        name = L.N("Tüy kalem"), line = L.N("Tüy kalem! Günlüğü bununla yazmış.") },
                    new FindItem { art = "prop_candle", x = 225f, y = 40f, size = 215f, turn = -16f,
                        name = L.N("Mum"), line = L.N("Mum da lazım, karanlıkta yazılar okunmuyor.") },
                    new FindItem { art = "prop_spoon", x = -275f, y = 235f, size = 240f, turn = 20f },
                    new FindItem { art = "ui_redcap", x = -300f, y = 85f, size = 205f, turn = -10f },
                    new FindItem { art = "prop_ribbon", x = -90f, y = 190f, size = 200f, turn = 30f },
                    new FindItem { art = "prop_key", x = 130f, y = 175f, size = 190f, turn = 50f },
                    new FindItem { art = "prop_pouch", x = -205f, y = -5f, size = 205f, turn = 8f },
                    new FindItem { art = "prop_spool", x = 320f, y = -40f, size = 180f, turn = -14f },
                    new FindItem { art = "ui_toyball", x = 335f, y = 250f, size = 120f, turn = 30f },
                    new FindItem { art = "prop_bottle", x = -345f, y = -40f, size = 185f, turn = 10f },
                    new FindItem { art = "mg_hourglass", x = -60f, y = -50f, size = 185f, turn = 74f },
                    new FindItem { art = "prop_button", x = 150f, y = -30f, size = 150f, turn = 20f },
                } } },
            { "yatak", new TaskActionDef { hint = L.N("Kara Pati'nin başını okşa."),
                spots = new[] { new Vector2(-330f, -240f) }, reach = 150f, stroke = 1300f } },

            // ---- chapter 2. From here on the pieces and their places come from Tools/scene-cut/pieces.js
            { "kapi", new TaskActionDef { hint = L.N("Anahtarı kilitte döndür."),
                spots = new[] { V(-226f, 140f) }, size = V(330f, 330f), turns = 1.5f } },
            { "mum", new TaskActionDef { hint = L.N("Dört muma da dokun."), reach = 120f, open = V(85f, 100f),
                spots = new[] { V(-12f, 275f), V(-133f, -250f), V(270f, -240f), V(407f, -115f) },
                openAt = new[] { V(-12f, 290f), V(-133f, -225f), V(270f, -212f), V(407f, -87f) } } },
            { "kavanoz", new TaskActionDef { hint = L.N("Kavanozları raflara diz."), reach = 130f,
                pieces = new[] { "cellar_jar1", "cellar_jar3", "cellar_jar5" },
                spots = new[] { V(217.5f, 282f), V(317f, 282f), V(271.5f, 176.5f) }, sizes = new[] { V(51f, 60f), V(50f, 60f), V(53f, 61f) },
                from = new[] { V(-40f, -360f), V(110f, -360f), V(260f, -360f) } } },
            { "masa", new TaskActionDef { hint = L.N("Kâğıtların üstünden geç, deste olsunlar."), reach = 120f, stroke = 80f,
                path = new[] { V(100f, 5f), V(180f, 20f), V(240f, -15f), V(320f, 5f) } } },
            { "zincir", new TaskActionDef { hint = L.N("Zincirlere ikişer kez dokun."), reach = 110f, taps = 2,
                spots = new[] { V(-308f, -175f), V(-180f, -175f) } } },
            { "daire", new TaskActionDef { hint = L.N("Dairenin çizgisini parmağınla izle."), reach = 100f, stroke = 62f,
                path = Ring(43f, -206f, 124f, 57f) } },
            { "portre", new TaskActionDef { hint = L.N("Portrenin tozunu parmağınla sil."), reach = 45f,
                spots = new[] { V(87f, 184f) }, size = V(124f, 150f) } },
            { "ayna", new TaskActionDef { hint = L.N("Üç cam parçasını aynaya yerleştir."), reach = 130f,
                pieces = new[] { "cellar_shard1", "cellar_shard2", "cellar_shard3" },
                spots = new[] { V(-100.5f, 197.5f), V(-77f, 177.5f), V(-113.5f, 145f) }, sizes = new[] { V(57f, 85f), V(60f, 115f), V(23f, 36f) },
                from = new[] { V(-40f, -360f), V(110f, -360f), V(260f, -360f) } } },

            // ---- chapter 3
            { "b_ot", new TaskActionDef { hint = L.N("Otların üstünden geç, hepsini biç."), reach = 62f,
                spots = new[] { V(-338f, -375f), V(-148f, -385f), V(45f, -390f), V(245f, -388f), V(438f, -368f) }, size = V(130f, 105f) } },
            { "b_cesme", new TaskActionDef { hint = L.N("Vanayı çevir, su aksın."),
                spots = new[] { V(88f, -112f) }, size = V(340f, 340f), turns = 2f } },
            { "b_cicek", new TaskActionDef { hint = L.N("Toprağın üç yerine dokun."), reach = 110f, open = V(46f, 80f),
                spots = new[] { V(143f, -160f), V(243f, -222f), V(343f, -160f) }, openAt = new[] { V(162f, -208f), V(243f, -208f), V(324f, -208f) } } },
            { "b_korkuluk", new TaskActionDef { hint = L.N("Şapkayı korkuluğun başına koy."), reach = 110f, open = V(64f, 72f),
                pieces = new[] { "garden_hat" }, spots = new[] { V(-72.5f, 52f) }, sizes = new[] { V(101f, 70f) },
                openAt = new[] { V(-74f, 30f) }, from = new[] { V(-150f, -330f) } } },
            { "b_bal", new TaskActionDef { hint = L.N("Kuru sarmaşığı çizgi boyunca kes."), reach = 110f, stroke = 72f,
                path = new[] { V(-240f, -235f), V(-205f, -195f), V(-165f, -230f), V(-120f, -235f), V(-85f, -190f), V(-45f, -225f) } } },
            { "b_fener", new TaskActionDef { hint = L.N("Ateşböceklerine dokun, fenerlere girsinler."), reach = 90f, open = V(41f, 62f),
                spots = new[] { V(-340f, 180f), V(-190f, 320f), V(0f, 335f), V(400f, 125f) },
                openAt = new[] { V(-89f, 165f), V(-6f, 160f), V(81f, 160f), V(164f, 165f) } } },
            { "b_kadran", new TaskActionDef { hint = L.N("Işığı dolunaya doğru çevir."),
                spots = new[] { V(292f, 19f) }, size = V(380f, 380f), start = -90f, aim = 94f } },

            // ---- chapter 4
            { "k_kopru", new TaskActionDef { hint = L.N("Üç tahtayı köprüye yerleştir."), reach = 120f, open = V(25f, 70f),
                pieces = new[] { "town_plank1", "town_plank2", "town_plank3" },
                spots = new[] { V(-333f, -232f), V(-284.5f, -220.5f), V(-236f, -232f) }, sizes = new[] { V(48f, 70f), V(49f, 55f), V(48f, 70f) },
                openAt = new[] { V(-333f, -206f), V(-284.5f, -206f), V(-236f, -206f) }, from = new[] { V(30f, -350f), V(180f, -350f), V(330f, -350f) } } },
            { "k_lamba", new TaskActionDef { hint = L.N("İki lambaya da dokun."), reach = 130f, open = V(75f, 95f),
                spots = new[] { V(-182f, 15f), V(188f, 15f) }, openAt = new[] { V(-182f, -15f), V(188f, -15f) } } },
            { "k_tezgah", new TaskActionDef { hint = L.N("Tenteyi, örtüyü ve balkabağını yerine koy."), reach = 120f,
                pieces = new[] { "town_awning", "town_cloth", "town_pumpkin" },
                spots = new[] { V(321.5f, -122f), V(323f, -247.5f), V(268f, -197.5f) }, sizes = new[] { V(217f, 76f), V(138f, 49f), V(58f, 55f) },
                from = new[] { V(85f, -385f), V(285f, -395f), V(430f, -390f) } } },
            { "k_cesme", new TaskActionDef { hint = L.N("Havuzu tıkayan üç eşyayı bul!"), back = "town_basin",
                items = new[]
                {
                    new FindItem { art = "chain", x = -225f, y = 175f, size = 165f, turn = -12f },
                    new FindItem { art = "ot_3", x = 210f, y = 175f, size = 160f, turn = -50f },
                    new FindItem { art = "kristal_2", x = -310f, y = 110f, size = 135f, turn = 14f },
                    new FindItem { art = "ag_5", x = 290f, y = 95f, size = 160f, turn = 24f },
                    new FindItem { art = "ui_coin", x = -165f, y = 115f, size = 84f },
                    new FindItem { art = "ui_coin", x = 145f, y = 125f, size = 84f, turn = 18f },
                    new FindItem { art = "feather", x = 215f, y = 62f, size = 185f, turn = 16f,
                        name = L.N("Siyah tüy"), line = L.N("Kapkara bir tüy! Bahçedeki tüylerin aynısı.") },
                    new FindItem { art = "prop_ribbon", x = -315f, y = 10f, size = 130f, turn = 30f },
                    new FindItem { art = "prop_bottle", tag = "witem_w_mektup", x = -215f, y = 45f, size = 175f, turn = -18f,
                        name = L.N("Notlu şişe"), line = L.N("Bu şişede bir not var!") },
                    new FindItem { art = "ui_redcap", x = 300f, y = -10f, size = 130f, turn = 12f },
                    new FindItem { art = "ot_3", x = -150f, y = -25f, size = 140f, turn = 70f },
                    new FindItem { art = "prop_spoon", x = 145f, y = -30f, size = 160f, turn = 40f },
                    new FindItem { art = "ag_2", x = 20f, y = -42f, size = 165f, turn = -8f,
                        name = L.N("Mor yumak"), line = L.N("Bir yumak... Üzerinde kocaman diş izleri var!") },
                    new FindItem { art = "ui_toyball", x = -245f, y = -48f, size = 105f, turn = 20f },
                    new FindItem { art = "prop_button", x = 235f, y = -55f, size = 90f },
                    new FindItem { art = "ui_coin", x = -75f, y = -70f, size = 80f, turn = -10f },
                } } },
            { "k_ev", new TaskActionDef { hint = L.N("Dört evin camlarını ov."), reach = 48f,
                spots = new[] { V(-254f, 92f), V(-128f, 82f), V(132f, 82f), V(261f, 104f) }, size = V(110f, 105f) } },
            { "k_bayrak", new TaskActionDef { hint = L.N("Bayrak ipini çatıdan çatıya çek."), reach = 110f, stroke = 70f,
                path = new[] { V(-296f, 205f), V(-200f, 188f), V(-110f, 197f), V(-45f, 228f), V(75f, 228f), V(140f, 197f), V(230f, 188f), V(302f, 205f) } } },
            { "k_saat", new TaskActionDef { hint = L.N("Kolları döndür, saat on ikiyi göstersin."),
                spots = new[] { V(0f, 0f) }, size = V(660f, 660f), turns = 1.5f } },

            // ---- chapter 5
            { "t_merdiven", new TaskActionDef { hint = L.N("Eksik basamakları yerine tak."), reach = 120f,
                pieces = new[] { "ktower_step1", "ktower_step2", "ktower_step3", "ktower_step4" },
                spots = new[] { V(-244f, -53.5f), V(-217.5f, -83.5f), V(-191.5f, -113f), V(-164f, -144.5f) }, sizes = new[] { V(56f, 25f), V(55f, 25f), V(57f, 26f), V(60f, 27f) },
                from = new[] { V(-130f, -400f), V(20f, -400f), V(170f, -400f), V(320f, -400f) } } },
            { "t_kitap", new TaskActionDef { hint = L.N("Devrilmiş kitaplara dokun."), reach = 95f, open = V(100f, 37f),
                spots = new[] { V(225f, 185f), V(330f, 118f), V(225f, 50f) }, openAt = new[] { V(277f, 184f), V(277f, 118f), V(277f, 50f) } } },
            { "t_harita", new TaskActionDef { hint = L.N("Yıldızları birleştir."), reach = 110f, stroke = 50f,
                path = new[] { V(-165f, 21f), V(-145f, -37f), V(-175f, -102f), V(-155f, -157f), V(-100f, -182f), V(-120f, -117f), V(-110f, -52f), V(-73f, -9f), V(-13f, 33f), V(15f, 73f), V(-2f, 113f), V(23f, 158f), V(35f, 198f), V(65f, 173f), V(100f, 173f), V(127f, 198f), V(137f, 153f), V(153f, 108f), V(140f, 73f), V(108f, 55f), V(112f, 3f), V(90f, -59f), V(87f, -117f), V(95f, -180f), V(27f, -184f), V(-95f, -184f) } } },
            { "t_teleskop", new TaskActionDef { hint = L.N("Merceği döndür, görüntü netleşsin."),
                spots = new[] { V(0f, 0f) }, size = V(690f, 690f), turns = 1.5f } },
            { "t_kure", new TaskActionDef { hint = L.N("Küreyi parmağınla ov."), reach = 32f,
                spots = new[] { V(345f, -80f) }, size = V(84f, 84f) } },
            { "t_kazan", new TaskActionDef { hint = L.N("Üç iksire de dokun, kazana dökülsünler."), reach = 100f,
                spots = new[] { V(-110f, -400f), V(50f, -400f), V(210f, -400f) } } },
            { "t_gecit", new TaskActionDef { hint = L.N("Geçit dairesini parmağınla çiz."), reach = 100f, stroke = 66f,
                path = Ring(0f, -293f, 126f, 56f) } },

            // ---- chapter 6
            { "d_kopru", new TaskActionDef { hint = L.N("Üç kristali köprüye yerleştir."), reach = 120f, open = V(21f, 62f),
                pieces = new[] { "realm_crystal1", "realm_crystal2", "realm_crystal3" },
                spots = new[] { V(-139f, -56.5f), V(-99f, -51.5f), V(-59f, -57f) }, sizes = new[] { V(40f, 75f), V(40f, 67f), V(40f, 74f) },
                openAt = new[] { V(-139f, -56f), V(-99f, -56f), V(-59f, -56f) }, from = new[] { V(70f, -285f), V(200f, -290f), V(320f, -290f) } } },
            { "d_fener", new TaskActionDef { hint = L.N("Üç yıldız fenere de dokun."), reach = 130f, open = V(75f, 90f),
                spots = new[] { V(-279f, -40f), V(-1f, -198f), V(385f, -198f) }, openAt = new[] { V(-279f, -55f), V(-1f, -215f), V(385f, -210f) } } },
            { "d_ayna", new TaskActionDef { hint = L.N("Her aynaya kırık parçasını tak."), reach = 120f, open = V(85f, 118f),
                pieces = new[] { "realm_shard1", "realm_shard2", "realm_shard3" },
                spots = new[] { V(-227f, 348f), V(-272f, 142.5f), V(262.5f, 303.5f) }, sizes = new[] { V(44f, 104f), V(50f, 57f), V(65f, 75f) },
                openAt = new[] { V(-243f, 345f), V(-277f, 122f), V(256f, 280f) }, from = new[] { V(70f, -285f), V(200f, -290f), V(320f, -290f) } } },
            { "d_yol", new TaskActionDef { hint = L.N("Pati izlerini tahta kadar izle."), reach = 110f, stroke = 62f,
                path = new[] { V(-288f, -363f), V(-247f, -325f), V(-192f, -288f), V(-135f, -260f), V(-80f, -240f), V(0f, -318f), V(100f, -315f), V(200f, -275f), V(252f, -235f) } } },
            { "d_yastik", new TaskActionDef { hint = L.N("Yastığı yavaşça Gölge'nin önüne bırak."), reach = 90f,
                pieces = new[] { "realm_cushion" }, spots = new[] { V(254f, -225f) }, sizes = new[] { V(156f, 57f) }, from = new[] { V(60f, -330f) } } },
            { "d_yumak", new TaskActionDef { hint = L.N("Yumağa dokun, Gölge yakalasın."), reach = 100f, inTurn = true,
                spots = new[] { V(100f, -285f), V(300f, -300f), V(60f, -325f) } } },
            { "d_kafes", new TaskActionDef { hint = L.N("Anahtarı kafesin kilidinde döndür."),
                spots = new[] { V(68f, 227f) }, size = V(330f, 330f), turns = 2f } },
        };

        /// <summary>A circle lying on the floor, once round, beginning on the left.</summary>
        static Vector2[] Ring(float x, float y, float w, float h)
        {
            var p = new Vector2[17];
            for (int i = 0; i < p.Length; i++)
            {
                float a = Mathf.PI * (1f - 2f * i / (p.Length - 1));
                p[i] = new Vector2(x + Mathf.Cos(a) * w, y + Mathf.Sin(a) * h);
            }
            return p;
        }

        public static TaskActionDef Get(string id) => all.TryGetValue(id, out var d) ? d : null;
    }
}
