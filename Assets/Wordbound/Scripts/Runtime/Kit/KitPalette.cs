using System;
using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>A colour for every paint slot. Themes are palettes; crates and creatures carry their own.</summary>
    [Serializable]
    public class KitPalette
    {
        public string name;
        public Color[] colors = new Color[SlotCount];

        public static readonly int SlotCount = Enum.GetValues(typeof(KitSlot)).Length;

        public KitPalette(string name, KitPalette basedOn = null)
        {
            this.name = name;
            if (basedOn != null) Array.Copy(basedOn.colors, colors, SlotCount);
        }

        public Color this[KitSlot slot]
        {
            get => colors[(int)slot];
            set => colors[(int)slot] = value;
        }

        public KitPalette Set(KitSlot slot, string hex)
        {
            colors[(int)slot] = Hex(hex);
            return this;
        }

        /// <summary>Slots that glow (flames, crystals, lava, water shimmer).</summary>
        public static bool IsEmissive(KitSlot slot) => slot == KitSlot.Glow || slot == KitSlot.Liquid;

        public static Color Hex(string hex)
        {
            if (!hex.StartsWith("#")) hex = "#" + hex;
            return ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
        }
    }

    /// <summary>Lighting mood that goes with a theme (used when the kit builds a room or a sample scene).</summary>
    public struct KitThemeMood
    {
        public Color ambientSky, ambientEquator, ambientGround;
        public Color background;
        public Color sunColor;
        public float sunIntensity;
        public Color torchLight;
        public Color fog;
        public float fogDensity;
    }

    /// <summary>
    /// Colours picked from the "Tiny Dungeon: Wordbound" concept board (v3): purple stone bricks with
    /// lighter caps, warm torch light, red/gold banners, and the five chapter dungeon looks from the
    /// Dungeon Theme Gallery. Change a hex here and run Wordbound > Scene Kit > Rebuild Kit Assets, or
    /// edit the generated materials in Assets/Wordbound/Kit/Generated/Materials directly.
    /// </summary>
    public static class KitThemes
    {
        public static readonly KitTheme[] All =
        {
            KitTheme.PurpleKeep, KitTheme.GrassCave, KitTheme.RuinTemple,
            KitTheme.LavaCanyon, KitTheme.SunkenTemple, KitTheme.DemonFortress,
        };

        static KitPalette[] _palettes;

        public static string DisplayName(KitTheme t)
        {
            switch (t)
            {
                case KitTheme.PurpleKeep: return "Purple Keep (Rest Hub)";
                case KitTheme.GrassCave: return "Grass Cave (Slime Dungeon)";
                case KitTheme.RuinTemple: return "Ruin Temple (Beastfolk)";
                case KitTheme.LavaCanyon: return "Lava Canyon (Dragon Highlands)";
                case KitTheme.SunkenTemple: return "Sunken Temple (Sunken Ruins)";
                case KitTheme.DemonFortress: return "Demon Fortress (Infernal Realm)";
                default: return t.ToString();
            }
        }

        public static KitPalette Palette(KitTheme theme)
        {
            if (_palettes == null) Build();
            return _palettes[(int)theme];
        }

        static void Build()
        {
            // Shared creature/prop defaults so themes only list what changes.
            var keep = new KitPalette("PurpleKeep")
                .Set(KitSlot.Stone, "7B5FC4").Set(KitSlot.StoneDark, "5A3F9A").Set(KitSlot.StoneLight, "A58BE6")
                .Set(KitSlot.Floor, "8A6CC0").Set(KitSlot.FloorAlt, "6E52A8")
                .Set(KitSlot.Wood, "B7763E").Set(KitSlot.WoodDark, "7A4825").Set(KitSlot.Metal, "F5C24E")
                .Set(KitSlot.Cloth, "D8344B").Set(KitSlot.ClothTrim, "F7C84F").Set(KitSlot.Accent, "B66BFF")
                .Set(KitSlot.Glow, "FFA53A").Set(KitSlot.Leaf, "5CC04A").Set(KitSlot.LeafDark, "36883A")
                .Set(KitSlot.Pot, "D9784A").Set(KitSlot.Liquid, "72D9FF")
                .Set(KitSlot.Body, "9A6BE0").Set(KitSlot.BodyLight, "D4B8FF").Set(KitSlot.BodyDark, "5B3A99")
                .Set(KitSlot.Skin, "FFD9C2").Set(KitSlot.Eye, "FFFFFF").Set(KitSlot.Pupil, "2A1838")
                .Set(KitSlot.Horn, "F3D9A4").Set(KitSlot.Gold, "F7C84F");

            var grass = new KitPalette("GrassCave", keep)
                .Set(KitSlot.Stone, "6E7F5A").Set(KitSlot.StoneDark, "4C5A3E").Set(KitSlot.StoneLight, "79C24E")
                .Set(KitSlot.Floor, "6DAF45").Set(KitSlot.FloorAlt, "5A9A3B")
                .Set(KitSlot.Cloth, "3E9B4F").Set(KitSlot.ClothTrim, "F2E26A").Set(KitSlot.Accent, "E8524A")
                .Set(KitSlot.Glow, "B8FF6A").Set(KitSlot.Leaf, "6FD35A").Set(KitSlot.LeafDark, "3E8F3A")
                .Set(KitSlot.Liquid, "6BE3C8");

            var ruin = new KitPalette("RuinTemple", keep)
                .Set(KitSlot.Stone, "C9A574").Set(KitSlot.StoneDark, "9A7A52").Set(KitSlot.StoneLight, "E8D2A2")
                .Set(KitSlot.Floor, "BE9A6A").Set(KitSlot.FloorAlt, "A3825A")
                .Set(KitSlot.Cloth, "2F8C8C").Set(KitSlot.ClothTrim, "F2C14E").Set(KitSlot.Accent, "3FB5B0")
                .Set(KitSlot.Glow, "FF9B38").Set(KitSlot.Leaf, "8BBF4A").Set(KitSlot.LeafDark, "5E8A35")
                .Set(KitSlot.Pot, "C46A3C").Set(KitSlot.Liquid, "5FD0E0");

            var lava = new KitPalette("LavaCanyon", keep)
                .Set(KitSlot.Stone, "5A3A3A").Set(KitSlot.StoneDark, "3A2426").Set(KitSlot.StoneLight, "8A5446")
                .Set(KitSlot.Floor, "6A4440").Set(KitSlot.FloorAlt, "52342F")
                .Set(KitSlot.Wood, "6B4530").Set(KitSlot.WoodDark, "3F281C").Set(KitSlot.Metal, "E0A040")
                .Set(KitSlot.Cloth, "F05A1E").Set(KitSlot.ClothTrim, "FFD24A").Set(KitSlot.Accent, "FF7A2A")
                .Set(KitSlot.Glow, "FF7A1A").Set(KitSlot.Leaf, "A35A3A").Set(KitSlot.LeafDark, "6E3A28")
                .Set(KitSlot.Liquid, "FF5A12");

            var sunken = new KitPalette("SunkenTemple", keep)
                .Set(KitSlot.Stone, "4A7FB8").Set(KitSlot.StoneDark, "325A8E").Set(KitSlot.StoneLight, "8FD6E6")
                .Set(KitSlot.Floor, "4E8FB0").Set(KitSlot.FloorAlt, "3C7598")
                .Set(KitSlot.Wood, "8A7A6A").Set(KitSlot.WoodDark, "5E5248").Set(KitSlot.Metal, "BFE8F0")
                .Set(KitSlot.Cloth, "2FB8B0").Set(KitSlot.ClothTrim, "F7E08A").Set(KitSlot.Accent, "FF7FA0")
                .Set(KitSlot.Glow, "6AF2FF").Set(KitSlot.Leaf, "3FBF8A").Set(KitSlot.LeafDark, "2A8A6A")
                .Set(KitSlot.Pot, "E89A7A").Set(KitSlot.Liquid, "45C8FF");

            var demon = new KitPalette("DemonFortress", keep)
                .Set(KitSlot.Stone, "7A2A55").Set(KitSlot.StoneDark, "4E1638").Set(KitSlot.StoneLight, "A8447A")
                .Set(KitSlot.Floor, "5E2246").Set(KitSlot.FloorAlt, "481835")
                .Set(KitSlot.Wood, "5A3040").Set(KitSlot.WoodDark, "3A1C2A").Set(KitSlot.Metal, "E0A84A")
                .Set(KitSlot.Cloth, "C21C40").Set(KitSlot.ClothTrim, "F2B84A").Set(KitSlot.Accent, "FF4F9A")
                .Set(KitSlot.Glow, "FF3F6A").Set(KitSlot.Leaf, "8A2A5A").Set(KitSlot.LeafDark, "5A1A3A")
                .Set(KitSlot.Pot, "8A3A4A").Set(KitSlot.Liquid, "FF2F58");

            _palettes = new[] { keep, grass, ruin, lava, sunken, demon };
        }

        public static KitThemeMood Mood(KitTheme theme)
        {
            switch (theme)
            {
                case KitTheme.GrassCave:
                    return MakeMood("3E5A48", "2C3F33", "1C2A22", "16241C", "FFF2C8", 0.9f, "FFC872", "1E3326", 0.012f);
                case KitTheme.RuinTemple:
                    return MakeMood("6A5A4A", "4A3E33", "2A221C", "211A14", "FFE2B0", 1.0f, "FFB25A", "2E241B", 0.010f);
                case KitTheme.LavaCanyon:
                    return MakeMood("5A2E26", "3A1E1A", "2A0E08", "1A0A08", "FFB070", 0.8f, "FF8A3A", "2A1008", 0.016f);
                case KitTheme.SunkenTemple:
                    return MakeMood("2E5A7A", "1E3E5A", "0E2238", "0A1A2E", "B8F0FF", 0.85f, "7AE8FF", "0E2A40", 0.020f);
                case KitTheme.DemonFortress:
                    return MakeMood("4A1E3E", "321430", "1A0818", "140612", "FF9AB0", 0.75f, "FF5A7A", "220818", 0.016f);
                default:
                    return MakeMood("4A3A6E", "33264F", "1E1530", "1F1433", "FFE6C8", 1.0f, "FFB45A", "1F1433", 0.008f);
            }
        }

        static KitThemeMood MakeMood(string sky, string equator, string ground, string bg, string sun, float sunIntensity,
            string torch, string fog, float fogDensity) => new KitThemeMood
        {
            ambientSky = KitPalette.Hex(sky),
            ambientEquator = KitPalette.Hex(equator),
            ambientGround = KitPalette.Hex(ground),
            background = KitPalette.Hex(bg),
            sunColor = KitPalette.Hex(sun),
            sunIntensity = sunIntensity,
            torchLight = KitPalette.Hex(torch),
            fog = KitPalette.Hex(fog),
            fogDensity = fogDensity,
        };
    }
}
