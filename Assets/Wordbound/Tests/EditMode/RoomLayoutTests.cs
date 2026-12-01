using System.Linq;
using NUnit.Framework;
using Wordbound.Core;

namespace Wordbound.Tests
{
    public class RoomLayoutTests
    {
        static LayoutCell CellAt(RoomLayout.Result r, int x, int z) => r.Cells.Single(c => c.X == x && c.Z == z);

        [Test]
        public void TopLineIsNorthAndColumnsGoEast()
        {
            var r = RoomLayout.Parse("#w\n.x");
            Assert.AreEqual(2, r.Width);
            Assert.AreEqual(2, r.Depth);
            Assert.AreEqual('#', CellAt(r, 0, 1).Symbol);
            Assert.AreEqual('w', CellAt(r, 1, 1).Symbol);
            Assert.AreEqual('.', CellAt(r, 0, 0).Symbol);
            Assert.AreEqual('x', CellAt(r, 1, 0).Symbol);
        }

        [Test]
        public void SpacesAreEmptyAndRaggedRowsAreAllowed()
        {
            var r = RoomLayout.Parse("###\n#.\n  #");
            Assert.AreEqual(3, r.Width);
            Assert.AreEqual(6, r.Cells.Count);
            Assert.AreEqual('\0', r.At(2, 1));
        }

        [Test]
        public void CommonIndentationAndBlankEdgeLinesAreIgnored()
        {
            var r = RoomLayout.Parse("\n\n    ##\n    #.\n\n");
            Assert.AreEqual(2, r.Width);
            Assert.AreEqual(2, r.Depth);
            Assert.AreEqual('#', CellAt(r, 0, 1).Symbol);
        }

        [Test]
        public void WallsHaveNoFloorButEverythingElseDoes()
        {
            var r = RoomLayout.Parse("#T\n.c");
            Assert.IsFalse(CellAt(r, 0, 1).NeedsFloor);
            Assert.IsFalse(CellAt(r, 1, 1).NeedsFloor);
            Assert.IsTrue(CellAt(r, 0, 0).NeedsFloor);
            Assert.IsTrue(CellAt(r, 1, 0).NeedsFloor);
        }

        [Test]
        public void TorchOnNorthWallFacesSouthIntoTheRoom()
        {
            var r = RoomLayout.Parse("#T#\n#.#\n###");
            Assert.AreEqual(180, CellAt(r, 1, 2).Yaw);
        }

        [Test]
        public void BannerOnWestWallFacesEast()
        {
            var r = RoomLayout.Parse("###\nB.#\n###");
            Assert.AreEqual(90, CellAt(r, 0, 1).Yaw);
        }

        [Test]
        public void TorchOnSouthWallFacesNorth()
        {
            var r = RoomLayout.Parse("###\n#.#\n#T#");
            Assert.AreEqual(0, CellAt(r, 1, 0).Yaw);
        }

        [Test]
        public void BuriedTorchWarns()
        {
            var r = RoomLayout.Parse("###\n#T#\n###");
            Assert.AreEqual(1, r.Warnings.Count);
        }

        [Test]
        public void DoorInHorizontalWallSpansX()
        {
            var r = RoomLayout.Parse("#D#\n#.#");
            Assert.AreEqual(0, CellAt(r, 1, 1).Yaw);
        }

        [Test]
        public void DoorInVerticalWallTurnsNinetyDegrees()
        {
            var r = RoomLayout.Parse("#.\nD.\n#.");
            Assert.AreEqual(90, CellAt(r, 0, 1).Yaw);
        }

        [Test]
        public void ShelfBacksOntoTheWallBehindIt()
        {
            var r = RoomLayout.Parse("###\n#L#\n#..");
            // Wall to the north, so the shelf faces south.
            Assert.AreEqual(180, CellAt(r, 1, 1).Yaw);
            var west = RoomLayout.Parse("...\n#L.\n...");
            Assert.AreEqual(90, CellAt(west, 1, 1).Yaw);
        }

        [Test]
        public void VariantsAreStableAndSmall()
        {
            var a = RoomLayout.Parse("....\n....");
            var b = RoomLayout.Parse("....\n....");
            for (int i = 0; i < a.Cells.Count; i++)
            {
                Assert.AreEqual(a.Cells[i].Variant, b.Cells[i].Variant);
                Assert.That(a.Cells[i].Variant, Is.InRange(0, 3));
            }
        }

        [Test]
        public void CustomSymbolsCanBeConfigured()
        {
            var options = new RoomLayout.Options { WallSymbols = "X", WallMountSymbols = "", VoidSymbols = " " };
            var r = RoomLayout.Parse("X#", options);
            Assert.IsFalse(CellAt(r, 0, 0).NeedsFloor);
            Assert.IsTrue(CellAt(r, 1, 0).NeedsFloor);
        }

        [Test]
        public void EmptyLayoutWarns()
        {
            var r = RoomLayout.Parse("  \n ");
            Assert.AreEqual(0, r.Cells.Count);
            Assert.AreEqual(1, r.Warnings.Count);
        }
    }
}
