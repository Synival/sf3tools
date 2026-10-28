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
    }
}
