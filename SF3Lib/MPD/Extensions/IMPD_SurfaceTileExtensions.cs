using System;
using System.Linq;
using CommonLib.SGL;
using CommonLib.Types;
using SF3.MPD.Interfaces;
using static SF3.Utils.SurfaceUtils;
using static CommonLib.Types.CornerTypeConsts;

namespace SF3.MPD.Extensions {
    public static class IMPD_SurfaceTileExtensions {
        /// <summary>
        /// Gets the normal vector of the tile for the specified corner.
        /// </summary>
        /// <param name="corner">The corner of the tile whose normal vector should be retrieved.</param>
        /// <returns>A normal VECTOR.</returns>
        public static VECTOR GetVertexNormal(this IMPD_SurfaceTile tile, CornerType corner) {
            int cornerInt = (int) corner;
            if (cornerInt < 0 || cornerInt > 3)
                throw new ArgumentOutOfRangeException(nameof(corner));
            var vx = TileToVertexX(tile.X, corner);
            var vy = TileToVertexY(tile.Y, corner);
            return tile.Surface.GetVertex(vx, vy).Normal;
        }

        /// <summary>
        /// Gets normal vectors for all corners of the tile.
        /// </summary>
        /// <returns>A normal VECTOR for every corner of the tile.</returns>
        public static VECTOR[] GetVertexNormals(this IMPD_SurfaceTile tile) {
            var surface = tile.Surface;
            var x = tile.X;
            var y = tile.Y;
            return new VECTOR[] {
                surface.GetVertex(x + 0, y + 1).Normal,
                surface.GetVertex(x + 1, y + 1).Normal,
                surface.GetVertex(x + 1, y + 0).Normal,
                surface.GetVertex(x + 0, y + 0).Normal,
            };
        }

        /// <summary>
        /// Gets normal vectors for all corners of the tile in counter-clockwise order.
        /// </summary>
        /// <returns>A normal VECTOR for every corner of the tile.</returns>
        public static VECTOR[] GetVertexNormalsCcw(this IMPD_SurfaceTile tile) {
            var normals = tile.GetVertexNormals();
            return new VECTOR[] {
                normals[CornerTypeConsts.Corner1SwappedWindingIndex],
                normals[CornerTypeConsts.Corner2SwappedWindingIndex],
                normals[CornerTypeConsts.Corner3SwappedWindingIndex],
                normals[CornerTypeConsts.Corner4SwappedWindingIndex],
            };
        }

        /// <summary>
        /// Sets the normal vector of the tile for the specified corner.
        /// </summary>
        /// <param name="corner">The corner of the tile whose normal vector should be set.</param>
        /// <returns>A normal VECTOR.</returns>
        public static void SetVertexNormal(this IMPD_SurfaceTile tile, CornerType corner, VECTOR normal) {
            int cornerInt = (int) corner;
            if (cornerInt < 0 || cornerInt > 3)
                throw new ArgumentOutOfRangeException(nameof(corner));
            var vx = TileToVertexX(tile.X, corner);
            var vy = TileToVertexY(tile.Y, corner);
            tile.Surface.GetVertex(vx, vy).Normal = normal;
        }

        /// <summary>
        /// Updated the 'IsFlat' flat of a tile and simultaneously changes/fixes its heights.
        /// </summary>
        /// <param name="tile">Tile to modify.</param>
        /// <param name="value">New 'IsFlat' value.</param>
        public static void SetFlatAndUpdateHeights(this IMPD_SurfaceTile tile, bool value) {
            if (tile.IsFlat == value)
                return;

            // If flattening the tile, set heights to the lowest value.
            if (value) {
                var minHeight = tile.GetVertexHeights().Min();
                tile.IsFlat = true;
                tile.SetVertexHeights(new byte[] { minHeight, minHeight, minHeight, minHeight });
                return;
            }

            // If unflattening the tile, update its heights to its neighbors.
            // The bottom-right corner of the heightmap table determines the flattened height.
            // We're going to use that as a fallback if there's no non-flat tile to fetch here.
            var brHeight = tile.GetVertexHeight(CornerType.BottomRight);

            tile.IsFlat = false;

            // Steal heights from now-shared vertices.
            var allCorners = CornerTypeConsts.AllCorners;
            var allSharedHeights = allCorners.Select(x => tile.GetSharedVerticesAtCorner(x)).ToArray();

            var newVertexHeights = new byte[4];
            foreach (var corner in allCorners) {
                var sharedHeights = allSharedHeights[(int) corner];
                var vertex = sharedHeights.Length >= 2 ? sharedHeights[1] : (TileAndCorner?) null;
                newVertexHeights[(int) corner] = vertex.HasValue ? tile.Surface.GetTile(vertex.Value.X, vertex.Value.Y).GetVertexHeight(vertex.Value.Corner) : brHeight;
            }

            tile.SetVertexHeights(newVertexHeights);
        }

        public static VECTOR[] GetVertices(this IMPD_SurfaceTile tile, float offX, float offZ) {
            const float xzOff = 16f;

            float modelOffX = offX + xzOff;
            float modelOffZ = offZ + xzOff;

            var heights = tile.GetVertexHeights().Select(x => x * 2.0f).ToArray();

            var xBase = (     tile.X) * 32.0f + modelOffX;
            var zBase = (63 - tile.Y) * 32.0f + modelOffZ;

            return new VECTOR[] {
                new VECTOR(xBase + (xzOff * Corner1DirX), heights[0], zBase + (xzOff * Corner1DirZ)),
                new VECTOR(xBase + (xzOff * Corner2DirX), heights[1], zBase + (xzOff * Corner2DirZ)),
                new VECTOR(xBase + (xzOff * Corner3DirX), heights[2], zBase + (xzOff * Corner3DirZ)),
                new VECTOR(xBase + (xzOff * Corner4DirX), heights[3], zBase + (xzOff * Corner4DirZ)),
            };
        }

        public static VECTOR[] GetVerticesCcw(this IMPD_SurfaceTile tile, float offX, float offZ) {
            var vertices = tile.GetVertices(offX, offZ);
            return new VECTOR[] {
                vertices[Corner1SwappedWindingIndex],
                vertices[Corner2SwappedWindingIndex],
                vertices[Corner3SwappedWindingIndex],
                vertices[Corner4SwappedWindingIndex],
            };
        }
    }
}
