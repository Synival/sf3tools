using System;
using System.Collections.Generic;
using System.Linq;
using CommonLib.SGL;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerEdge {
        public ModelTexturePackerEdge(int idx1, int idx2) {
            if (idx1 == idx2)
                throw new InvalidOperationException($"{nameof(idx1)} and {nameof(idx2)} are both {idx1}");
            if (idx1 > idx2)
                (idx1, idx2) = (idx2, idx1);
            LowerVertexIdx  = idx1;
            HigherVertexIdx = idx2;
        }

        public static ModelTexturePackerEdge[] FromFace(ISGL_ModelFace face) {
            var vertexIndices = face.VertexIndices.ToArray();
            var faceEdges = new List<ModelTexturePackerEdge>();
            for (int i = 0; i < vertexIndices.Length - 1; i++)
                if (vertexIndices[i] != vertexIndices[i + 1])
                    faceEdges.Add(new ModelTexturePackerEdge(vertexIndices[i], vertexIndices[i + 1]));
            if (vertexIndices.Length >= 2)
                if (vertexIndices[0] != vertexIndices[vertexIndices.Length - 1])
                    faceEdges.Add(new ModelTexturePackerEdge(vertexIndices[0], vertexIndices[vertexIndices.Length - 1]));
            return faceEdges.ToArray();
        }

        public override bool Equals(object obj)
            => obj is ModelTexturePackerEdge edge && LowerVertexIdx == edge.LowerVertexIdx&&HigherVertexIdx == edge.HigherVertexIdx;

        public override int GetHashCode() {
            var hashCode = 228258634;
            hashCode = hashCode * -1521134295 + LowerVertexIdx.GetHashCode();
            hashCode = hashCode * -1521134295 + HigherVertexIdx.GetHashCode();
            return hashCode;
        }

        public void AddFace(ModelTexturePackerFaceNode face) {
            face.Edges.Add(this);
            ConnectedFaces.Add(face);

            if (ConnectedFaces.Count >= 2) {
                // If we just hit two faces, make sure the first face has this edge in the "connected" list.
                if (ConnectedFaces.Count == 2)
                    ConnectedFaces[0].ConnectedEdges.Add(this);
                face.ConnectedEdges.Add(this);
            }
        }

        public readonly int LowerVertexIdx;
        public readonly int HigherVertexIdx;

        public List<ModelTexturePackerFaceNode> ConnectedFaces = new List<ModelTexturePackerFaceNode>();
    }
}
