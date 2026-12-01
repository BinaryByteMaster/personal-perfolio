using System;
using System.Collections.Generic;

namespace Wordbound.Core
{
    /// <summary>One character of a text room layout, resolved to a grid cell, a facing and a variant.</summary>
    public struct LayoutCell
    {
        /// <summary>The character from the layout ('#', '.', 'T'...).</summary>
        public char Symbol;
        /// <summary>Grid column. 0 is the left edge of the text.</summary>
        public int X;
        /// <summary>Grid row. 0 is the BOTTOM line of the text (south), so the text reads like a top-down map.</summary>
        public int Z;
        /// <summary>Yaw in degrees (0, 90, 180, 270). 0 faces +Z (north, away from the camera).</summary>
        public int Yaw;
        /// <summary>Small stable number (0..3) used to pick look variants so repeated tiles don't look copy-pasted.</summary>
        public int Variant;
        /// <summary>True when a floor tile belongs under this cell (every cell except walls and empty space).</summary>
        public bool NeedsFloor;

        public override string ToString() => $"'{Symbol}' ({X},{Z}) yaw {Yaw}";
    }

    /// <summary>
    /// Turns a text map into grid cells. Rooms for the scene kit are written as plain text, one character
    /// per 2 m cell, top line = north:
    /// <code>
    ///   ##T##B##
    ///   #..w...#
    ///   #.c..x.D
    ///   ########
    /// </code>
    /// This class only does the grid maths (positions, which way wall decorations face, door direction,
    /// variants). Which prefab each character becomes is decided by the Unity side (KitLegend), so this
    /// stays pure C# and unit-testable.
    /// </summary>
    public static class RoomLayout
    {
        /// <summary>Characters that are solid wall cells (h = low wall). Torches and banners are walls with a decoration on the room side.</summary>
        public const string DefaultWallSymbols = "#TBh";
        /// <summary>Characters that mean "nothing here" (outside the room).</summary>
        public const string DefaultVoidSymbols = " ";
        /// <summary>Wall-mounted pieces: they sit in a wall cell and face the nearest open cell.</summary>
        public const string DefaultWallMountSymbols = "TB";
        /// <summary>Openings in a wall line: they turn to run along the wall.</summary>
        public const string DefaultDoorSymbols = "DA";
        /// <summary>Floor furniture that should back onto a neighbouring wall (shelves, counters).</summary>
        public const string DefaultAgainstWallSymbols = "LSQ";

        public sealed class Options
        {
            public string WallSymbols = DefaultWallSymbols;
            public string VoidSymbols = DefaultVoidSymbols;
            public string WallMountSymbols = DefaultWallMountSymbols;
            public string DoorSymbols = DefaultDoorSymbols;
            public string AgainstWallSymbols = DefaultAgainstWallSymbols;
            /// <summary>Facing for free-standing pieces. 180 = towards the default camera (south).</summary>
            public int DefaultYaw = 180;
        }

        public sealed class Result
        {
            public int Width;
            public int Depth;
            public readonly List<LayoutCell> Cells = new List<LayoutCell>();
            public readonly List<string> Warnings = new List<string>();

            /// <summary>Cell lookup by grid position; '\0' when outside the map.</summary>
            public char At(int x, int z)
            {
                foreach (var c in Cells) if (c.X == x && c.Z == z) return c.Symbol;
                return '\0';
            }
        }

        /// <summary>Splits on newlines, drops fully blank leading/trailing lines, keeps inner spacing.</summary>
        public static string[] SplitRows(string text)
        {
            if (string.IsNullOrEmpty(text)) return Array.Empty<string>();
            var raw = text.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\t', ' ').Split('\n');
            int first = 0, last = raw.Length - 1;
            while (first <= last && raw[first].Trim().Length == 0) first++;
            while (last >= first && raw[last].Trim().Length == 0) last--;
            var rows = new string[Math.Max(0, last - first + 1)];
            for (int i = 0; i < rows.Length; i++) rows[i] = raw[first + i].TrimEnd();
            // Remove indentation common to every row so layouts can be indented inside code or inspectors.
            int indent = int.MaxValue;
            foreach (var r in rows)
            {
                if (r.Length == 0) continue;
                int n = 0;
                while (n < r.Length && r[n] == ' ') n++;
                indent = Math.Min(indent, n);
            }
            if (indent == int.MaxValue) indent = 0;
            for (int i = 0; i < rows.Length; i++) rows[i] = rows[i].Length >= indent ? rows[i].Substring(indent) : rows[i];
            return rows;
        }

