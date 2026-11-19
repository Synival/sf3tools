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
            Dictionary<int, ModelTexturePackerEdge> edges
        ) {
            Strategy  = strategy;
            Face      = face;
            Texture   = texture;

            var indices = Face.VertexIndices.ToArray();

            TriangleEdge = DetermineTriangleEdge(indices);
            VertexIndices = TriangleEdge.HasValue ? PolygonUtils.GetDegenerateQuadIndices(indices, TriangleEdge.Value) : indices;
            Vertices = VertexIndices.Select(x => (x >= 0 && x < modelVertices.Length) ? modelVertices[x] : new VECTOR()).ToArray();

            TriangleCorner = DetermineTriangleCorner(TriangleEdge);
            _rotation = DetermineRotation(TriangleEdge);
            Flip      = DetermineFlip();

            var faceEdges = ModelTexturePackerEdge.FromFace(face);
            Edges = new HashSet<ModelTexturePackerEdge>();
            foreach (var faceEdge in faceEdges) {
                if (edges.TryGetValue(faceEdge.GetHashCode(), out var modelEdge))
                    modelEdge.AddFace(this);
                else
                    throw new InvalidOperationException("Looking for an edge that doesn't exist");
            }

            bool flip = (((int) Rotation) % 2) == 1;
            TexWidth   = (Texture == null) ? ModelTexturePackerColorTexture.SideLength : (flip ? Texture.Height : Texture.Width);
            TexHeight  = (Texture == null) ? ModelTexturePackerColorTexture.SideLength : (flip ? Texture.Width  : Texture.Height);
            TexSize = TexWidth * TexHeight;
            AvgTexSide = (float) Math.Sqrt(TexSize);

            FaceArea = PolygonUtils.Area(Vertices);
            TexelDensity = TexSize / FaceArea;

            UpdateRectangles();

            var normal = TriangleEdge.HasValue
                ? VectorUtils.GetTriangleNormal(Vertices)
                : VectorUtils.GetQuadNormal(Vertices, CornerType.TopLeft);
            var dot = VECTOR.Dot(normal, new VECTOR(0, 0, -1));
            FrontFacingScore = Math.Abs(dot);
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

        private EdgeType? DetermineTriangleEdge(int[] indices)
            => PolygonUtils.FindQuadDegenerateEdge(indices);

        private CornerType? DetermineTriangleCorner(EdgeType? edge) {
            if (!edge.HasValue)
                return null;
            return (CornerType) (((int) edge.Value + 2) % 4);
        }

        private TextureRotateType DetermineRotation(EdgeType? edge) {
            EdgeType? GetEdge() {
                return edge.HasValue
                    ?  PolygonUtils.GetTopEdgeOrientationForSGLTriangle(Vertices)
                    :  PolygonUtils.GetTopEdgeOrientationForSGLQuad(Vertices);
            }

            return ((TextureRotateType) GetEdge()).Reverse();
        }

        private TextureFlipType DetermineFlip() {
            return ((Face.Attributes.HFlip ? TextureFlipType.Horizontal : TextureFlipType.NoFlip) |
                    (Face.Attributes.VFlip ? TextureFlipType.Vertical   : TextureFlipType.NoFlip)).FlipH();
        }

        private void UpdateRectangles() {
            var halfWidth  = TexWidth  / 2;
            var halfHeight = TexHeight / 2;
            var padding    = Padding;
            var padding2   = padding * 2;

            InnerRect = new Rectangle(X - halfWidth, Y - halfHeight, TexWidth, TexHeight);
            OuterRect = new Rectangle(InnerRect.Left - padding, InnerRect.Top - padding, InnerRect.Width + padding2, InnerRect.Height + padding2);
        }

        public readonly ModelTexturePackerStrategy Strategy;
        public readonly ISGL_ModelFace Face;
        public readonly IAnimatableTexture Texture;
        public readonly int TexSize;
        public readonly float AvgTexSide;

        public readonly int[] VertexIndices;
        public readonly VECTOR[] Vertices;
        public readonly float FaceArea;
        public readonly float TexelDensity;

        private TextureRotateType _rotation;
        public TextureRotateType Rotation {
            get => _rotation;
            set {
                if (_rotation != value) {
                    if (((int) _rotation - (int) value + 4) % 2 == 1)
                        (TexWidth, TexHeight) = (TexHeight, TexWidth);
                    _rotation = value;
                    UpdateRectangles();
                }
            }
        }

        public readonly TextureFlipType Flip;
        public int Padding => 1; // Math.Max(1, (int) (AvgTexSide / Math.Max(1.0f - (1.0f - RelativeTexelDensity) * 0.125f, 0.125f) - AvgTexSide));

        public readonly HashSet<ModelTexturePackerEdge> Edges;
        public readonly HashSet<ModelTexturePackerEdge> ConnectedEdges = new HashSet<ModelTexturePackerEdge>();
        public int TexWidth { get; private set; }
        public int TexHeight { get; private set; }

        public int Score { get; set; }

        private float _relativeTexelDensity = 0.25f;
        public float RelativeTexelDensity {
            get => _relativeTexelDensity;
            set {
                if (_relativeTexelDensity != value) {
                    _relativeTexelDensity = value;
                    UpdateRectangles();
                }
            }
        }

        public int X { get; private set; }
        public int Y { get; private set; }
        public Rectangle InnerRect { get; private set; }
        public Rectangle OuterRect { get; private set; }
        public EdgeType? TriangleEdge { get; }
        public CornerType? TriangleCorner { get; }
        public ModelTexturePackerFaceNode TriangleFittedTo { get; set; }
        public ModelTexturePackerFaceNode TriangleFittedFrom { get; set; }
        public readonly float FrontFacingScore;
    }
}
