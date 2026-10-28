using System.Linq;
using CommonLib.SGL;
using SF3.MPD.Interfaces;
using SF3.Win.OpenGL.GLResources.MPD;
using static CommonLib.Types.CornerTypeConsts;

namespace SF3.Win.Extensions {
    public static class IMPD_SurfaceTileExtensions {
        public static VECTOR[] GetVertices(this IMPD_SurfaceTile tile) {
            const float xzOff = 16f;

            const float modelOffX = MPD_ModelResources.ModelOffsetX + xzOff;
            const float modelOffZ = MPD_ModelResources.ModelOffsetZ + xzOff;

            var heights = tile.GetVertexHeights().Select(x => x * 2.0f).ToArray();

            var xBase = (     tile.X) * 32.0f + modelOffX;
            var zBase = (63 - tile.Y) * 32.0f + modelOffZ;

            return [
                new VECTOR(xBase + (xzOff * Corner1DirX), heights[0], zBase + (xzOff * Corner1DirZ)),
                new VECTOR(xBase + (xzOff * Corner2DirX), heights[1], zBase + (xzOff * Corner2DirZ)),
                new VECTOR(xBase + (xzOff * Corner3DirX), heights[2], zBase + (xzOff * Corner3DirZ)),
                new VECTOR(xBase + (xzOff * Corner4DirX), heights[3], zBase + (xzOff * Corner4DirZ)),
            ];
        }

        public static VECTOR[] GetVerticesCcw(this IMPD_SurfaceTile tile) {
            var vertices = tile.GetVertices();
            return [
                vertices[Corner1SwappedWindingIndex],
                vertices[Corner2SwappedWindingIndex],
                vertices[Corner3SwappedWindingIndex],
                vertices[Corner4SwappedWindingIndex],
            ];
        }
    }
}