        public static Result Parse(string text, Options options = null)
        {
            options = options ?? new Options();
            var rows = SplitRows(text);
            var result = new Result { Depth = rows.Length };
            foreach (var r in rows) result.Width = Math.Max(result.Width, r.Length);
            if (rows.Length == 0)
            {
                result.Warnings.Add("The layout is empty.");
                return result;
            }

            char Get(int x, int z)
            {
                if (x < 0 || z < 0 || x >= result.Width || z >= result.Depth) return ' ';
                var row = rows[result.Depth - 1 - z];
                return x < row.Length ? row[x] : ' ';
            }
            bool IsVoid(char c) => options.VoidSymbols.IndexOf(c) >= 0;
            bool IsWall(char c) => options.WallSymbols.IndexOf(c) >= 0;
            bool IsOpen(char c) => !IsVoid(c) && !IsWall(c) && options.DoorSymbols.IndexOf(c) < 0;

            for (int z = 0; z < result.Depth; z++)
            for (int x = 0; x < result.Width; x++)
            {
                char c = Get(x, z);
                if (IsVoid(c)) continue;

                var cell = new LayoutCell
                {
                    Symbol = c,
                    X = x,
                    Z = z,
                    Yaw = options.DefaultYaw,
                    Variant = Hash(x, z) & 3,
                    NeedsFloor = !IsWall(c),
                };

                if (options.WallMountSymbols.IndexOf(c) >= 0)
                {
                    int yaw = FaceTowards(x, z, (nx, nz) => IsOpen(Get(nx, nz)));
                    if (yaw < 0)
                        result.Warnings.Add($"'{c}' at column {x + 1}, line {result.Depth - z} has no open floor next to it, so nobody will see it.");
                    cell.Yaw = yaw < 0 ? options.DefaultYaw : yaw;
                }
                else if (options.DoorSymbols.IndexOf(c) >= 0)
                {
                    bool wallsEastWest = IsWall(Get(x - 1, z)) || IsWall(Get(x + 1, z));
                    bool wallsNorthSouth = IsWall(Get(x, z - 1)) || IsWall(Get(x, z + 1));
                    // Yaw 0: the door panel spans X and you walk through it along Z.
                    cell.Yaw = wallsNorthSouth && !wallsEastWest ? 90 : 0;
                }
                else if (options.AgainstWallSymbols.IndexOf(c) >= 0)
                {
                    // Back onto a wall: face away from the first wall neighbour found (north wall first).
                    int away = FaceAwayFrom(x, z, (nx, nz) => IsWall(Get(nx, nz)));
                    cell.Yaw = away < 0 ? options.DefaultYaw : away;
                }

                result.Cells.Add(cell);
            }
            return result;
        }

        // Neighbour order: north (+Z), east (+X), south (-Z), west (-X). Yaw of looking at each one.
        static readonly int[] Dx = { 0, 1, 0, -1 };
        static readonly int[] Dz = { 1, 0, -1, 0 };
        static readonly int[] YawOf = { 0, 90, 180, 270 };

        /// <summary>Yaw that looks at the first neighbour matching <paramref name="test"/>, preferring south (the camera side).</summary>
        public static int FaceTowards(int x, int z, Func<int, int, bool> test)
        {
            // South first so torches on a free-standing wall face the camera when both sides are open.
            foreach (int i in new[] { 2, 1, 3, 0 })
                if (test(x + Dx[i], z + Dz[i])) return YawOf[i];
            return -1;
        }

        /// <summary>Yaw that turns its back on the first neighbour matching <paramref name="test"/>.</summary>
        public static int FaceAwayFrom(int x, int z, Func<int, int, bool> test)
        {
            foreach (int i in new[] { 0, 1, 3, 2 })
                if (test(x + Dx[i], z + Dz[i])) return (YawOf[i] + 180) % 360;
            return -1;
        }

        /// <summary>Small deterministic hash so variants are stable between rebuilds.</summary>
        public static int Hash(int x, int z)
        {
            unchecked
            {
                int h = x * 73856093 ^ z * 19349663;
                h ^= h >> 13;
                h *= 0x5bd1e995;
                h ^= h >> 15;
                return h & 0x7fffffff;
            }
        }
    }
}
