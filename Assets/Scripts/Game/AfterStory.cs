using UnityEngine;

namespace KaraPati
{
    /// <summary>What is left to do when the story is over: the nearest step of a friendship and the first unfinished job.
    /// It only looks, it changes nothing.</summary>
    public struct AfterStory
    {
        public enum Kind { None, Friend, Wish, Master, Tower, Album }

        public Kind kind;
        public CustomerDef who;   // Friend
        public int have, need;    // Master: the level it has now; Tower: the floor to open and its price

        /// <summary>The customer who needs the fewest points for the next step (of equals the one further on the way). Who comes only at
        /// night is named only when nobody else is left.</summary>
        public static AfterStory Friend(GameManager gm)
        {
            var best = new AfterStory();
            foreach (var c in Customers.All)
            {
                int stage = gm.FriendStage(c);
                if (stage >= c.MaxStage || gm.Level < c.unlockLevel) continue;
                var g = new AfterStory { kind = Kind.Friend, who = c, have = gm.FriendPoints(c) - c.PointsFor(stage), need = c.steps[stage] };
                if (best.who == null || Before(g, best)) best = g;
            }
            return best;
        }

        static bool Before(AfterStory a, AfterStory b)
        {
            bool night = a.who.id == Customers.NightOwl;
            if (night != (b.who.id == Customers.NightOwl)) return !night;
            int left = (a.need - a.have) - (b.need - b.have);
            return left != 0 ? left < 0 : a.have > b.have;
        }

        /// <summary>In this order: a wish that waits, the Master's levels, the tower's floors, the album.</summary>
        public static AfterStory Job(GameManager gm)
        {
            if (gm.WishChain != null) return new AfterStory { kind = Kind.Wish, have = gm.WishUnits, need = Economy.WishUnits };
            if (gm.UstaLevel < UstaLevels.Max) return new AfterStory { kind = Kind.Master, have = gm.UstaLevel };
            int floor = gm.TowerFloorsOpen;
            if (floor < Tower.Floors) return new AfterStory { kind = Kind.Tower, have = floor + 1, need = Tower.FloorPrice[floor] };
            int got = 0, all = 0;
            foreach (var s in Stickers.Sets) { got += gm.StickerCount(s); all += s.ids.Length; }
            if (got < all || gm.AnyClaimableSet) return new AfterStory { kind = Kind.Album, have = got, need = all };
            return default;
        }

        public string Text
        {
            get
            {
                switch (kind)
                {
                    case Kind.Friend: return L.F("{0} ile dostluk: {1}/{2}", who.name, have, need);
                    case Kind.Wish: return L.F("Büyük Dilek: {0}/{1}", have, need);
                    case Kind.Master: return L.F("Usta Kedi: {0}. seviye", have);
                    case Kind.Tower: return L.F("Kule: {0}. kat {1} altın", have, need);
                    case Kind.Album: return L.F("Albüm: {0}/{1}", have, need);
                    default: return "";
                }
            }
        }

        public Sprite Icon(GameManager gm)
        {
            switch (kind)
            {
                case Kind.Friend: return gm.FriendStage(who) == 0 ? ProcArt.CustomerSilhouette(who.id) : ProcArt.Customer(who.id, gm.FriendStage(who) >= who.FullLookStage);
                case Kind.Wish: return ProcArt.Item(gm.WishChain, 4);
                case Kind.Master: return ProcArt.SideCat(3, 4, gm.Cats.HasAnyMaster ? gm.Cats.MasterColor : KittenColors.Turuncu);
                case Kind.Tower: return ProcArt.TowerIcon;
                case Kind.Album: return ProcArt.AlbumIcon;
                default: return ProcArt.KaraPatiHead;
            }
        }

        /// <summary>To the window or the place where it is done.</summary>
        public void Go(GameManager gm)
        {
            switch (kind)
            {
                case Kind.Friend: gm.OpenFriendBook(who); break;
                case Kind.Wish: gm.OpenWish(); break;
                case Kind.Master: gm.OpenUstaPanel(); break;
                case Kind.Tower: gm.GoTower(have - 1); break;
                case Kind.Album: gm.OpenAlbum(); break;
            }
        }
    }
}
