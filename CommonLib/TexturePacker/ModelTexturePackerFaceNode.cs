using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using CommonLib.Imaging;
using CommonLib.SGL;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerFaceNode {
        public ModelTexturePackerFaceNode(
            ModelTexturePackerStrategy strategy,
            ISGL_ModelFace face,
            VECTOR[] modelVertices,
            IAnimatableTexture texture,
            Dictionary<int, ModelTexturePackerEdge> edges,
            int padding
        ) {
            Strategy = strategy;
            Face     = face;
            Texture  = texture;
            Rotation = DetermineRotation();
            Flip     = DetermineFlip();
            Padding  = padding;
            IsTriangle = Face.VertexIndices.Distinct().Count() == 3;

            var faceEdges = ModelTexturePackerEdge.FromFace(face);
            Edges = new HashSet<ModelTexturePackerEdge>();
            foreach (var faceEdge in faceEdges) {
                if (edges.TryGetValue(faceEdge.GetHashCode(), out var modelEdge))
                    modelEdge.AddFace(this);
                else
                    throw new InvalidOperationException("Looking for an edge that doesn't exist");
            }

            bool flip = (((int) Rotation) % 2) == 1;
            Width   = (Texture == null) ? 1 : (flip ? Texture.Height : Texture.Width);
            Height  = (Texture == null) ? 1 : (flip ? Texture.Width  : Texture.Height);
            TexSize = Width * Height;

            Vertices = Face.VertexIndices.Select(x => (x >= 0 && x < modelVertices.Length) ? modelVertices[x] : new VECTOR()).ToArray();
            FaceArea = PolygonUtils.Area(Vertices);
            TexelDensity = TexSize / FaceArea;

            UpdateRectangles();
        }

        public override string ToString()
            => $"({string.Join(", ", Face.VertexIndices)} | {ConnectedEdges.Count} connected edges)";

        public void Position(int x, int y) {
            if (x == X && y == Y)
                return;
            X = x;
            Y = y;
            UpdateRectangles();
        }

        private TextureRotateType DetermineRotation() {
            var points = Face.VertexIndices.Select(x => Strategy.Model.Vertices[x]).ToArray();
            return PolygonUtils.GetClosestWorldOrientationForSGLQuad(points);
        }

        private TextureFlipType DetermineFlip() {
            return (Face.Attributes.HFlip ? TextureFlipType.Horizontal : TextureFlipType.NoFlip) |
                   (Face.Attributes.VFlip ? TextureFlipType.Vertical   : TextureFlipType.NoFlip);
        }

        private void UpdateRectangles() {
            var halfWidth  = Width  / 2;
            var halfHeight = Height / 2;
            var padding    = Padding;
            var padding2   = Padding * 2;

            InnerRect = new Rectangle(X - halfWidth, Y - halfHeight, Width, Height);
            OuterRect = new Rectangle(InnerRect.Left - padding, InnerRect.Top - padding, InnerRect.Width + padding2, InnerRect.Height + padding2);
        }

        public readonly ModelTexturePackerStrategy Strategy;
        public readonly ISGL_ModelFace Face;
        public readonly IAnimatableTexture Texture;
        public readonly int TexSize;
        public readonly VECTOR[] Vertices;
        public readonly float FaceArea;
        public readonly float TexelDensity;
        public readonly TextureRotateType Rotation;
        public readonly TextureFlipType Flip;
        public readonly int Padding;

        public readonly HashSet<ModelTexturePackerEdge> Edges;
        public readonly HashSet<ModelTexturePackerEdge> ConnectedEdges = new HashSet<ModelTexturePackerEdge>();
        public readonly int Width;
        public readonly int Height;

        public int Score { get; set; }
        public float RelativeTexelDensity { get; set; }

        public int X { get; private set; }
        public int Y { get; private set; }
        public Rectangle InnerRect { get; private set; }
        public Rectangle OuterRect { get; private set; }
        public bool IsTriangle { get; }
    }
}
