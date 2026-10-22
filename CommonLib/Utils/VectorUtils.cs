using System;
using System.Linq;
using CommonLib.SGL;
using CommonLib.Types;

namespace CommonLib.Utils {
    public static class VectorUtils {
        public static VECTOR GetTriangleNormal(VECTOR[] Vertices) {
            return VECTOR.Cross(
                Vertices[0] - Vertices[1],
                Vertices[2] - Vertices[1]
            ).Normalized();
        }

        public static VECTOR GetQuadTriangleNormal(VECTOR[] vertices, CornerType corner)
            => GetQuadTriangleNormal(vertices, (int) corner);

        public static VECTOR GetQuadTriangleNormal(VECTOR[] vertices, int vertex) {
            return GetTriangleNormal(new VECTOR[] {
                vertices[(vertex + 0) % 4],
                vertices[(vertex + 2) % 4],
                vertices[(vertex + 3) % 4]
            });
        }

        public static VECTOR GetQuadNormal(VECTOR[] vertices, CornerType corner, POLYGON_NormalCalculationMethod calculationMethod = POLYGON_NormalCalculationMethod.NewellsMethod) {
            // Shortcut for very common flat polygons.
            var height = vertices[0].Y;
            if (vertices[1].Y == height && vertices[2].Y == height && vertices[3].Y == height)
                return new VECTOR(0, -1, 0);

            switch (calculationMethod) {
                case POLYGON_NormalCalculationMethod.TopRightTriangle:
                    return GetQuadTriangleNormal(vertices, CornerType.TopRight);

                case POLYGON_NormalCalculationMethod.AdjacentTriangles:
                    return GetQuadTriangleNormal(vertices, corner);

                case POLYGON_NormalCalculationMethod.OppositeEdgeAverage: {
                    VECTOR blToBr   = vertices[0] - vertices[1];
                    VECTOR ulToUr   = vertices[3] - vertices[2];
                    VECTOR avgRight = (blToBr + ulToUr) * 0.5f;

                    VECTOR brToUr   = vertices[3] - vertices[0];
                    VECTOR blToUl   = vertices[2] - vertices[1];
                    VECTOR avgBack  = (brToUr + blToUl) * 0.5f;

                    return VECTOR.Cross(avgRight, avgBack).Normalized();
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
                    var vertexNormals = ((CornerType[]) Enum.GetValues(typeof(CornerType)))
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
