using System;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.SGL {
    public class POLYGON : IPOLYGON {
        public POLYGON(VECTOR[] vertices) {
            if (vertices.Length != 4)
                throw new ArgumentException(nameof(vertices));
            Vertices = vertices;
        }

        public VECTOR GetCornerNormal(CornerType corner) {
            // Swap order of 'corner' to match what's seen on surface meshes (BottomRight going clockwise).
            int vertex = (4 - (int) corner) % 4;
            return GetVertexNormal(vertex);
        }

        public VECTOR GetVertexNormal(int vertex)
            => VectorUtils.GetQuadTriangleNormal(Vertices, vertex);

        public VECTOR GetMeshNormalComponent(CornerType corner, POLYGON_NormalCalculationMethod calculationMethod = POLYGON_NormalCalculationMethod.NewellsMethod) {
            // Swap order of 'corner' to match what's seen on surface meshes (BottomRight going clockwise).
            corner = (CornerType) ((4 - (int) corner) % 4);
            return VectorUtils.GetQuadNormal(Vertices, corner, calculationMethod);
        }

        public VECTOR[] Vertices { get; }
    }
}
