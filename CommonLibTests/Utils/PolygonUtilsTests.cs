using CommonLib.SGL;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.Tests.Utils {
    [TestClass]
    public class PolygonUtilsTests {
        [TestMethod]
        public void GetClosestWorldOrientationForSGLQuad_WithForwardFacingPolygons_ProducesExpectedOrientation() {
            var v = new VECTOR[] {
                new(-1, -1,  0),
                new( 1, -1,  0),
                new( 1,  1,  0),
                new(-1,  1,  0),
            };

            Assert.AreEqual(TextureRotateType.NoRotation,  PolygonUtils.GetClosestWorldOrientationForSGLQuad(v));
            Assert.AreEqual(TextureRotateType.Rotate90CW,  PolygonUtils.GetClosestWorldOrientationForSGLQuad([v[1], v[2], v[3], v[0]]));
            Assert.AreEqual(TextureRotateType.Rotate180,   PolygonUtils.GetClosestWorldOrientationForSGLQuad([v[2], v[3], v[0], v[1]]));
            Assert.AreEqual(TextureRotateType.Rotate270CW, PolygonUtils.GetClosestWorldOrientationForSGLQuad([v[3], v[0], v[1], v[2]]));
        }

        [TestMethod]
        public void GetClosestWorldOrientationForSGLQuad_WithUpwardFacingPolygons_ProducesExpectedOrientation() {
            var v = new VECTOR[] {
                new(-1,  0,  1),
                new( 1,  0,  1),
                new( 1,  0, -1),
                new(-1,  0, -1),
            };

            Assert.AreEqual(TextureRotateType.NoRotation,  PolygonUtils.GetClosestWorldOrientationForSGLQuad(v));
            Assert.AreEqual(TextureRotateType.Rotate90CW,  PolygonUtils.GetClosestWorldOrientationForSGLQuad([v[1], v[2], v[3], v[0]]));
            Assert.AreEqual(TextureRotateType.Rotate180,   PolygonUtils.GetClosestWorldOrientationForSGLQuad([v[2], v[3], v[0], v[1]]));
            Assert.AreEqual(TextureRotateType.Rotate270CW, PolygonUtils.GetClosestWorldOrientationForSGLQuad([v[3], v[0], v[1], v[2]]));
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
    }
}
