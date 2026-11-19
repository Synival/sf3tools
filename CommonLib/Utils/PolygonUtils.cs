using System;
using System.Linq;
using CommonLib.SGL;
using CommonLib.Types;

namespace CommonLib.Utils {
    public static class PolygonUtils {
        private static readonly VECTOR[] QuadUpTemplate    = { new VECTOR(-1,  1, 0), new VECTOR( 1,  1, 0), new VECTOR( 1, -1, 0), new VECTOR(-1, -1, 0) };
        private static readonly VECTOR[] QuadRightTemplate = { new VECTOR( 1,  1, 0), new VECTOR( 1, -1, 0), new VECTOR(-1, -1, 0), new VECTOR(-1,  1, 0) };
        private static readonly VECTOR[] QuadDownTemplate  = { new VECTOR( 1, -1, 0), new VECTOR(-1, -1, 0), new VECTOR(-1,  1, 0), new VECTOR( 1,  1, 0) };
        private static readonly VECTOR[] QuadLeftTemplate  = { new VECTOR(-1, -1, 0), new VECTOR(-1,  1, 0), new VECTOR( 1,  1, 0), new VECTOR( 1, -1, 0) };

        private static readonly (EdgeType Name, VECTOR[] Vertices)[] QuadTemplates = new[] {
            (EdgeType.Top,    Normalize(QuadUpTemplate)),
            (EdgeType.Right,  Normalize(QuadRightTemplate)),
            (EdgeType.Bottom, Normalize(QuadDownTemplate)),
            (EdgeType.Left,   Normalize(QuadLeftTemplate)),
        };

        private static readonly VECTOR[] TriUpTemplate    = { new VECTOR(-1,  1, 0), new VECTOR( 1,  1, 0), new VECTOR( 0,       -0.7333f, 0) };
        private static readonly VECTOR[] TriRightTemplate = { new VECTOR( 1,  1, 0), new VECTOR( 1, -1, 0), new VECTOR(-0.7333f,  0,       0) };
        private static readonly VECTOR[] TriDownTemplate  = { new VECTOR( 1, -1, 0), new VECTOR(-1, -1, 0), new VECTOR( 0,        0.7333f, 0) };
        private static readonly VECTOR[] TriLeftTemplate  = { new VECTOR(-1, -1, 0), new VECTOR(-1,  1, 0), new VECTOR( 0.7333f,  0,       0) };

        private static readonly (EdgeType Name, VECTOR[] Vertices)[] TriTemplates = new[] {
            (EdgeType.Top,    Normalize(TriUpTemplate)),
            (EdgeType.Right,  Normalize(TriRightTemplate)),
            (EdgeType.Bottom, Normalize(TriDownTemplate)),
            (EdgeType.Left,   Normalize(TriLeftTemplate)),
        };


        public static EdgeType GetTopEdgeOrientationForSGLQuad(VECTOR[] vertices)
            => GetTopEdgeOrientationForGLQuad(vertices.Select(x => new VECTOR(x.X, -x.Y, -x.Z)).ToArray());

        public static EdgeType GetTopEdgeOrientationForGLQuad(VECTOR[] vertices) {
            if (vertices.Length != 4)
                throw new ArgumentException($"{nameof(vertices)} must have 4 vertices");

            var normal = VectorUtils.GetQuadNormal(vertices, CornerType.TopLeft, POLYGON_NormalCalculationMethod.NewellsMethod);
            return GetTopEdgeOrientationForGLPolygon(vertices, normal, QuadTemplates);
        }

        public static EdgeType GetTopEdgeOrientationForSGLTriangle(VECTOR[] vertices)
            => GetTopEdgeOrientationForGLTriangle(vertices.Select(x => new VECTOR(x.X, -x.Y, -x.Z)).ToArray());

        public static EdgeType GetTopEdgeOrientationForGLTriangle(VECTOR[] vertices) {
            if (vertices.Length != 3)
                throw new ArgumentException($"{nameof(vertices)} must have 3 vertices");

            var normal = VectorUtils.GetTriangleNormal(vertices);
            return GetTopEdgeOrientationForGLPolygon(vertices, normal, TriTemplates);
        }

        private static EdgeType GetTopEdgeOrientationForGLPolygon(VECTOR[] vertices, VECTOR normal, (EdgeType Name, VECTOR[] Vertices)[] templates) {

            // If this is really facing up, flip it so the forward-facing calculations still apply.
            var isUpFacing = Math.Abs(normal.Y.Float) > 0.95f;
            if (isUpFacing) {
                vertices = vertices.Select(v => new VECTOR(v.X, -v.Z, v.Y)).ToArray();
                normal = new VECTOR(normal.X, -normal.Z, normal.Y);
            }

            // Rotate the polygon to face forward.
            var angle = (float) Math.Atan2(normal.X.Float, normal.Z.Float);
            var cos = (float) Math.Cos(angle);
            var sin = (float) Math.Sin(angle);
            vertices = vertices.Select(v => {
                var x = v.X.Float;
                var z = v.Z.Float;
                return new VECTOR(x * cos + z * -sin, v.Y.Float, 0f/*x * sin + z * cos*/);
            }).ToArray();

            vertices = Normalize(vertices);
            EdgeType bestOrientation = (EdgeType) (-1);
            float minError = float.MaxValue;

            foreach (var t in templates) {
                float error = 0f;
                for (int i = 0; i < vertices.Length; i++) {
                    VECTOR diff = vertices[i] - t.Vertices[i];
                    error += diff.GetLengthSquared();
                }
                if (error < minError) {
                    minError = error;
                    bestOrientation = t.Name;
                }
            }

            return bestOrientation;
        }

