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

        public VECTOR GetCornerNormal(CornerType corner)
            => GetVertexNormal((int) corner);

        public VECTOR GetVertexNormal(int vertex)
            => VectorUtils.GetQuadTriangleNormal(Vertices, vertex);

        public VECTOR GetNormal(CornerType corner, POLYGON_NormalCalculationMethod calculationMethod = POLYGON_NormalCalculationMethod.NewellsMethod)
            => VectorUtils.GetQuadNormal(Vertices, corner, calculationMethod);

        public VECTOR[] Vertices { get; }
    }
}
