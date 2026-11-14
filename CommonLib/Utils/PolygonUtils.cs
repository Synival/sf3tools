using System;
using System.Linq;
using CommonLib.SGL;
using CommonLib.Types;

namespace CommonLib.Utils {
    public static class PolygonUtils {
        private static readonly VECTOR c_glWorldLeft    = new VECTOR(-1,  0,  0);
        private static readonly VECTOR c_glWorldRight   = new VECTOR( 1,  0,  0);
        private static readonly VECTOR c_glWorldUp      = new VECTOR( 0,  1,  0);
        private static readonly VECTOR c_glWorldDown    = new VECTOR( 0, -1,  0);

        public static TextureRotateType GetClosestWorldOrientationForSGLQuad(VECTOR[] vertices)
            => GetClosestWorldOrientationForGLQuad(vertices.Select(x => new VECTOR(x.X, -x.Y, -x.Z)).ToArray());

        public static TextureRotateType GetClosestWorldOrientationForGLQuad(VECTOR[] vertices) {
            if (vertices == null)
                throw new ArgumentNullException(nameof(vertices));
            if (vertices.Length != 4)
                throw new ArgumentException($"{nameof(vertices)} must have 4 vertices");

            // Get the normal for reorientation later.
            var normal = VectorUtils.GetQuadNormal(vertices, CornerType.TopLeft, POLYGON_NormalCalculationMethod.NewellsMethod);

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
                return new VECTOR(x * cos + z * -sin, v.Y.Float, x * sin + z * cos);
            }).ToArray();

            // Get the normalized "up" vector from the quad's left and right sides.
            VECTOR upSide1 = vertices[1] - vertices[2];
            VECTOR upSide2 = vertices[0] - vertices[3];
            var textureUp = (upSide1 + upSide2).Normalized();

            // Compare that vector with the up, right, down, and left vectors of the world
            float dotLeft    = VECTOR.Dot(textureUp, c_glWorldLeft);
            float dotRight   = VECTOR.Dot(textureUp, c_glWorldRight);
            float dotUp      = VECTOR.Dot(textureUp, c_glWorldUp);
            float dotDown    = VECTOR.Dot(textureUp, c_glWorldDown);

            // Use whatever has the highest dot product.
            float maxDot = dotUp;
            TextureRotateType facing = TextureRotateType.NoRotation;

            if (dotRight > maxDot) {
                maxDot = dotRight;
                facing = TextureRotateType.Rotate90CW;
            }
            if (dotDown > maxDot) {
                maxDot = dotDown;
                facing = TextureRotateType.Rotate180;
            }
            if (dotLeft > maxDot) {
                maxDot = dotLeft;
                facing = TextureRotateType.Rotate270CW;
            }

            return facing;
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
            if (vertices.Length != 4)
                throw new ArgumentException($"{nameof(vertices)} must have 4 vertices");

            // Lazy method to calculate the area of the quad.
            // It's an average of the sum of triangle areas for both possible subdivisions of the quad.
            var area1 = (Math.Abs(VECTOR.Cross(vertices[1] - vertices[0], vertices[2] - vertices[0]).GetLength()) +
                         Math.Abs(VECTOR.Cross(vertices[2] - vertices[1], vertices[3] - vertices[1]).GetLength())) / 4.0f;
            var area2 = (Math.Abs(VECTOR.Cross(vertices[3] - vertices[2], vertices[0] - vertices[2]).GetLength()) +
                         Math.Abs(VECTOR.Cross(vertices[0] - vertices[3], vertices[1] - vertices[3]).GetLength())) / 4.0f;

            return area1 + area2;
        }

        public static CornerType? FindTriangleTextureRightAngleCorner(int[] vertices) {
            if (vertices.Length != 4)
                throw new ArgumentException($"{nameof(vertices)} must have 4 vertices");

            if (vertices[0] == vertices[1])
                return CornerType.BottomRight;
            else if (vertices[1] == vertices[2])
                return CornerType.BottomLeft;
            else if (vertices[2] == vertices[3])
                return CornerType.TopLeft;
            else if (vertices[3] == vertices[0])
                return CornerType.TopRight;
            else
                return null;
        }
    }
}
