using System;
using System.Numerics;
using CommonLib.Types;

namespace CommonLib.Utils {
    public static class TextureUtils {
        private const float c_epsilon = 1e-6f;

        public static Vector2 DetriangulateUVCoordinates(CornerType rightAngleCorner, Vector2 triUV) {
            switch (rightAngleCorner) {
                case CornerType.TopRight:
                    if (triUV.X >= -c_epsilon && triUV.X < c_epsilon)
                        return new Vector2(0.0f, (triUV.Y >= -c_epsilon && triUV.Y < c_epsilon) ? 0.0f : float.NaN);
                    return new Vector2(triUV.X, triUV.Y / triUV.X);

                case CornerType.BottomRight: {
                    var invV = 1.0f - triUV.Y;
                    if (triUV.X >= -c_epsilon && triUV.X < c_epsilon)
                        return new Vector2(0.0f, (invV >= -c_epsilon && invV < c_epsilon) ? 1.0f : float.NaN);
                    return new Vector2(triUV.X, 1.0f - ((1.0f - triUV.Y) / triUV.X));
                }

                case CornerType.BottomLeft: {
                    var invU = 1.0f - triUV.X;
                    var invV = 1.0f - triUV.Y;
                    if (invU >= -c_epsilon && invU < c_epsilon)
                        return new Vector2(1.0f, (invV >= -c_epsilon && invV < c_epsilon) ? 1.0f : float.NaN);
                    return new Vector2(triUV.X, 1.0f - (invV / invU));
                }

                case CornerType.TopLeft: {
                    var invU = 1.0f - triUV.X;
                    if (invU >= -c_epsilon && invU < c_epsilon)
                        return new Vector2(1.0f, (triUV.Y >= -c_epsilon && triUV.Y < c_epsilon) ? 0.0f : float.NaN);
                    return new Vector2(triUV.X, triUV.Y / invU);
                }

                default:
                    throw new ArgumentException($"Unhanded {rightAngleCorner}");
            }
        }
    }
}
