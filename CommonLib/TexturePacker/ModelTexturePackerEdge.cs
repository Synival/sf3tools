using System;
using System.Collections.Generic;
using System.Linq;
using CommonLib.SGL;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerEdge {
        public ModelTexturePackerEdge(int lowerIdx, int higherIdx) {
            if (lowerIdx == higherIdx)
                throw new InvalidOperationException($"{nameof(lowerIdx)} and {nameof(higherIdx)} are both {lowerIdx}");
            if (lowerIdx > higherIdx)
                throw new InvalidOperationException($"{nameof(lowerIdx)} ({lowerIdx}) must be lower than {nameof(higherIdx)} ({higherIdx})");
            LowerIdx  = lowerIdx;
            HigherIdx = higherIdx;
        }

        public static ModelTexturePackerEdge[] FromFace(ISGL_ModelFace face) {
            var vertexIndices = face.VertexIndices.ToArray();
            var faceEdges = new List<ModelTexturePackerEdge>();
            for (int i = 0; i < vertexIndices.Length; i++) {
                var idx1 = vertexIndices[i];
                var idx2 = vertexIndices[(i + 1) % 4];
                if (idx1 == idx2)
                    continue;
                if (idx1 > idx2)
                    (idx1, idx2) = (idx2, idx1);
                faceEdges.Add(new ModelTexturePackerEdge(idx1, idx2));
            }
            return faceEdges.ToArray();
        }

        public override string ToString() => $"({LowerIdx}, {HigherIdx} | {ConnectedFaces.Count} connected faces)";

        public override bool Equals(object obj)
            => obj is ModelTexturePackerEdge edge && LowerIdx == edge.LowerIdx&&HigherIdx == edge.HigherIdx;

        public override int GetHashCode() => LowerIdx * 10000 + HigherIdx;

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

        public readonly int LowerIdx;
        public readonly int HigherIdx;

        public List<ModelTexturePackerFaceNode> ConnectedFaces = new List<ModelTexturePackerFaceNode>();
    }
}
