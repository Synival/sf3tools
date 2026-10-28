using System;
using System.Linq;
using CommonLib.SGL;
using CommonLib.Types;

namespace CommonLib.Utils {
    public static class VectorUtils {
        public static VECTOR GetTriangleNormal(VECTOR[] Vertices) {
            return VECTOR.Cross(
                Vertices[2] - Vertices[0],
                Vertices[1] - Vertices[0]
            ).Normalized();
        }

        public static VECTOR GetQuadTriangleNormal(VECTOR[] vertices, CornerType corner)
            => GetQuadTriangleNormal(vertices, (int) corner);

        public static VECTOR GetQuadTriangleNormal(VECTOR[] vertices, int vertex) {
            return GetTriangleNormal(new VECTOR[] {
                vertices[(vertex + 3) % 4],
                vertices[(vertex + 0) % 4],
                vertices[(vertex + 1) % 4]
            });
        }

        public static VECTOR GetQuadNormal(VECTOR[] vertices, CornerType corner, POLYGON_NormalCalculationMethod calculationMethod = POLYGON_NormalCalculationMethod.NewellsMethod) {
            // Quicker math for common flat polygons.
            var height = vertices[0].Y;
            if (vertices[1].Y == height && vertices[2].Y == height && vertices[3].Y == height) {
                // Vector is either up or down depending on the winding order. Determine that with this handy calculation.
                float sum = 0;
                for (int i = 0; i < 4; i++) {
                    var current = vertices[i];
                    var next = vertices[(i + 1) % 4];
                    sum += (current.X.Float * next.Z.Float) - (next.X.Float * current.Z.Float);
                }
                return sum >= 0 ? new VECTOR(0, 1, 0) : new VECTOR(0, -1, 0);
            }

            switch (calculationMethod) {
                case POLYGON_NormalCalculationMethod.TopRightTriangle:
                    return GetQuadTriangleNormal(vertices, CornerType.TopRight);

                case POLYGON_NormalCalculationMethod.AdjacentTriangles:
                    return GetQuadTriangleNormal(vertices, corner);

                case POLYGON_NormalCalculationMethod.OppositeEdgeAverage: {
                    VECTOR tlToTr   = vertices[1] - vertices[0];
                    VECTOR blToBr   = vertices[2] - vertices[3];
                    VECTOR avgRight = (tlToTr + blToBr) * 0.5f;

                    VECTOR tlToBl   = vertices[3] - vertices[0];
                    VECTOR trToBr   = vertices[2] - vertices[1];
                    VECTOR avgDown  = (tlToBl + trToBr) * 0.5f;

                    return VECTOR.Cross(avgDown, avgRight).Normalized();
                }

                case POLYGON_NormalCalculationMethod.NewellsMethod: {
                    VECTOR normal = new VECTOR();
                    for (int i = 0; i < vertices.Length; i++) {
                        VECTOR current = vertices[i];
                        VECTOR next = vertices[(i + 1) % vertices.Length];
    
                        normal.X += (next.Y - current.Y) * (next.Z + current.Z);
                        normal.Y += (next.Z - current.Z) * (next.X + current.X);
                        normal.Z += (next.X - current.X) * (next.Y + current.Y);
                    }
                    return normal.Normalized();
                }

                case POLYGON_NormalCalculationMethod.AverageOfAllTriangles:
                case POLYGON_NormalCalculationMethod.MostExtremeVerticalTriangle:
                case POLYGON_NormalCalculationMethod.WeightedVerticalTriangles:
                    var vertexNormals = CornerTypeConsts.AllCorners
                        .Select(c => GetQuadTriangleNormal(vertices, c)).ToArray();

                    switch (calculationMethod) {
                        case POLYGON_NormalCalculationMethod.AverageOfAllTriangles:
                            return vertexNormals.Aggregate((a, b) => a + b).Normalized();

                        case POLYGON_NormalCalculationMethod.MostExtremeVerticalTriangle:
                            return vertexNormals.OrderBy(x => 1.05f - Math.Abs(x.Y.Float)).First();

                        case POLYGON_NormalCalculationMethod.WeightedVerticalTriangles:
                            return vertexNormals
                                .Select(x => x * (1.05f - Math.Abs(x.Y.Float)))
                                .Aggregate((a, b) => a + b)
                                .Normalized();

                        default:
                            throw new NotImplementedException("Unreachable code!");
                    }

                default:
                    throw new ArgumentException(nameof(calculationMethod));
            }
        }
    }
}
