using System;
using System.Linq;
using CommonLib.Types;
using SF3.MPD.Interfaces;

namespace SF3.Extensions {
    public static class IMPD_FileExtensions {
        public static float GetAverageVertexHeight(this IMPD_SurfaceTile tile)
            => (float) Math.Round(CornerTypeConsts.AllCorners.Average(x => tile.GetVertexHeight(x) * 16f)) * 2f;
    }
}
