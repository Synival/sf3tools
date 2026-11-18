using System;
using System.Numerics;
using CommonLib.Types;

namespace CommonLib.Utils {
    public static class TextureUtils {
        private const float c_epsilon = 1e-6f;

        public static Vector2 DetriangulateUVCoordinates(CornerType rightAngleCorner, bool expandVertically, Vector2 triUV) {
            if (expandVertically) {
                switch (rightAngleCorner) {
                    case CornerType.TopRight: {
                        if (triUV.X >= -c_epsilon && triUV.X < c_epsilon)
                            return new Vector2(0.0f, (triUV.Y >= -c_epsilon && triUV.Y < c_epsilon) ? 0.0f : float.NaN);
                        return new Vector2(triUV.X, triUV.Y / triUV.X);
                    }

                    case CornerType.BottomRight: {
                        var invV = 1.0f - triUV.Y;
                        if (triUV.X >= -c_epsilon && triUV.X < c_epsilon)
                            return new Vector2(0.0f, (invV >= -c_epsilon && invV < c_epsilon) ? 1.0f : float.NaN);
                        return new Vector2(triUV.X, 1.0f - (invV / triUV.X));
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
            else {
                switch (rightAngleCorner) {
                    case CornerType.TopRight: {
                        var invU = 1.0f - triUV.X;
                        var invV = 1.0f - triUV.Y;
                        if (invV >= -c_epsilon && invV < c_epsilon)
                            return new Vector2((invU >= -c_epsilon && invU < c_epsilon) ? 1.0f : float.NaN, 1.0f);
                        return new Vector2(1.0f - (invU / invV), triUV.Y);
                    }

                    case CornerType.BottomRight: {
                        var invU = 1.0f - triUV.X;
                        if (triUV.Y >= -c_epsilon && triUV.Y < c_epsilon)
                            return new Vector2((invU >= -c_epsilon && invU < c_epsilon) ? 1.0f : float.NaN, 0.0f);
                        return new Vector2(1.0f - (invU / triUV.Y), triUV.Y);
                    }

                    case CornerType.BottomLeft: {
                        if (triUV.Y >= -c_epsilon && triUV.Y < c_epsilon)
                            return new Vector2((triUV.X >= -c_epsilon && triUV.X < c_epsilon) ? 0.0f : float.NaN, 0.0f);
                        return new Vector2(triUV.X / triUV.Y, triUV.Y);
                    }

                    case CornerType.TopLeft: {
                        var invV = 1.0f - triUV.Y;
                        if (invV >= -c_epsilon && invV < c_epsilon)
                            return new Vector2((triUV.X >= -c_epsilon && triUV.X < c_epsilon) ? 0.0f : float.NaN, 1.0f);
                        return new Vector2(triUV.X / invV, triUV.Y);
                    }

                    default:
                        throw new ArgumentException($"Unhanded {rightAngleCorner}");
                }
            }
        }
    }
}
