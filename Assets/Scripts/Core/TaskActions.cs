using System.Collections.Generic;
using UnityEngine;

namespace KaraPati
{
    /// <summary>How the player does a story task with a finger. Tap: the "Yap" button alone does it.</summary>
    public enum TaskKind { Tap, Touch, Rub, Place, Turn, Trace, Find, Melody }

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
        public Vector2[] spots;       // Touch: places to touch. Place: the slots. Rub: the places to clean. Turn: the middle
        public float reach = 120f;    // how near the finger (or the piece) must be; never under 60 (a touch area is at least 120 wide)
        public int taps = 1;          // Touch: touches per spot
        public bool inTurn;           // Touch: one place after the other
        public Vector2 size;          // Rub: the dirty picture, or one of its places. Place: one piece. Turn: the ring
        public string[] pieces;       // Place: a picture in Rooms per piece ("item_...": a thing from the table); piece 0 then belongs to spot 0 and so on
        public Vector2[] sizes;       // Place: their sizes
        public Vector2[] openAt;      // the part of the finished picture a step brings out (none: around its spot)
        public Vector2 open;          // half the width and height of that part (none: nothing before the end)
        public float stroke;          // Rub without dirt: how far the finger strokes. Trace: how wide the picture opens behind the finger
        public Vector2[] from;        // Place: where the pieces lie at first
        public float lie;             // Place: how far they lean over while they lie there, in degrees
        public float turns;           // Turn: full circles. 0: a pointer that has to come round from "start" to "aim"
        public float start, aim;      // Turn: degrees, 0 is to the right, 90 is up
        public float soft = 14f;      // how soft the sides of that part are
        public Vector2[] path;        // Trace: the line to follow
        public bool onPoints;         // Trace: a dot on every point of the path instead of evenly spaced ones
        public int ahead;             // Trace: how many dots are shown at a time (0: all)
        public FindItem[] items;      // Find: from the bottom of the pile to the top
        public int[] tune;            // Melody: the spots in the order they sing; it starts with two notes less and grows by one
        public float zoom;            // Melody: how much nearer the scene comes while it is played (0: it stays)
        public Vector2 zoomAt;        // and the place that stays where it is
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
                spots = new[] { new Vector2(226f, 270f), new Vector2(226f, 100f) }, size = new Vector2(320f, 90f), reach = 120f,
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
                spots = new[] { V(-226.6f, 82f) }, size = V(330f, 330f), turns = 1.5f } },
            { "mum", new TaskActionDef { hint = L.N("Dört muma da dokun."), reach = 120f, open = V(85f, 100f),
                spots = new[] { V(-12f, 275f), V(-133f, -250f), V(270f, -240f), V(407f, -115f) },
                openAt = new[] { V(-12f, 290f), V(-133f, -225f), V(270f, -212f), V(407f, -87f) } } },
            { "kavanoz", new TaskActionDef { hint = L.N("Kavanozları raflara diz."), reach = 130f,
                pieces = new[] { "cellar_jar1", "cellar_jar3", "cellar_jar5" },
                spots = new[] { V(217.5f, 282f), V(317f, 282f), V(271.5f, 176.5f) }, sizes = new[] { V(51f, 60f), V(50f, 60f), V(53f, 61f) },
                from = new[] { V(-40f, -360f), V(110f, -360f), V(260f, -360f) } } },
            { "masa", new TaskActionDef { hint = L.N("Kâğıtların üstünden geç, deste olsunlar."), reach = 120f, stroke = 80f,
                path = new[] { V(100f, 5f), V(180f, 20f), V(240f, -15f), V(320f, 5f) } } },
            { "zincir", new TaskActionDef { hint = L.N("Zincirleri düşür, sonra kapağa dokun."), reach = 110f, inTurn = true,
                spots = new[] { V(-300f, -175f), V(-180f, -175f), V(-240f, -140f) } } },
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
                spots = new[] { V(88.6f, -113.5f) }, size = V(340f, 340f), turns = 2f } },
            { "b_cicek", new TaskActionDef { hint = L.N("Toprağın üç yerine dokun."), reach = 140f, open = V(22f, 80f), soft = 42f,
                spots = new[] { V(192f, -204f), V(243f, -222f), V(297f, -201f) }, openAt = new[] { V(170f, -208f), V(243f, -208f), V(316f, -208f) } } },
            { "b_korkuluk", new TaskActionDef { hint = L.N("Şapkayı korkuluğun başına koy."), reach = 110f, open = V(64f, 72f),
                pieces = new[] { "garden_hat" }, spots = new[] { V(-73f, 49.5f) }, sizes = new[] { V(100f, 74.5f) },
                openAt = new[] { V(-74f, 30f) }, from = new[] { V(-150f, -330f) } } },
            { "b_bal", new TaskActionDef { hint = L.N("Kuru sarmaşığı çizgi boyunca kes."), reach = 110f, stroke = 72f,
                path = new[] { V(-240f, -235f), V(-205f, -195f), V(-165f, -230f), V(-120f, -235f), V(-85f, -190f), V(-45f, -225f) } } },
            { "b_fener", new TaskActionDef { hint = L.N("Ateşböceklerine dokun, fenerlere girsinler."), reach = 90f, open = V(41f, 62f),
                spots = new[] { V(-370f, 40f), V(-215f, -60f), V(250f, -125f), V(415f, 45f) },
                openAt = new[] { V(-89f, 165f), V(-6f, 160f), V(81f, 160f), V(164f, 165f) } } },
            { "b_kadran", new TaskActionDef { hint = L.N("Işığı dolunaya doğru çevir."),
                spots = new[] { V(292f, 19f) }, size = V(380f, 380f), start = -90f, aim = 94f } },

            // ---- chapter 4
            { "k_kopru", new TaskActionDef { hint = L.N("Üç tahtayı köprüye yerleştir."), reach = 120f, open = V(25f, 70f),
                pieces = new[] { "town_plank1", "town_plank2", "town_plank3" },
                spots = new[] { V(-293.1f, -220.9f), V(-250.3f, -223.4f), V(-207.4f, -242.3f) }, sizes = new[] { V(49.7f, 63.4f), V(49.7f, 67.7f), V(49.7f, 74.6f) },
                openAt = new[] { V(-293.1f, -206f), V(-250.3f, -206f), V(-207.4f, -206f) }, from = new[] { V(30f, -350f), V(180f, -350f), V(330f, -350f) } } },
            { "k_lamba", new TaskActionDef { hint = L.N("İki lambaya da dokun."), reach = 130f, open = V(75f, 95f),
                spots = new[] { V(-182f, 15f), V(188f, 15f) }, openAt = new[] { V(-182f, -15f), V(188f, -15f) } } },
            { "k_tezgah", new TaskActionDef { hint = L.N("Tenteyi, örtüyü ve balkabağını yerine koy."), reach = 120f,
                pieces = new[] { "town_awning", "town_cloth", "town_pumpkin" },
                spots = new[] { V(321.5f, -122f), V(323f, -247.5f), V(268f, -197.5f) }, sizes = new[] { V(217f, 76f), V(138f, 49f), V(58f, 55f) },
                from = new[] { V(85f, -385f), V(285f, -395f), V(430f, -390f) } } },
            { "k_cesme", new TaskActionDef { hint = L.N("Havuzu tıkayan üç eşyayı bul!"), back = "town_basin",
                items = new[]
                {
                    // everything lies in the hollow: left or right of the foot, inside the rim
                    new FindItem { art = "chain", x = -205f, y = 122f, size = 105f, turn = -12f },
                    new FindItem { art = "ot_3", x = 195f, y = 118f, size = 105f, turn = -50f },
                    new FindItem { art = "kristal_2", x = -298f, y = 88f, size = 88f, turn = 14f },
                    new FindItem { art = "ag_5", x = 285f, y = 86f, size = 100f, turn = 24f },
                    new FindItem { art = "ui_coin", x = -152f, y = 62f, size = 52f },
                    new FindItem { art = "ui_coin", x = 150f, y = 66f, size = 52f, turn = 18f },
                    new FindItem { art = "feather", x = 232f, y = 40f, size = 128f, turn = 16f,
                        name = L.N("Siyah tüy"), line = L.N("Kapkara bir tüy! Bahçedeki tüylerin aynısı.") },
                    new FindItem { art = "prop_ribbon", x = -330f, y = 32f, size = 74f, turn = 30f },
                    new FindItem { art = "room_note_bottle", x = -245f, y = 34f, size = 142f, turn = -14f,
                        name = L.N("Notlu şişe"), line = L.N("Bu şişede bir not var!") },
                    new FindItem { art = "ui_redcap", x = 325f, y = 36f, size = 76f, turn = 12f },
                    new FindItem { art = "ag_2", x = 190f, y = -4f, size = 92f, turn = -8f,
                        name = L.N("Mor yumak"), line = L.N("Bir yumak... Üzerinde kocaman diş izleri var!") },
                    new FindItem { art = "ui_toyball", x = -182f, y = -6f, size = 66f, turn = 20f },
                    new FindItem { art = "prop_button", x = 262f, y = -10f, size = 46f },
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
                spots = new[] { V(225f, 185f), V(280f, 103f), V(225f, 50f) }, openAt = new[] { V(277f, 184f), V(277f, 118f), V(277f, 50f) } } },
            { "t_harita", new TaskActionDef { hint = L.N("Yıldızları birleştir."), reach = 110f, stroke = 50f,
                path = new[] { V(-164f, 21f), V(-145f, -26f), V(-163f, -74f), V(-172f, -122f), V(-156f, -162f), V(-129f, -179f), V(-101f, -186f), V(-119f, -131f), V(-113f, -88f), V(-96f, -50f), V(-68f, -18f), V(-31f, 10f), V(2f, 31f), V(31f, 68f), V(10f, 104f), V(15f, 132f), V(23f, 147f), V(38f, 194f), V(60f, 166f), V(91f, 170f), V(120f, 166f), V(145f, 198f), V(159f, 147f), V(174f, 111f), V(145f, 71f), V(117f, 52f), V(115f, 6f), V(94f, -45f), V(93f, -71f), V(87f, -127f), V(99f, -184f), V(25f, -192f), V(-101f, -186f) } } },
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
                spots = new[] { V(-119.8f, -52f), V(-83.3f, -52f), V(-46.8f, -59.2f) }, sizes = new[] { V(43.7f, 73.9f), V(43.7f, 73.9f), V(43.7f, 81.1f) },
                openAt = new[] { V(-119.8f, -56f), V(-83.3f, -56f), V(-46.8f, -56f) }, from = new[] { V(70f, -285f), V(180f, -290f), V(290f, -265f) } } },
            { "d_fener", new TaskActionDef { hint = L.N("Üç yıldız fenere de dokun."), reach = 130f, open = V(75f, 90f),
                spots = new[] { V(-279f, -40f), V(-1f, -198f), V(385f, -198f) }, openAt = new[] { V(-279f, -55f), V(-1f, -215f), V(385f, -210f) } } },
            { "d_ayna", new TaskActionDef { hint = L.N("Her aynaya kırık parçasını tak."), reach = 120f, open = V(85f, 118f),
                pieces = new[] { "realm_shard1", "realm_shard2", "realm_shard3" },
                spots = new[] { V(-227f, 348f), V(-272f, 142.5f), V(262.5f, 303.5f) }, sizes = new[] { V(44f, 104f), V(50f, 57f), V(65f, 75f) },
                openAt = new[] { V(-243f, 345f), V(-277f, 122f), V(256f, 280f) }, from = new[] { V(70f, -266f), V(200f, -285f), V(320f, -290f) } } },
            { "d_yol", new TaskActionDef { hint = L.N("Pati izlerini tahta kadar izle."), reach = 110f, stroke = 62f,
                path = new[] { V(-288f, -363f), V(-247f, -325f), V(-192f, -288f), V(-135f, -260f), V(-80f, -240f), V(0f, -318f), V(100f, -315f), V(200f, -275f), V(252f, -235f) } } },
            { "d_yastik", new TaskActionDef { hint = L.N("Yastığı tahta, Gölge'nin altına koy."), reach = 90f,
                pieces = new[] { "realm_cushion" }, spots = new[] { V(252.6f, -165f) }, sizes = new[] { V(163f, 65.9f) }, from = new[] { V(60f, -265f) } } },
            { "d_yumak", new TaskActionDef { hint = L.N("Yumağa dokun, Gölge yakalasın."), reach = 100f, inTurn = true,
                spots = new[] { V(100f, -285f), V(300f, -300f), V(60f, -325f) } } },
            { "d_kafes", new TaskActionDef { hint = L.N("Anahtarı kafesin kilidinde döndür."),
                spots = new[] { V(68f, 227f) }, size = V(330f, 330f), turns = 2f } },

            // ---- chapter 7
            { "l_tabela", new TaskActionDef { hint = L.N("Tabelayı çevir, ok denizi göstersin."),
                spots = new[] { V(-329f, 27f) }, size = V(330f, 330f), start = -52f, aim = 0f } },
            { "l_fener", new TaskActionDef { hint = L.N("Üç iskele fenerine de dokun."), reach = 110f, open = V(46f, 62f),
                spots = new[] { V(237f, -28f), V(330f, -28f), V(425f, -28f) } } },
            { "l_postane", new TaskActionDef { hint = L.N("Kayıp üç mektubu bul!"), back = "post_office",
                items = new[]
                {
                    new FindItem { art = "room_find_letter_moon", x = -30f, y = -166f, size = 154.5f,
                        name = L.N("Ay mühürlü"), line = L.N("Çekmecede bir mektup! Mührü ay şeklinde.") },
                    new FindItem { art = "room_post_drawer", x = -33.5f, y = -215f, size = 233f },
                    new FindItem { art = "room_find_letter_shell", x = 315.6f, y = -35.2f, size = 138.3f,
                        name = L.N("Kabuk mühürlü"), line = L.N("Paketin altına kaymış! Mührü deniz kabuğu.") },
                    new FindItem { art = "room_post_parcel", x = 227f, y = -31.5f, size = 146f },
                    new FindItem { art = "room_find_letter_soot", x = -335f, y = -339.7f, size = 146.4f,
                        name = L.N("İsli mektup"), line = L.N("Bu, bacadan şömineye düşmüş. Her yeri is!") },
                } } },
            { "l_mektup", new TaskActionDef { hint = L.N("Üç mektubu panoya as."), reach = 100f,
                pieces = new[] { "harbor_letter1", "harbor_letter2", "harbor_letter3" },
                spots = new[] { V(75.2f, 34.3f), V(118.4f, 34.3f), V(96.8f, 0.6f) }, sizes = new[] { V(38.9f, 32.1f), V(38.9f, 32.1f), V(38.9f, 32.1f) },
                from = new[] { V(-20f, -400f), V(130f, -400f), V(280f, -400f) } } },
            { "l_cam", new TaskActionDef { hint = L.N("Buğulu camı parmağınla sil."), reach = 34f,
                spots = new[] { V(-174f, 28f) }, size = V(88f, 84f) } },
            { "l_ag", new TaskActionDef { hint = L.N("Işıklı yolu izle, düğümler çözülsün."), reach = 110f, stroke = 72f,
                path = new[] { V(-330f, -250f), V(-305f, -335f), V(-262f, -262f), V(-215f, -335f), V(-175f, -250f) } } },
            { "l_tekne", new TaskActionDef { hint = L.N("Sepeti, feneri ve yastığı tekneye koy."), reach = 110f,
                pieces = new[] { "harbor_basket", "harbor_lantern", "harbor_cushion" },
                open = V(40f, 40f),
                spots = new[] { V(221.3f, -238f), V(273.2f, -241.4f), V(383.8f, -245.7f) }, sizes = new[] { V(68f, 67f), V(29.4f, 49f), V(69.2f, 32.8f) },
                from = new[] { V(-110f, -400f), V(30f, -400f), V(170f, -405f) } } },

            // ---- chapter 8
            { "y_baglama", new TaskActionDef { hint = L.N("Halatı kazığa kadar götür, sıkıca bağla."), reach = 110f, stroke = 50f, ahead = 3,
                path = new[] { V(235f, -300f), V(200f, -343f), V(155f, -373f), V(105f, -386f), V(45f, -384f), V(5f, -355f), V(50f, -340f), V(90f, -365f), V(60f, -400f) } } },
            { "y_yelken", new TaskActionDef { hint = L.N("Mor kumaşı yelkenin deliğine yama."), reach = 110f,
                pieces = new[] { "wreck_patch" }, spots = new[] { V(404f, -190.5f) }, sizes = new[] { V(76f, 75f) }, from = new[] { V(-70f, -300f) } } },
            { "y_pusula", new TaskActionDef { hint = L.N("Kırmızı ucu fenere doğru çevir."),
                spots = new[] { V(2.5f, -40f) }, size = V(620f, 620f), start = -150f, aim = 51f } },
            { "y_defter", new TaskActionDef { hint = L.N("Deftere dokun, sayfaları çevir."), reach = 110f, taps = 3,
                spots = new[] { V(-219f, 78f) } } },
            { "y_durbun", new TaskActionDef { hint = L.N("Dürbünün camını parmağınla sil."), reach = 30f,
                spots = new[] { V(-193f, -62f) }, size = V(70f, 74f) } },
            { "y_sandik", new TaskActionDef { hint = L.N("Sandığın kilidine üç kez dokun."), reach = 110f, taps = 3,
                spots = new[] { V(66f, 20f) } } },
            { "y_taslar", new TaskActionDef { hint = L.N("Taştan taşa zıpla, fenere var."), reach = 100f, stroke = 60f, onPoints = true,
                path = new[] { V(95f, -262f), V(140f, -210f), V(192f, -152f), V(223f, -93f), V(237f, -35f), V(257f, 16f), V(291f, 59f), V(300f, 100f) } } },

            // ---- chapter 9
            { "f_yosun", new TaskActionDef { hint = L.N("Yosunu parmağınla sıyır."), reach = 48f,
                spots = new[] { V(-170f, -285f) }, size = V(170f, 205f) } },
            { "f_basamak", new TaskActionDef { hint = L.N("Eksik basamakları yerine tak."), reach = 110f,
                pieces = new[] { "lighthouse_step", "lighthouse_step", "lighthouse_step" },
                spots = new[] { V(66.4f, -312.7f), V(103.2f, -283.6f), V(139f, -253.6f) }, sizes = new[] { V(76.5f, 25.2f), V(76.5f, 25.2f), V(76.5f, 25.2f) },
                from = new[] { V(-215f, -378f), V(-92f, -378f), V(85f, -378f) } } },
            { "f_perde", new TaskActionDef { hint = L.N("Perdeyi parmağınla yana çek."), reach = 130f, stroke = 125f,
                path = new[] { V(-65f, 20f), V(-150f, 20f), V(-235f, 20f) } } },
            { "f_foto", new TaskActionDef { hint = L.N("Yarım fotoğrafı ötekinin yanına koy."), reach = 75f,
                pieces = new[] { "lighthouse_photo" }, spots = new[] { V(56.7f, 41.9f) }, sizes = new[] { V(49.4f, 82.3f) }, from = new[] { V(62f, -418f) } } },
            { "f_lamba", new TaskActionDef { hint = L.N("Merceği, fitili ve yağı bul!"), back = "feri_room",
                items = new[]
                {
                    new FindItem { art = "room_find_lens", x = -28.5f, y = 319.3f, size = 92.2f,
                        name = L.N("Mercek"), line = L.N("Mercek! Işığı uzaklara bu taşır.") },
                    new FindItem { art = "room_find_wick", x = 79.7f, y = -31.3f, size = 89.5f,
                        name = L.N("İpek fitil"), line = L.N("İpek fitil dikiş sepetinin yanındaymış.") },
                    new FindItem { art = "room_find_oil", x = 22.8f, y = -377.2f, size = 111.3f,
                        name = L.N("Yağ şişesi"), line = L.N("Yağ da burada. Artık lamba yanabilir!") },
                } } },
            { "f_yak", new TaskActionDef { hint = L.N("Lambaya üç kez dokun, ışık büyüsün."), reach = 130f, taps = 3,
                spots = new[] { V(0f, 298f) } } },
            { "f_isik", new TaskActionDef { hint = L.N("Işığı sola, limana doğru çevir."),
                spots = new[] { V(0f, 298f) }, size = V(330f, 330f), start = 25f, aim = -170f } },

            // ---- chapter 10
            { "u_lamba", new TaskActionDef { hint = L.N("Üç okuma lambasına da dokun."), reach = 75f, open = V(60f, 135f),
                spots = new[] { V(-156f, 214f), V(-36f, 214f), V(83f, 214f) }, openAt = new[] { V(-156f, 242f), V(-36f, 242f), V(83f, 242f) } } },
            { "u_kitap", new TaskActionDef { hint = L.N("Üç kitabı raftaki boşluğa koy."), reach = 100f,
                pieces = new[] { "library_book_moon", "library_book_star", "library_book_leaf" },
                spots = new[] { V(-36.4f, 120.3f), V(-5.8f, 120.3f), V(24.7f, 120.3f) }, sizes = new[] { V(30f, 68.8f), V(30f, 68.8f), V(30f, 68.8f) },
                from = new[] { V(230f, -350f), V(310f, -355f), V(390f, -350f) } } },
            { "u_dolap", new TaskActionDef { hint = L.N("Kadranı çevir, altın uç yukarı gelsin."),
                spots = new[] { V(0f, 0f) }, size = V(690f, 690f), start = -140f, aim = 90f } },
            { "u_parca", new TaskActionDef { hint = L.N("Sayfanın üç parçasını bul!"), back = "spark_corner",
                items = new[]
                {
                    new FindItem { art = "room_find_page_frog", x = 34.2f, y = -231.1f, size = 87.8f, turn = -8f,
                        name = L.N("Kurbağalı"), line = L.N("Yanık bir köşe. Üstünde küçük bir kurbağa var!") },
                    new FindItem { art = "room_find_spark_cushion", x = -31.5f, y = -245.5f, size = 145f },
                    new FindItem { art = "room_find_page_crown", x = 292f, y = -125.4f, size = 78.7f, turn = 7f,
                        name = L.N("Taçlı"), line = L.N("Bir parça daha! Bunda bir taç var.") },
                    new FindItem { art = "room_find_spark_box", x = 251.5f, y = -167.5f, size = 251f },
                    new FindItem { art = "room_find_page_clock", x = -119.6f, y = 54.4f, size = 79.7f, turn = -4f,
                        name = L.N("Saatli"), line = L.N("Saat tam on iki. Gece yarısı!") },
                    new FindItem { art = "room_find_spark_book", x = -107.5f, y = 114f, size = 175f },
                } } },
            { "u_dikis", new TaskActionDef { hint = L.N("Işıklı yolu izle, yırtıkları dik."), reach = 90f, ahead = 3, stroke = 46f,
                path = new[]
                {
                    V(144f, 397.1f), V(131.7f, 314.8f), V(150.2f, 218.8f), V(214.7f, 167.3f), V(306.6f, 169.4f), V(378.6f, 165.3f),
                    V(364.8f, -177.6f), V(271.6f, -165.3f), V(173.5f, -174.9f), V(152.2f, -257.2f), V(147.4f, -346.3f), V(147.4f, -395.7f),
                    V(-134.4f, -394.3f), V(-126.2f, -305.2f), V(-146.8f, -228.4f), V(-209.2f, -179.7f), V(-305.2f, -166f), V(-379.9f, -166.7f)
                } } },
            { "u_is", new TaskActionDef { hint = L.N("Yazının üstündeki isi parmağınla sil."), reach = 50f,
                spots = new[] { V(-216f, -119f), V(0f, -119f), V(216f, -119f) }, size = V(210f, 70f) } },
            { "u_harita", new TaskActionDef { hint = L.N("Üç ayracı çerçeveye yan yana koy."), reach = 100f,
                pieces = new[] { "library_map_1", "library_map_2", "library_map_3" },
                spots = new[] { V(-326.9f, 133.7f), V(-292.6f, 133.6f), V(-256.7f, 133.8f) }, sizes = new[] { V(42.6f, 67.9f), V(40.6f, 67.7f), V(41.1f, 67.7f) },
                from = new[] { V(185f, -350f), V(297f, -355f), V(409f, -350f) }, lie = 70f } },

            // ---- chapter 11
            { "g_saz", new TaskActionDef { hint = L.N("Sazları parmağınla iki yana aç."), reach = 110f, stroke = 120f,
                path = new[] { V(-355f, -440f), V(-352f, -370f), V(-368f, -300f), V(-350f, -230f), V(-362f, -165f) } } },
            { "g_nilufer", new TaskActionDef { hint = L.N("Dört nilüfere de dokun, açsınlar."), reach = 85f, open = V(49f, 60f),
                spots = new[] { V(-197f, -203f), V(-95f, -208f), V(146f, -205f), V(243f, -203f) } } },
            { "g_tas", new TaskActionDef { hint = L.N("Taştaki yosunu parmağınla sil."), reach = 50f,
                spots = new[] { V(-245f, -22f) }, size = V(150f, 165f) } },
            { "g_koro", new TaskActionDef { hint = L.N("Kurbağaları dinle, sonra aynı sırayla dokun."), reach = 95f, tune = new[] { 0, 2, 1, 2 },
                spots = new[] { V(-138f, -300f), V(4f, -294f), V(143f, -297f) } } },
            { "g_malzeme", new TaskActionDef { hint = L.N("Üç malzemeyi kazana at."), reach = 100f,
                pieces = new[] { "item_sihir_3", "item_sihir_2", "item_ot_4" },
                spots = new[] { V(295f, -262f), V(344f, -255f), V(393f, -262f) }, sizes = new[] { V(80f, 80f), V(80f, 80f), V(80f, 80f) },
                from = new[] { V(-110f, -75f), V(-15f, -75f), V(165f, -75f) } } },
            { "g_kazan", new TaskActionDef { hint = L.N("Kepçeyi kazanın içinde döndür."),
                spots = new[] { V(0f, 0f) }, size = V(560f, 560f), turns = 2f } },
            { "g_damla", new TaskActionDef { hint = L.N("Prens'e üç kez dokun, iksir damlasın."), reach = 120f, taps = 3,
                spots = new[] { V(71f, -390f) } } },

            // ---- chapter 12
            { "s_mum", new TaskActionDef { hint = L.N("Üç mumu avizeye yerleştir."), reach = 100f,
                pieces = new[] { "ballroom_candle1", "ballroom_candle2", "ballroom_candle3" },
                spots = new[] { V(-96f, 274.8f), V(0.8f, 270.3f), V(96f, 273.2f) }, sizes = new[] { V(45.6f, 55.3f), V(45.6f, 46.4f), V(45.6f, 52.1f) },
                from = new[] { V(-360f, -190f), V(-275f, -195f), V(-190f, -190f) } } },
            { "s_avize", new TaskActionDef { hint = L.N("Üç muma da dokun, yansınlar."), reach = 75f, open = V(47f, 110f),
                spots = new[] { V(-96f, 290f), V(0f, 288f), V(96f, 290f) }, openAt = new[] { V(-96f, 300f), V(0f, 300f), V(96f, 300f) } } },
            { "s_saat", new TaskActionDef { hint = L.N("Kurma anahtarını saatte döndür."),
                spots = new[] { V(-26f, 39f) }, size = V(360f, 360f), turns = 2f } },
            { "s_vestiyer", new TaskActionDef { hint = L.N("Balodan kalan üç eşyayı bul!"), back = "cloakroom",
                items = new[]
                {
                    new FindItem { art = "room_find_cloak_invitation", x = -326.2f, y = 7.2f, size = 84.1f, turn = 5f,
                        name = L.N("Davetiye"), line = L.N("Davetiyede şu yazıyor: 'Göletin küçük kurbağasına.'") },
                    new FindItem { art = "room_find_cloak_pocket", x = -323f, y = -26f, size = 82f },
                    new FindItem { art = "room_find_cloak_shoe", x = 18.7f, y = -410.9f, size = 122f,
                        name = L.N("Tokalı pabuç"), line = L.N("Koca tokalı bir pabuç! İçinde su yosunu var.") },
                    new FindItem { art = "room_find_cloak_key", x = 385.6f, y = 95f, size = 102.9f,
                        name = L.N("Küçük anahtar"), line = L.N("Minik bir anahtar. Üstünde 'oylar' yazıyor.") },
                    new FindItem { art = "room_find_cloak_hook", x = 383.5f, y = 140.5f, size = 33f },
                } } },
            { "s_foto", new TaskActionDef { hint = L.N("Resmin tozunu parmağınla sil."), reach = 38f,
                spots = new[] { V(286f, 43f) }, size = V(150f, 148f) } },
            { "s_oy", new TaskActionDef { hint = L.N("Işıklı yolu izle, kurdele çözülsün."), reach = 100f,
                path = new[] { V(128f, -310f), V(160f, -314f), V(194f, -322f), V(240f, -316f), V(262f, -306f), V(238f, -350f), V(194f, -330f), V(152f, -352f) } } },
            { "s_tac", new TaskActionDef { hint = L.N("Tacı Prens'in başına koy."), reach = 90f,
                pieces = new[] { "ballroom_crown" }, spots = new[] { V(64.5f, -334f) }, sizes = new[] { V(38f, 26f) }, from = new[] { V(435f, -405f) } } },
            { "s_vals", new TaskActionDef { hint = L.N("Aynı ezgi! Kurbağaları dinle, sonra sırayla dokun."), reach = 95f, tune = new[] { 0, 2, 1, 2, 0 },
                spots = new[] { V(-312f, -335f), V(-225f, -335f), V(-138f, -335f) }, zoom = 1.45f, zoomAt = V(-225f, -335f) } },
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
