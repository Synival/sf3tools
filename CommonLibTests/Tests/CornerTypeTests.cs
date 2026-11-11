using CommonLib.Types;

namespace CommonLib.Tests.Types {
    [TestClass]
    public class CornerTypeTests {
        [TestMethod]
        public void Rotate_RotatesProperly() {
            var tests = new List<(CornerType Corner, TextureRotateType Arg, CornerType Result)>() {
                (CornerType.TopLeft,     TextureRotateType.NoRotation,  CornerType.TopLeft),
                (CornerType.TopLeft,     TextureRotateType.Rotate90CW,  CornerType.TopRight),
                (CornerType.TopLeft,     TextureRotateType.Rotate180,   CornerType.BottomRight),
                (CornerType.TopLeft,     TextureRotateType.Rotate270CW, CornerType.BottomLeft),

                (CornerType.TopRight,    TextureRotateType.NoRotation,  CornerType.TopRight),
                (CornerType.TopRight,    TextureRotateType.Rotate90CW,  CornerType.BottomRight),
                (CornerType.TopRight,    TextureRotateType.Rotate180,   CornerType.BottomLeft),
                (CornerType.TopRight,    TextureRotateType.Rotate270CW, CornerType.TopLeft),

                (CornerType.BottomRight, TextureRotateType.NoRotation,  CornerType.BottomRight),
                (CornerType.BottomRight, TextureRotateType.Rotate90CW,  CornerType.BottomLeft),
                (CornerType.BottomRight, TextureRotateType.Rotate180,   CornerType.TopLeft),
                (CornerType.BottomRight, TextureRotateType.Rotate270CW, CornerType.TopRight),

                (CornerType.BottomLeft,  TextureRotateType.NoRotation,  CornerType.BottomLeft),
                (CornerType.BottomLeft,  TextureRotateType.Rotate90CW,  CornerType.TopLeft),
                (CornerType.BottomLeft,  TextureRotateType.Rotate180,   CornerType.TopRight),
                (CornerType.BottomLeft,  TextureRotateType.Rotate270CW, CornerType.BottomRight),
            };

            foreach (var test in tests) {
                var result = test.Corner.Rotate(test.Arg);
                Assert.AreEqual(test.Result, result, $"(Corner={test.Corner}, Arg={test.Arg})");
            }
        }

        [TestMethod]
        public void Flip_FlipsProperly() {
            var tests = new List<(CornerType Corner, TextureFlipType Arg, CornerType Result)>() {
                (CornerType.TopLeft,     TextureFlipType.NoFlip,     CornerType.TopLeft),
                (CornerType.TopLeft,     TextureFlipType.Horizontal, CornerType.TopRight),
                (CornerType.TopLeft,     TextureFlipType.Vertical,   CornerType.BottomLeft),
                (CornerType.TopLeft,     TextureFlipType.Both,       CornerType.BottomRight),

                (CornerType.TopRight,    TextureFlipType.NoFlip,     CornerType.TopRight),
                (CornerType.TopRight,    TextureFlipType.Horizontal, CornerType.TopLeft),
                (CornerType.TopRight,    TextureFlipType.Vertical,   CornerType.BottomRight),
                (CornerType.TopRight,    TextureFlipType.Both,       CornerType.BottomLeft),

                (CornerType.BottomRight, TextureFlipType.NoFlip,     CornerType.BottomRight),
                (CornerType.BottomRight, TextureFlipType.Horizontal, CornerType.BottomLeft),
                (CornerType.BottomRight, TextureFlipType.Vertical,   CornerType.TopRight),
                (CornerType.BottomRight, TextureFlipType.Both,       CornerType.TopLeft),

                (CornerType.BottomLeft,  TextureFlipType.NoFlip,     CornerType.BottomLeft),
                (CornerType.BottomLeft,  TextureFlipType.Horizontal, CornerType.BottomRight),
                (CornerType.BottomLeft,  TextureFlipType.Vertical,   CornerType.TopLeft),
                (CornerType.BottomLeft,  TextureFlipType.Both,       CornerType.TopRight),
            };

            foreach (var test in tests) {
                var result = test.Corner.Flip(test.Arg);
                Assert.AreEqual(test.Result, result, $"(Corner={test.Corner}, Arg={test.Arg})");
            }
        }
    }
}