        private static VECTOR[] Normalize(VECTOR[] pts) {
            var centroid = new VECTOR();
            foreach (var pt in pts)
                centroid += pt;
            centroid /= pts.Length;

            var centerPts = new VECTOR[pts.Length];
            var length = 0f;
            for (int i = 0; i < pts.Length; i++) {
                centerPts[i] = pts[i] - centroid;
                length += centerPts[i].GetLengthSquared();
            }

            length /= pts.Length;
            for (int i = 0; i < pts.Length; i++)
                centerPts[i] /= length;

            return centerPts;
        }

        /// <summary>
        /// Determines the edge of a 4-vertex polygon given two vertices of an edge, if it exists.
        /// Edge must be in the same winding order to be found.
        /// Polygon orientation is applied (i.e, the right edge vertices of a 90-CW polygon will return EdgeType.Bottom).
        /// </summary>
        /// <param name="vertexIdxs">Indices of the polygon. Must be an array of 4.</param>
        /// <param name="findVtxs">Indices of the edge to find. Must be an array of 2.</param>
        /// <param name="polyOrientation">Orientation of the polygon to apply.</param>
        /// <returns>An EdgeType if the vertices were found, otherwise 'null'.</returns>
        public static EdgeType? FindEdgeForGLQuad(int[] vertexIdxs, int[] findVtxs, TextureRotateType polyOrientation) {
            if (findVtxs == null)
                throw new ArgumentNullException(nameof(findVtxs));
            if (findVtxs.Length != 2)
                throw new ArgumentException($"{nameof(findVtxs)} must have 2 vertex indicies");
            return FindEdgeForGLQuad(vertexIdxs, findVtxs[0], findVtxs[1], polyOrientation);
        }

        /// <summary>
        /// Determines the edge of a 4-vertex polygon given two vertices of an edge, if it exists.
        /// Edge must be in the same winding order to be found.
        /// Polygon orientation is applied (i.e, the right edge vertices of a 90-CW polygon will return EdgeType.Bottom).
        /// </summary>
        /// <param name="vertexIdxs">Indices of the polygon. Must be an array of 4.</param>
        /// <param name="findVtx1">First vertex of the edge to find.</param>
        /// <param name="findVtx2">Second vertex of the edge to find.</param>
        /// <param name="polyOrientation">Orientation of the polygon to apply.</param>
        /// <returns>An EdgeType if the vertices were found, otherwise 'null'.</returns>
        public static EdgeType? FindEdgeForGLQuad(int[] vertexIdxs, int findVtx1, int findVtx2, TextureRotateType polyOrientation) {
            var edgeType = FindEdgeForGLQuad(vertexIdxs, findVtx1, findVtx2);
            return edgeType.HasValue
                ? (EdgeType?) (((int) edgeType.Value + (int) polyOrientation) % 4)
                : null;
        }

        /// <summary>
        /// Determines the edge of a 4-vertex polygon given two vertices of an edge, if it exists.
        /// Edge must be in the same winding order to be found.
        /// </summary>
        /// <param name="vertexIdxs">Indices of the polygon. Must be an array of 4.</param>
        /// <param name="findVtxs">Indices of the edge to find. Must be an array of 2.</param>
        /// <returns>An EdgeType if the vertices were found, otherwise 'null'.</returns>
        public static EdgeType? FindEdgeForGLQuad(int[] vertexIdxs, int[] findVtxs) {
            if (findVtxs == null)
                throw new ArgumentNullException(nameof(findVtxs));
            if (findVtxs.Length != 2)
                throw new ArgumentException($"{nameof(findVtxs)} must have 2 vertex indicies");
            return FindEdgeForGLQuad(vertexIdxs, findVtxs[0], findVtxs[1]);
        }

        /// <summary>
        /// Determines the edge of a 4-vertex polygon given two vertices of an edge, if it exists.
        /// Edge must be in the same winding order to be found.
        /// </summary>
        /// <param name="vertexIdxs">Indices of the polygon. Must be an array of 4.</param>
        /// <param name="findVtx1">First vertex of the edge to find.</param>
        /// <param name="findVtx2">Second vertex of the edge to find.</param>
        /// <returns>An EdgeType if the vertices were found, otherwise 'null'.</returns>
        public static EdgeType? FindEdgeForGLQuad(int[] vertexIdxs, int findVtx1, int findVtx2) {
            if (vertexIdxs == null)
                throw new ArgumentNullException(nameof(vertexIdxs));
            if (vertexIdxs.Length != 4)
                throw new ArgumentException($"{nameof(vertexIdxs)} must have 4 vertex indicies");

            for (int i = 0; i < 4; i++)
                if (vertexIdxs[i] == findVtx1 && vertexIdxs[(i + 1) % 4] == findVtx2)
                    return (EdgeType) i;

            return null;
        }

