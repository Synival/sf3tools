using System;
using System.Collections.Generic;
using System.Linq;
using CommonLib.Imaging;
using CommonLib.SGL;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerFaceNode {
        public ModelTexturePackerFaceNode(ModelTexturePackerStrategy strategy, ISGL_ModelFace face, IAnimatableTexture texture, Dictionary<int, ModelTexturePackerEdge> edges) {
            Strategy = strategy;
            Face     = face;
            Texture  = texture;
            TexSize  = (texture == null) ? 0 : texture.Width * texture.Height;
            Rotation = DetermineRotation();
            Flip     = DetermineFlip();

            var faceEdges = ModelTexturePackerEdge.FromFace(face);
            Edges = new HashSet<ModelTexturePackerEdge>();
            foreach (var faceEdge in faceEdges) {
                if (edges.TryGetValue(faceEdge.GetHashCode(), out var modelEdge))
                    modelEdge.AddFace(this);
                else
                    throw new InvalidOperationException("Looking for an edge that doesn't exist");
            }
        }

        public override string ToString()
            => $"{string.Join(", ", Face.VertexIndices)}";

        private TextureRotateType DetermineRotation() {
            var points = Face.VertexIndices.Select(x => Strategy.Model.Vertices[x]).ToArray();
            return (TextureRotateType) ((4 - (int) PolygonUtils.GetClosestWorldOrientationForSGLQuad(points)) % 4);
        }

        private TextureFlipType DetermineFlip() {
            return (Face.Attributes.HFlip ? TextureFlipType.Horizontal : TextureFlipType.NoFlip) |
                   (Face.Attributes.VFlip ? TextureFlipType.Vertical   : TextureFlipType.NoFlip);
        }

        public readonly ModelTexturePackerStrategy Strategy;
        public readonly ISGL_ModelFace Face;
        public readonly IAnimatableTexture Texture;
        public readonly int TexSize;
        public readonly TextureRotateType Rotation;
        public readonly TextureFlipType Flip;
        public readonly HashSet<ModelTexturePackerEdge> Edges;
        public readonly HashSet<ModelTexturePackerEdge> ConnectedEdges = new HashSet<ModelTexturePackerEdge>();

        public int Score { get; set; }
    }
}
