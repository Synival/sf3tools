using System.Linq;
using CommonLib.Types;
using OpenTK.Mathematics;
using SF3.MPD.Extensions;
using SF3.MPD.Interfaces;
using SF3.Win.OpenGL.GLResources.MPD;
using static CommonLib.Types.CornerTypeConsts;

namespace SF3.Win.Extensions {
    public static class IMPD_SurfaceTileExtensions {
        public static Vector3[] GetVector3Vertices(this IMPD_SurfaceTile tile) {
            const float xzOff = 16f;

            const float modelOffX = MPD_ModelResources.ModelOffsetX + xzOff;
            const float modelOffZ = MPD_ModelResources.ModelOffsetZ + xzOff;

            var heights = tile.GetVertexHeights().Select(x => x * 2.0f).ToArray();

            var xBase = (     tile.X) * 32.0f + modelOffX;
            var zBase = (63 - tile.Y) * 32.0f + modelOffZ;

            return [
                (xBase + (xzOff * Corner1DirX), heights[0], zBase + (xzOff * Corner1DirZ)),
                (xBase + (xzOff * Corner2DirX), heights[1], zBase + (xzOff * Corner2DirZ)),
                (xBase + (xzOff * Corner3DirX), heights[2], zBase + (xzOff * Corner3DirZ)),
                (xBase + (xzOff * Corner4DirX), heights[3], zBase + (xzOff * Corner4DirZ)),
            ];
        }

        public static Vector3 GetVector3Normal(this IMPD_SurfaceTile tile, CornerType corner)
            => tile.GetVertexNormal(corner).ToOpenTKVector3();

        public static Vector3[] GetVector3Normals(this IMPD_SurfaceTile tile)
            => tile.GetVertexNormals().Select(x => x.ToOpenTKVector3()).ToArray();
    }
}