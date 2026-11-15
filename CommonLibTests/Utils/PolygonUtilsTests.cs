using CommonLib.SGL;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.Tests.Utils {
    [TestClass]
    public class PolygonUtilsTests {
        [TestMethod]
        public void GetTopEdgeOrientationForSGLQuad_WithForwardFacingPolygons_ProducesExpectedOrientation() {
            var v = new VECTOR[] {
                new(-1, -1,  0),
                new( 1, -1,  0),
                new( 1,  1,  0),
                new(-1,  1,  0),
            };

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.GetTopEdgeOrientationForSGLQuad(v));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[1], v[2], v[3], v[0]]));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[2], v[3], v[0], v[1]]));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[3], v[0], v[1], v[2]]));
        }

        [TestMethod]
        public void GetTopEdgeOrientationForSGLQuad_WithBackwardFacingPolygons_ProducesExpectedOrientation() {
            var v = new VECTOR[] {
                new( 1, -1,  0),
                new(-1, -1,  0),
                new(-1,  1,  0),
                new( 1,  1,  0),
            };

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.GetTopEdgeOrientationForSGLQuad(v));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[1], v[2], v[3], v[0]]));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[2], v[3], v[0], v[1]]));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[3], v[0], v[1], v[2]]));
        }

        [TestMethod]
        public void GetTopEdgeOrientationForSGLQuad_WithUpwardFacingPolygons_ProducesExpectedOrientation() {
            var v = new VECTOR[] {
                new(-1,  0,  1),
                new( 1,  0,  1),
                new( 1,  0, -1),
                new(-1,  0, -1),
            };

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.GetTopEdgeOrientationForSGLQuad(v));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[1], v[2], v[3], v[0]]));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[2], v[3], v[0], v[1]]));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[3], v[0], v[1], v[2]]));
        }

        [TestMethod]
        public void GetTopEdgeOrientationForSGLQuad_WithDownwardFacingPolygons_ProducesExpectedOrientation() {
            var v = new VECTOR[] {
                new( 1,  0,  1),
                new(-1,  0,  1),
                new(-1,  0, -1),
                new( 1,  0, -1),
            };

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.GetTopEdgeOrientationForSGLQuad(v));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[1], v[2], v[3], v[0]]));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[2], v[3], v[0], v[1]]));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[3], v[0], v[1], v[2]]));
        }

        [TestMethod]
        public void GetTopEdgeOrientationForSGLQuad_WithRightFacingPolygons_ProducesExpectedOrientation() {
            var v = new VECTOR[] {
                new(0, -1, -1),
                new(0, -1,  1),
                new(0,  1,  1),
                new(0,  1, -1),
            };

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.GetTopEdgeOrientationForSGLQuad(v));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[1], v[2], v[3], v[0]]));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[2], v[3], v[0], v[1]]));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[3], v[0], v[1], v[2]]));
        }

        [TestMethod]
        public void GetTopEdgeOrientationForSGLQuad_WithLeftFacingPolygons_ProducesExpectedOrientation() {
            var v = new VECTOR[] {
                new(0, -1,  1),
                new(0, -1, -1),
                new(0, -1, -1),
                new(0,  1,  1),
            };

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.GetTopEdgeOrientationForSGLQuad(v));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[1], v[2], v[3], v[0]]));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[2], v[3], v[0], v[1]]));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.GetTopEdgeOrientationForSGLQuad([v[3], v[0], v[1], v[2]]));
        }

        [TestMethod]
        public void GetTopEdgeOrientationForSGLTriangle_WithTop_ProducesExpectedOrientation() {
            var v = new VECTOR[][] {
                [new(-1, -1,  0), new( 1, -1,  0), new( 1,  1,  0)],
                [new(-1, -1,  0), new( 1, -1,  0), new(-1,  1,  0)],
                [new(-1, -1,  0), new( 1,  1,  0), new(-1,  1,  0)],
            };

            Assert.AreEqual(EdgeType.Top, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[0]));
            Assert.AreEqual(EdgeType.Top, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[1]));
            Assert.AreEqual(EdgeType.Top, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[2]));
        }

        [TestMethod]
        public void GetTopEdgeOrientationForSGLTriangle_WithRight_ProducesExpectedOrientation() {
            var v = new VECTOR[][] {
                [new( 1, -1,  0), new( 1,  1,  0), new(-1,  1,  0)],
                [new( 1, -1,  0), new( 1,  1,  0), new(-1, -1,  0)],
                [new( 1, -1,  0), new(-1,  1,  0), new(-1, -1,  0)],
            };

            Assert.AreEqual(EdgeType.Right, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[0]));
            Assert.AreEqual(EdgeType.Right, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[1]));
            Assert.AreEqual(EdgeType.Right, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[2]));
        }

        [TestMethod]
        public void GetTopEdgeOrientationForSGLTriangle_WithBottom_ProducesExpectedOrientation() {
            var v = new VECTOR[][] {
                [new( 1,  1,  0), new(-1,  1,  0), new(-1, -1,  0)],
                [new( 1,  1,  0), new(-1,  1,  0), new( 1, -1,  0)],
                [new( 1,  1,  0), new(-1, -1,  0), new( 1, -1,  0)],
            };

            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[0]));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[1]));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[2]));
        }

        [TestMethod]
        public void GetTopEdgeOrientationForSGLTriangle_WithLeft_ProducesExpectedOrientation() {
            var v = new VECTOR[][] {
                [new(-1,  1,  0), new(-1, -1,  0), new( 1, -1,  0)],
                [new(-1,  1,  0), new(-1, -1,  0), new( 1,  1,  0)],
                [new(-1,  1,  0), new(-1,  1,  0), new( 1,  1,  0)],
            };

            Assert.AreEqual(EdgeType.Left, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[0]));
            Assert.AreEqual(EdgeType.Left, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[1]));
            Assert.AreEqual(EdgeType.Left, PolygonUtils.GetTopEdgeOrientationForSGLTriangle(v[2]));
        }

        [TestMethod]
        public void FindEdgeForGLQuad_WithValidEdges_ReturnsExpectedEdgeTypes() {
            var indices = new int[] { 0, 1, 2, 3 };

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.FindEdgeForGLQuad(indices, 0, 1));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.FindEdgeForGLQuad(indices, 1, 2));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.FindEdgeForGLQuad(indices, 2, 3));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.FindEdgeForGLQuad(indices, 3, 0));

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.FindEdgeForGLQuad(indices, [0, 1]));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.FindEdgeForGLQuad(indices, [1, 2]));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.FindEdgeForGLQuad(indices, [2, 3]));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.FindEdgeForGLQuad(indices, [3, 0]));
        }

        [TestMethod]
        public void FindEdgeForGLQuad_WithBackwardEdges_ReturnsNull() {
            var indices = new int[] { 0, 1, 2, 3 };

            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, 1, 0));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, 2, 1));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, 3, 2));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, 0, 3));

            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, [1, 0]));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, [2, 1]));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, [3, 2]));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, [0, 3]));
        }

        [TestMethod]
        public void FindEdgeForGLQuad_WithValidEdgesAndPolyOrientation_ReturnsExpectedEdgeTypes() {
            var indices = new int[] { 0, 1, 2, 3 };

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.FindEdgeForGLQuad(indices, 0, 1, TextureRotateType.NoRotation));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.FindEdgeForGLQuad(indices, 0, 1, TextureRotateType.Rotate90CW));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.FindEdgeForGLQuad(indices, 0, 1, TextureRotateType.Rotate180));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.FindEdgeForGLQuad(indices, 0, 1, TextureRotateType.Rotate270CW));

            Assert.AreEqual(EdgeType.Top,    PolygonUtils.FindEdgeForGLQuad(indices, [0, 1], TextureRotateType.NoRotation));
            Assert.AreEqual(EdgeType.Right,  PolygonUtils.FindEdgeForGLQuad(indices, [0, 1], TextureRotateType.Rotate90CW));
            Assert.AreEqual(EdgeType.Bottom, PolygonUtils.FindEdgeForGLQuad(indices, [0, 1], TextureRotateType.Rotate180));
            Assert.AreEqual(EdgeType.Left,   PolygonUtils.FindEdgeForGLQuad(indices, [0, 1], TextureRotateType.Rotate270CW));

            // Confirm that modulo is working
            Assert.AreEqual(EdgeType.Top,    PolygonUtils.FindEdgeForGLQuad(indices, 1, 2, TextureRotateType.Rotate270CW));
            Assert.AreEqual(EdgeType.Top,    PolygonUtils.FindEdgeForGLQuad(indices, [1, 2], TextureRotateType.Rotate270CW));
        }

        [TestMethod]
        public void FindEdgeForGLQuad_WithBackwardEdgesAndPolyOrientation_ReturnsNull() {
            var indices = new int[] { 0, 1, 2, 3 };

            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, 1, 0, TextureRotateType.NoRotation));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, 1, 0, TextureRotateType.Rotate90CW));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, 1, 0, TextureRotateType.Rotate180));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, 1, 0, TextureRotateType.Rotate270CW));

            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, [1, 0], TextureRotateType.NoRotation));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, [1, 0], TextureRotateType.Rotate90CW));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, [1, 0], TextureRotateType.Rotate180));
            Assert.AreEqual(null, PolygonUtils.FindEdgeForGLQuad(indices, [1, 0], TextureRotateType.Rotate270CW));
        }

        [TestMethod]
        public void Area_WithClockwiseULSquares_ReturnExpectedArea() {
            var squareVertices = new VECTOR[] {
                new(-1, -1, 0),
                new( 1, -1, 0),
                new( 1,  1, 0),
                new(-1,  1, 0)
            };

            Assert.AreEqual(4.0f, PolygonUtils.Area(squareVertices));
            Assert.AreEqual(16.0f, PolygonUtils.Area(squareVertices.Select(x => x * 2.0f).ToArray()));
        }

        [TestMethod]
        public void Area_WithCounterClockwiseULSquares_ReturnExpectedArea() {
            var squareVertices = new VECTOR[] {
                new(-1, -1, 0),
                new(-1,  1, 0),
                new( 1,  1, 0),
                new( 1, -1, 0)
            };

            Assert.AreEqual(4.0f, PolygonUtils.Area(squareVertices));
            Assert.AreEqual(16.0f, PolygonUtils.Area(squareVertices.Select(x => x * 2.0f).ToArray()));
        }

        [TestMethod]
        public void Area_WithClockwiseURSquares_ReturnExpectedArea() {
            var squareVertices = new VECTOR[] {
                new( 1, -1, 0),
                new( 1,  1, 0),
                new(-1,  1, 0),
                new(-1, -1, 0)
            };

            Assert.AreEqual(4.0f, PolygonUtils.Area(squareVertices));
            Assert.AreEqual(16.0f, PolygonUtils.Area(squareVertices.Select(x => x * 2.0f).ToArray()));
        }

        [TestMethod]
        public void Area_WithCounterClockwiseURSquares_ReturnExpectedArea() {
            var squareVertices = new VECTOR[] {
                new( 1, -1, 0),
                new(-1, -1, 0),
                new(-1,  1, 0),
                new( 1,  1, 0)
            };

            Assert.AreEqual(4.0f, PolygonUtils.Area(squareVertices));
            Assert.AreEqual(16.0f, PolygonUtils.Area(squareVertices.Select(x => x * 2.0f).ToArray()));
        }

        [TestMethod]
        public void Area_WithAngledSquare_ReturnsExpectedValue() {
            var sq2 = (float) Math.Sqrt(2.0f) / 2.0f;
            var squareVertices = new VECTOR[] {
                new( sq2, -1,  sq2),
                new(-sq2, -1, -sq2),
                new(-sq2,  1, -sq2),
                new( sq2,  1,  sq2)
            };

            Assert.AreEqual(4.0f, PolygonUtils.Area(squareVertices), 0.001);
            Assert.AreEqual(16.0f, PolygonUtils.Area(squareVertices.Select(x => x * 2.0f).ToArray()), 0.001);
        }

        [TestMethod]
        public void Area_WithTrapezoid_ReturnExpectedArea() {
            var squareVertices = new VECTOR[] {
                new(-1, -2, 0),
                new( 1, -1, 0),
                new( 1,  2, 0),
                new(-1,  1, 0)
            };

            Assert.AreEqual(6.0f, PolygonUtils.Area(squareVertices));
        }


        [TestMethod]
        public void Area_WithWeirdQuad_ReturnExpectedArea() {
            var squareVertices = new VECTOR[] {
                new(-1, -1, -1),
                new( 1, -1, 0),
                new( 1,  1, 0),
                new(-1,  1, 0)
            };

            // TODO: Uh, maybe that's right?
            Assert.AreEqual(4.4608126f, PolygonUtils.Area(squareVertices), 0.001f);
        }

        [TestMethod]
        public void Area_WithTriangle_ReturnExpectedArea() {
            var squareVertices = new VECTOR[] {
                new(-1, -1, 0),
                new( 1, -1, 0),
                new( 1,  1, 0),
                new( 1,  1, 0) // duplicate
            };

            Assert.AreEqual(2.0f, PolygonUtils.Area(squareVertices));
        }
    }
}
