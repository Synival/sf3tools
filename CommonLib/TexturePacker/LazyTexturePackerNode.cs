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

        public TextureRotateType Rotation => TextureRotateType.NoRotation;
        public TextureFlipType Flip => TextureFlipType.NoFlip;
        public IEnumerable<ITexturePackerNode> Children => new ITexturePackerNode[0];
    }
}
