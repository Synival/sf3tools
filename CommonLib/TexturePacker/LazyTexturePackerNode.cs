using System.Collections.Generic;
using System.Drawing;
using CommonLib.Imaging;
using CommonLib.Types;

namespace CommonLib.TexturePacker {
    public class LazyTexturePackerNode : ITexturePackerNode {
        public LazyTexturePackerNode(IAnimatedTextureFrame tex, Rectangle innerRect, Rectangle outerRect) {
            Texture   = tex;
            InnerRect = innerRect;
            OuterRect = outerRect;
        }

        public IAnimatedTextureFrame Texture { get; }
        public Rectangle InnerRect { get; }
        public Rectangle OuterRect { get; }
        public CornerType? TriangleCorner => null;

        public TextureFlipType PreFlip => TextureFlipType.NoFlip;
        public TextureRotateType Rotation => TextureRotateType.NoRotation;
        public TextureFlipType PostFlip => TextureFlipType.NoFlip;
        public IEnumerable<ITexturePackerNode> Children => new ITexturePackerNode[0];
    }
}
