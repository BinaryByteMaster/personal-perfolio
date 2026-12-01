using System;
using System.Collections.Generic;
using UnityEngine;
using Wordbound.Core;

namespace Wordbound.Kit
{
    /// <summary>One kit piece to place for a layout character, relative to the cell (rotated by the cell's yaw).</summary>
    public struct KitPlacement
    {
        public string pieceId;
        public Vector3 offset;
        public float yawOffset;

        public KitPlacement(string id, Vector3 offset = default, float yawOffset = 0f)
        {
            pieceId = id;
            this.offset = offset;
            this.yawOffset = yawOffset;
        }
    }

    /// <summary>
    /// What each character in a text room layout turns into. Some characters depend on the theme
    /// ('w' is a Wood Crate in the Grass Cave but a Coral Crate in the Sunken Temple; 'e' is a slime in
    /// chapter 1 and an imp in chapter 5).
    ///
    /// <code>
    ///  Walls          #  wall block        h  low wall (use it on the south edge so the camera can see in)
    ///                 T  wall + torch      B  wall + banner
    ///                 D  doorway + door    A  open doorway      c  cover wall    C  cover block
    ///  Floors         .  floor tile        ,  cracked tile      :  wooden floor  ~  pool (water/lava)
    ///                 ^  stairs (up to +Z) =  raised platform   (space) nothing
    ///  Structure      P  pillar            u  rubble            b  brazier       g  glow crystal
    ///  Decor          p  potted plant      d  theme decor       r  rug           o  round rug   l  barrel
    ///  Rest hub       f  healing fountain  L  bookshelf         R  reading desk  S  shop counter
    ///                 Q  pet station       s  sofa              n  Contract Demon
    ///  Crates         w  theme crate       x  XP box            k  word chest
    ///  Creatures      @  player start      e  minion            E  elite         K  boss
    /// </code>
    /// </summary>
    public static class KitLegend
    {
        public const string Help =
            "#=wall  h=low wall  T=wall+torch  B=wall+banner  D=door  A=archway  c=cover wall  C=cover block\n" +
            ".=floor  ,=cracked  :=wood floor  ~=pool  ^=stairs  ==platform  space=nothing\n" +
            "P=pillar  u=rubble  b=brazier  g=crystal  p=plant  d=theme decor  r=rug  o=round rug  l=barrel\n" +
            "f=fountain  L=bookshelf  R=reading desk  S=shop  Q=pet station  s=sofa  n=Contract Demon\n" +
            "w=theme crate  x=XP box  k=word chest  @=player start  e=minion  E=elite  K=boss";

        /// <summary>Layout characters that are a floor piece themselves (no default tile under them).</summary>
        public const string FloorSymbols = ".,:~^=";

        static readonly Vector3 Face = new Vector3(0f, 0f, KitGrid.Half);

        /// <summary>Pieces for a symbol. Empty list = unknown symbol.</summary>
        public static List<KitPlacement> Resolve(char symbol, KitTheme theme, int variant)
        {
            var list = new List<KitPlacement>();
            void P(string id, Vector3 offset = default, float yaw = 0f) => list.Add(new KitPlacement(id, offset, yaw));

            switch (symbol)
            {
                case '#': P("wall_block"); break;
                case 'h': P("wall_block_low"); break;
                case 'T': P("wall_block"); P("torch_wall", Face); break;
                case 'B': P("wall_block"); P("banner", Face); break;
                case 'D': P("wall_doorway"); P("door"); break;
                case 'A': P("wall_doorway"); break;
                case 'c': P("cover_wall"); break;
                case 'C': P("cover_block"); break;

                case '.': P("floor_tile"); break;
                case ',': P("floor_tile_cracked"); break;
                case ':': P("floor_planks"); break;
                case '~': P("floor_pool"); break;
                case '^': P("floor_stairs"); break;
                case '=': P("floor_platform"); break;

                case 'P': P("pillar"); break;
                case 'u': P("rubble"); break;
                case 'b': P("brazier"); break;
                case 'g': P("glow_crystal"); break;
                case 'p': P("plant_potted"); break;
                case 'd': P(ThemeDecor(theme)); break;
                case 'r': P("rug"); break;
                case 'o': P("rug_round"); break;
                case 'l': P("barrel"); break;

                case 'f': P("healing_fountain"); break;
                case 'L': P("bookshelf"); break;
                case 'R': P("reading_desk"); break;
                case 'S': P("shop_counter"); break;
                case 'Q': P("pet_station"); break;
                case 's': P("sofa"); break;
                case 'n': P("contract_demon"); break;

                case 'w': P(ThemeCrate(theme, variant)); break;
                case 'x': P("xp_box"); break;
                case 'k': P("word_chest"); break;

                case '@': P("player_start", default, 180f); break; // face north, into the room
                case 'e': P(Minion(theme, variant)); break;
                case 'E': P(Elite(theme)); break;
                case 'K': P(Boss(theme)); break;
            }
            return list;
        }

        /// <summary>The floor to put under a non-floor symbol (crates, enemies...).</summary>
        public static string DefaultFloor(LayoutCell cell) =>
            RoomLayout.Hash(cell.X * 7 + 3, cell.Z * 13 + 1) % 11 == 0 ? "floor_tile_cracked" : "floor_tile";

        public static string ThemeCrate(KitTheme theme, int variant)
        {
            switch (theme)
            {
                case KitTheme.RuinTemple: return "crate_stone";
                case KitTheme.LavaCanyon: return variant == 3 ? "crate_gold" : "crate_reinforced";
                case KitTheme.SunkenTemple: return variant == 3 ? "crate_frozen" : "crate_coral";
                case KitTheme.DemonFortress: return variant == 3 ? "crate_crystal" : "crate_infernal";
                default: return "crate_wood";
            }
        }

        public static string ThemeDecor(KitTheme theme)
        {
            switch (theme)
            {
                case KitTheme.GrassCave: return "mushrooms";
                case KitTheme.RuinTemple: return "urn";
                case KitTheme.LavaCanyon: return "rock_spire";
                case KitTheme.SunkenTemple: return "coral";
                case KitTheme.DemonFortress: return "rune_circle";
                default: return "plant_potted";
            }
        }

        public static string Minion(KitTheme theme, int variant)
        {
            switch (theme)
            {
                case KitTheme.RuinTemple: return "beast_cat";
                case KitTheme.LavaCanyon: return "dragonkin";
                case KitTheme.SunkenTemple: return variant % 2 == 0 ? "octo" : "sea_biter";
                case KitTheme.DemonFortress: return "imp";
                default:
                    string[] slimes = { "slime", "slime_fire", "slime_ice", "slime_poison" };
                    return slimes[variant & 3];
            }
        }

        public static string Elite(KitTheme theme)
        {
            switch (theme)
            {
                case KitTheme.LavaCanyon: return "wyrm";
                case KitTheme.SunkenTemple: return "sea_biter";
                case KitTheme.DemonFortress: return "dragonkin";
                case KitTheme.GrassCave: return "slime_gold";
                default: return "beast_brute";
            }
        }

        public static string Boss(KitTheme theme)
        {
            switch (theme)
            {
                case KitTheme.RuinTemple: return "brute_chief";
                case KitTheme.LavaCanyon: return "wyrm_elder";
                case KitTheme.SunkenTemple: return "kraken";
                case KitTheme.DemonFortress: return "demon_lord";
                default: return "slime_king";
            }
        }
    }
}
