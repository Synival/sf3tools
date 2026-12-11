using System;
using CommonLib.SGL;
using CommonLib.Types;
using CommonLib.Utils;

namespace SF3.Utils {
    public static class SurfaceUtils {
        /// <summary>
        /// Corrects a bug where vertex normal components with values +0.5 or higher have their sign flipped in SF3.
        /// </summary>
        /// <param name="vec">VECTOR to correct.</param>
        /// <returns>A corrected VECTOR that shouldn't have its X or Z components with values >= 0.5.</returns>
        public static VECTOR FixPositiveOneHalfSignFlipping(VECTOR vec) {
            // 
            // Reduce the X/Z components together, then adjust the Y component to keep it normalized.
            if (vec.X.RawInt >= 0x8000 || vec.Z.RawInt >= 0x8000) {
                // X component needs more correction
                if (vec.X.RawInt > vec.Z.RawInt) {
                    var ratio = 0.5f / vec.X.Float;
                    vec.X.RawInt = 0x7FFF;
                    vec.Z.Float *= ratio;
                }
                // Z component needs more correction
                else {
                    var ratio = 0.5f / vec.Z.Float;
                    vec.Z.RawInt = 0x7FFF;
                    vec.X.Float *= ratio;
                }

                // Recalculate Y component so the vector remains normalized
                var oldY = vec.Y.Float;
                vec.Y.Float = (float) Math.Sqrt(1.0f - (vec.X.Float * vec.X.Float + vec.Z.Float * vec.Z.Float));
                if (oldY < 0.0f)
                    vec.Y.Float = -vec.Y.Float;
            }

            return vec;
        }

        public struct TileAndCorner {
            public int X;
            public int Y;
            public CornerType Corner;
        }

        public static TileAndCorner[] GetSharedTilesAtCorner(int tx, int ty, CornerType corner) {
            var tileAndCorners = new TileAndCorner[4];
            var index = 0;

            void AddTileAndCorner(int x, int y, CornerType c) {
                if (x >= 0 && y >= 0 && x < 64 && y < 64)
                    tileAndCorners[index++] = new TileAndCorner() { X = x, Y = y, Corner = c };
            }

            switch (corner) {
                case CornerType.TopLeft:
                    AddTileAndCorner(tx,     ty,     corner);
                    AddTileAndCorner(tx - 1, ty + 1, CornerType.BottomRight);
                    AddTileAndCorner(tx - 1, ty + 0, CornerType.TopRight);
                    AddTileAndCorner(tx - 0, ty + 1, CornerType.BottomLeft);
                    break;

                case CornerType.TopRight:
                    AddTileAndCorner(tx,     ty,     corner);
                    AddTileAndCorner(tx + 1, ty + 1, CornerType.BottomLeft);
                    AddTileAndCorner(tx + 1, ty + 0, CornerType.TopLeft);
                    AddTileAndCorner(tx + 0, ty + 1, CornerType.BottomRight);
                    break;

                case CornerType.BottomRight:
                    AddTileAndCorner(tx,     ty,     corner);
                    AddTileAndCorner(tx + 1, ty - 1, CornerType.TopLeft);
                    AddTileAndCorner(tx + 1, ty - 0, CornerType.BottomLeft);
                    AddTileAndCorner(tx + 0, ty - 1, CornerType.TopRight);
                    break;

                case CornerType.BottomLeft:
                    AddTileAndCorner(tx,     ty,     corner);
                    AddTileAndCorner(tx - 1, ty - 1, CornerType.TopRight);
                    AddTileAndCorner(tx - 1, ty - 0, CornerType.BottomRight);
                    AddTileAndCorner(tx - 0, ty - 1, CornerType.TopLeft);
                    break;

                default:
                    throw new ArgumentException(nameof(corner));
            }

            if (index != 4)
                Array.Resize(ref tileAndCorners, index);
            return tileAndCorners;
        }

        /// <summary>
        /// Converts a tile X coordinate and corner to a vertex coordinate.
        /// </summary>
        /// <param name="tileX">X coordinate of the requested tile.</param>
        /// <param name="corner">Corner of the tile referenced by 'tileX'.</param>
        /// <returns>A vertex X coordinate.</returns>
        public static int TileToVertexX(int tileX, CornerType corner)
            => tileX + corner.GetVertexOffsetX();

        /// <summary>
        /// Converts a tile Y coordinate and corner to a vertex coordinate.
        /// </summary>
        /// <param name="tileY">Y coordinate of the requested tile.</param>
        /// <param name="corner">Corner of the tile referenced by 'tileY'.</param>
        /// <returns>A vertex Y coordinate.</returns>
        public static int TileToVertexY(int tileY, CornerType corner)
            => tileY + corner.GetVertexOffsetY();

        private static readonly float c_180DivPi = 180.0f / (float) Math.PI;
        private static readonly float c_piDiv180 = (float) Math.PI / 180.0f;

        /// <summary>
        /// Clamps vector (like anormal) to a maximum positive/negative angle after applying a light vector.
        /// </summary>
        /// <param name="vec">Vector to clamp.</param>
        /// <param name="lightVector">Vector to apply before clamping.</param>
        /// <param name="minAngle">Minimum angle (inclusive).</param>
        /// <param name="maxAngle">Maximum angle (inclusive).</param>
        /// <returns>A vector with an angle of incidence clamped within [minAngle, maxAngle].</returns>
        public static VECTOR ClampAngleOfIncidence(VECTOR vec, VECTOR lightVector, float minAngle, float maxAngle) {
            // Get the angle.
            float dot = MathHelpers.Clamp(VECTOR.Dot(vec, lightVector), -1f, 1f);
            float currentAngle = MathHelpers.ActualMod((float) (Math.Acos(dot) * c_180DivPi), 360.0f);
            if (currentAngle >= 180.0f)
                currentAngle -= 180.0f;

            // Ignore angles already within range.
            if (currentAngle >= minAngle && currentAngle <= maxAngle)
                return vec;

            // Force into range.
            var clampedAngle = MathHelpers.Clamp(currentAngle, minAngle, maxAngle);

            // Rotate vec toward lightVector by (currentAngle - clampedAngle) degrees.
            var deltaRad = (currentAngle - clampedAngle) * c_piDiv180;
            var cosA = (float) Math.Cos(deltaRad);
            var sinA = (float) Math.Sin(deltaRad);

            var axis = VECTOR.Cross(vec, lightVector).Normalized();
            var crossAxisVec = VECTOR.Cross(axis, vec);

            var result = ((vec * cosA) + (crossAxisVec * sinA)).Normalized();
            return result;
        }
    }
}
