using System.Collections.Generic;
using System.Drawing;
using CommonLib.Imaging;
using CommonLib.Types;
using CommonLib.SGL;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerNode : ITexturePackerNode {
        public ModelTexturePackerNode(
            ISGL_ModelFace face,
            IAnimatedTextureFrame tex,
            Rectangle innerRect,
            Rectangle outerRect,
            TextureFlipType flip,
            TextureRotateType rotation,
            CornerType? triangleCorner
        ) {
            Face       = face;
            Texture    = tex;
            InnerRect  = innerRect;
            OuterRect  = outerRect;
            Rotation   = rotation;
            PreFlip    = flip;
            TriangleCorner = triangleCorner;
        }

        public ISGL_ModelFace Face { get; }
        public IAnimatedTextureFrame Texture { get; }
        public Rectangle InnerRect { get; }
        public Rectangle OuterRect { get; }
        public TextureFlipType PreFlip { get; }
        public TextureRotateType Rotation { get; }
        public TextureFlipType PostFlip => TextureFlipType.NoFlip;
        public CornerType? TriangleCorner { get; }

        public IEnumerable<ITexturePackerNode> Children { get; } = new ITexturePackerNode[0];
    }
}
