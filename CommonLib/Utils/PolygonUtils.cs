using System.Linq;
using CommonLib.SGL;
using CommonLib.Types;

namespace CommonLib.Utils {
    public static class PolygonUtils {
        private static readonly VECTOR c_glWorldLeft    = new VECTOR(-1,  0,  0);
        private static readonly VECTOR c_glWorldRight   = new VECTOR( 1,  0,  0);
        private static readonly VECTOR c_glWorldUp      = new VECTOR( 0,  1,  0);
        private static readonly VECTOR c_glWorldDown    = new VECTOR( 0, -1,  0);
        private static readonly VECTOR c_glWorldBack    = new VECTOR( 0,  0,  1);
        private static readonly VECTOR c_glWorldForward = new VECTOR( 0,  0, -1);

        public static TextureRotateType GetClosestWorldOrientationForSGLQuad(VECTOR[] vertices)
            => GetClosestWorldOrientationForGLQuad(vertices.Select(x => new VECTOR(x.X, -x.Y, -x.Z)).ToArray());

        public static TextureRotateType GetClosestWorldOrientationForGLQuad(VECTOR[] vertices) {
            // Get the normalized "up" vector from the quad's left and right sides.
            VECTOR upSide1 = vertices[1] - vertices[2];
            VECTOR upSide2 = vertices[0] - vertices[3];
            var textureUp = (upSide1 + upSide2).Normalized();

            // Compare that vector with the up, right, down, and left vectors of the world
            float dotLeft    = VECTOR.Dot(textureUp, c_glWorldLeft);
            float dotRight   = VECTOR.Dot(textureUp, c_glWorldRight);
            float dotUp      = VECTOR.Dot(textureUp, c_glWorldUp);
            float dotDown    = VECTOR.Dot(textureUp, c_glWorldDown);
            float dotBack    = VECTOR.Dot(textureUp, c_glWorldBack);
            float dotForward = VECTOR.Dot(textureUp, c_glWorldForward);

            // Use whatever has the highest dot product.
            float maxDot = dotUp;
            TextureRotateType facing = TextureRotateType.NoRotation;

            if (dotRight > maxDot) {
                maxDot = dotRight;
                facing = TextureRotateType.Rotate90CW;
            }
            if (dotDown > maxDot) {
                maxDot = dotDown;
                facing = TextureRotateType.Rotate180;
            }
            if (dotLeft > maxDot) {
                maxDot = dotLeft;
                facing = TextureRotateType.Rotate270CW;
            }
            if (dotBack > maxDot) {
                maxDot = dotBack;
                facing = TextureRotateType.Rotate180;
            }
            if (dotForward > maxDot) {
                maxDot = dotForward;
                facing = TextureRotateType.NoRotation;
            }

            return facing;
        }
    }
}
