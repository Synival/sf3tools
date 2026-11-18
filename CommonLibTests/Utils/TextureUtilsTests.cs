using System.Numerics;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.Tests.Utils {
    [TestClass]
    public class TextureUtilsTests {
        private class TriangulateUVCoordinatesTestCase : TestCase {
            public TriangulateUVCoordinatesTestCase(CornerType corner, (float U, float V) input, (float U, float V) expected)
            : base($"{corner}: {input} => {expected}") {
                Corner   = corner;
                Input    = new Vector2(input.U, input.V);
                Expected = new Vector2(expected.U, expected.V);
            }

            public readonly CornerType Corner;
            public readonly Vector2 Input;
            public readonly Vector2 Expected;
        }

        private static void AreEqualEnough(Vector2 expected, Vector2 actual, string message) {
            if (Math.Abs(expected.X - actual.X) < 0.001f && Math.Abs(expected.Y - actual.Y) < 0.001f)
                return;
            Assert.AreEqual(expected, actual, message);
        }

        [TestMethod]
        public void DetriangulateUVCoordinates_WithTL_ExpandVertically_ProducesExpectedUVs() {
            var corner = CornerType.TopLeft;
            var testCases = new TriangulateUVCoordinatesTestCase[] {
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 0.0f), (0.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 0.0f), (1.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 1.0f), (1.0f, float.NaN)),
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 1.0f), (0.0f, 1.0f)),

                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.50f), (0.50f, 1.00f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.25f), (0.50f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.25f, 0.50f), (0.25f, 0.6667f)),
            };
            TestCase.Run(testCases, tc => AreEqualEnough(tc.Expected, TextureUtils.DetriangulateUVCoordinates(tc.Corner, true, tc.Input), tc.Name));
        }

        [TestMethod]
        public void DetriangulateUVCoordinates_WithTR_ExpandVertically_ProducesExpectedUVs() {
            var corner = CornerType.TopRight;
            var testCases = new TriangulateUVCoordinatesTestCase[] {
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 0.0f), (0.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 0.0f), (1.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 1.0f), (1.0f, 1.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 1.0f), (0.0f, float.NaN)),

                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.50f), (0.50f, 1.00f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.25f), (0.50f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.75f, 0.50f), (0.75f, 0.6667f)),
            };
            TestCase.Run(testCases, tc => AreEqualEnough(tc.Expected, TextureUtils.DetriangulateUVCoordinates(tc.Corner, true, tc.Input), tc.Name));
        }

        [TestMethod]
        public void DetriangulateUVCoordinates_WithBL_ExpandVertically_ProducesExpectedUVs() {
            var corner = CornerType.BottomLeft;
            var testCases = new TriangulateUVCoordinatesTestCase[] {
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 0.0f), (0.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 0.0f), (1.0f, float.NaN)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 1.0f), (1.0f, 1.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 1.0f), (0.0f, 1.0f)),

                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.50f), (0.50f, 0.00f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.75f), (0.50f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.25f, 0.50f), (0.25f, 0.3333f)),
            };
            TestCase.Run(testCases, tc => AreEqualEnough(tc.Expected, TextureUtils.DetriangulateUVCoordinates(tc.Corner, true, tc.Input), tc.Name));
        }

        [TestMethod]
        public void DetriangulateUVCoordinates_WithBR_ExpandVertically_ProducesExpectedUVs() {
            var corner = CornerType.BottomRight;
            var testCases = new TriangulateUVCoordinatesTestCase[] {
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 0.0f), (0.0f, float.NaN)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 0.0f), (1.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 1.0f), (1.0f, 1.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 1.0f), (0.0f, 1.0f)),

                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.50f), (0.50f, 0.00f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.75f), (0.50f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.75f, 0.50f), (0.75f, 0.3333f)),
            };
            TestCase.Run(testCases, tc => AreEqualEnough(tc.Expected, TextureUtils.DetriangulateUVCoordinates(tc.Corner, true, tc.Input), tc.Name));
        }

        [TestMethod]
        public void DetriangulateUVCoordinates_WithTL_ExpandHorizontally_ProducesExpectedUVs() {
            var corner = CornerType.TopLeft;
            var testCases = new TriangulateUVCoordinatesTestCase[] {
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 0.0f), (0.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 0.0f), (1.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 1.0f), (float.NaN, 1.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 1.0f), (0.0f, 1.0f)),

                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.50f), (1.00f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.25f, 0.50f), (0.50f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.25f), (0.6667f, 0.25f)),
            };
            TestCase.Run(testCases, tc => AreEqualEnough(tc.Expected, TextureUtils.DetriangulateUVCoordinates(tc.Corner, false, tc.Input), tc.Name));
        }

        [TestMethod]
        public void DetriangulateUVCoordinates_WithTR_ExpandHorizontally_ProducesExpectedUVs() {
            var corner = CornerType.TopRight;
            var testCases = new TriangulateUVCoordinatesTestCase[] {
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 0.0f), (0.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 0.0f), (1.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 1.0f), (1.0f, 1.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 1.0f), (float.NaN, 1.0f)),

                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.50f), (0.00f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.75f, 0.50f), (0.50f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.25f), (0.3333f, 0.25f)),
            };
            TestCase.Run(testCases, tc => AreEqualEnough(tc.Expected, TextureUtils.DetriangulateUVCoordinates(tc.Corner, false, tc.Input), tc.Name));
        }

        [TestMethod]
        public void DetriangulateUVCoordinates_WithBL_ExpandHorizontally_ProducesExpectedUVs() {
            var corner = CornerType.BottomLeft;
            var testCases = new TriangulateUVCoordinatesTestCase[] {
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 0.0f), (0.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 0.0f), (float.NaN, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 1.0f), (1.0f, 1.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 1.0f), (0.0f, 1.0f)),

                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.50f), (1.00f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.25f, 0.50f), (0.50f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.75f), (0.6667f, 0.75f)),
            };
            TestCase.Run(testCases, tc => AreEqualEnough(tc.Expected, TextureUtils.DetriangulateUVCoordinates(tc.Corner, false, tc.Input), tc.Name));
        }

        [TestMethod]
        public void DetriangulateUVCoordinates_WithBR_ExpandHorizontally_ProducesExpectedUVs() {
            var corner = CornerType.BottomRight;
            var testCases = new TriangulateUVCoordinatesTestCase[] {
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 0.0f), (float.NaN, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 0.0f), (1.0f, 0.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (1.0f, 1.0f), (1.0f, 1.0f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.0f, 1.0f), (0.0f, 1.0f)),

                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.50f), (0.00f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.75f, 0.50f), (0.50f, 0.50f)),
                new TriangulateUVCoordinatesTestCase(corner, (0.50f, 0.75f), (0.3333f, 0.75f)),
            };
            TestCase.Run(testCases, tc => AreEqualEnough(tc.Expected, TextureUtils.DetriangulateUVCoordinates(tc.Corner, false, tc.Input), tc.Name));
        }
    }
}
