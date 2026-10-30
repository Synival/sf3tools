using System;
using System.Collections.Generic;
using System.Linq;
using CommonLib.SGL;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerEdge {
        public ModelTexturePackerEdge(int idx1, int idx2) {
            if (idx1 == idx2)
                throw new InvalidOperationException($"{nameof(idx1)} and {nameof(idx2)} are both {idx1}");
            VertexIdx1 = idx1;
            VertexIdx2 = idx2;
        }

        public static ModelTexturePackerEdge[] FromFace(ISGL_ModelFace face) {
            var vertexIndices = face.VertexIndices.ToArray();
            var faceEdges = new List<ModelTexturePackerEdge>();
            for (int i = 0; i < vertexIndices.Length; i++)
                if (vertexIndices[i] != vertexIndices[(i + 1) % 4])
                    faceEdges.Add(new ModelTexturePackerEdge(vertexIndices[i], vertexIndices[(i + 1) % 4]));
            return faceEdges.ToArray();
        }

        public override string ToString() => $"({VertexIdx1}, {VertexIdx2} | {ConnectedFaces.Count} connected faces)";

        public override bool Equals(object obj)
            => obj is ModelTexturePackerEdge edge && VertexIdx1 == edge.VertexIdx1&&VertexIdx2 == edge.VertexIdx2;

        public override int GetHashCode() => VertexIdx1 * 10000 + VertexIdx2;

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

        public readonly int VertexIdx1;
        public readonly int VertexIdx2;

        public List<ModelTexturePackerFaceNode> ConnectedFaces = new List<ModelTexturePackerFaceNode>();
    }
}