        public static float Area(VECTOR[] vertices) {
            if (vertices.Length != 3 && vertices.Length != 4)
                throw new ArgumentException($"{nameof(vertices)} must have 3 or 4 vertices");

            // Triangle area is simpler.
            if (vertices.Length == 3) {
                VECTOR ab = vertices[1] - vertices[0];
                VECTOR ac = vertices[2] - vertices[0];
                var crossProduct = VECTOR.Cross(ab, ac);
                return 0.5f * crossProduct.GetLength();
            }

            // Lazy method to calculate the area of the quad.
            // It's an average of the sum of triangle areas for both possible subdivisions of the quad.
            var area1 = (Math.Abs(VECTOR.Cross(vertices[1] - vertices[0], vertices[2] - vertices[0]).GetLength()) +
                         Math.Abs(VECTOR.Cross(vertices[2] - vertices[1], vertices[3] - vertices[1]).GetLength())) / 4.0f;
            var area2 = (Math.Abs(VECTOR.Cross(vertices[3] - vertices[2], vertices[0] - vertices[2]).GetLength()) +
                         Math.Abs(VECTOR.Cross(vertices[0] - vertices[3], vertices[1] - vertices[3]).GetLength())) / 4.0f;

            return area1 + area2;
        }

        public static EdgeType? FindQuadDegenerateEdge(int[] vertices) {
            if (vertices.Length != 4)
                throw new ArgumentException($"{nameof(vertices)} must have 4 vertices");

            if (vertices[0] == vertices[1])
                return EdgeType.Top;
            else if (vertices[1] == vertices[2])
                return EdgeType.Right;
            else if (vertices[2] == vertices[3])
                return EdgeType.Bottom;
            else if (vertices[3] == vertices[0])
                return EdgeType.Left;
            else
                return null;
        }

        public static int[] GetDegenerateQuadIndices(EdgeType degenerateEdge)
            => GetDegenerateQuadIndices((CornerType) (((int) degenerateEdge + 2) % 4));

        public static int[] GetDegenerateQuadIndices(int[] indices, EdgeType degenerateEdge)
            => GetDegenerateQuadIndices(indices, (CornerType) (((int) degenerateEdge + 2) % 4));

        private static readonly int[] c_standardVertices = new int[] { 0, 1, 2, 3 };
        public static int[] GetDegenerateQuadIndices(CornerType rightAngleCorner)
            => GetDegenerateQuadIndices(c_standardVertices, rightAngleCorner);

        public static int[] GetDegenerateQuadIndices(int[] indices, CornerType rightAngleCorner) {
            switch (rightAngleCorner) {
                case CornerType.TopRight:    /* 3 == 0 */
                    return new int[] { indices[0], indices[1], indices[2] };
                case CornerType.BottomRight: /* 0 == 1 */
                    return new int[] { indices[1], indices[2], indices[3] };
                case CornerType.BottomLeft:  /* 1 == 2 */
                    return new int[] { indices[0], indices[2], indices[3] };
                case CornerType.TopLeft:     /* 2 == 3 */
                    return new int[] { indices[0], indices[1], indices[3] };
                default:
                    throw new ArgumentException(nameof(rightAngleCorner));
            }
        }

        public static VECTOR[] GetDegenerateQuadPoints(VECTOR[] vertices, EdgeType degenerateEdge)
            => GetDegenerateQuadPoints(vertices, (CornerType) (((int) degenerateEdge + 2) % 4));

        public static VECTOR[] GetDegenerateQuadPoints(VECTOR[] vertices, int[] quadIndices, EdgeType degenerateEdge)
            => GetDegenerateQuadPoints(vertices, quadIndices, (CornerType) (((int) degenerateEdge + 2) % 4));

        public static VECTOR[] GetDegenerateQuadPoints(VECTOR[] vertices, CornerType rightAngleCorner)
            => GetDegenerateQuadPoints(vertices, c_standardVertices, rightAngleCorner);

        public static VECTOR[] GetDegenerateQuadPoints(VECTOR[] vertices, int[] quadIndices, CornerType rightAngleCorner) {
            if (vertices.Length != 4)
                throw new ArgumentException($"{nameof(vertices)} must have 4 vertices");
            if (quadIndices.Length != 4)
                throw new ArgumentException($"{nameof(vertices)} must have 4 indices");

            return new VECTOR[] { vertices[quadIndices[0]], vertices[quadIndices[1]], vertices[quadIndices[2]] };
        }
    }
}
