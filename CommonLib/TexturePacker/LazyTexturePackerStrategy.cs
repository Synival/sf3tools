using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using CommonLib.Imaging;
using CommonLib.Types;

namespace CommonLib.TexturePacker {
    public class LazyTexturePackerStrategy : ITexturePackerStrategyImpl, ITexturePackerNode {
        public LazyTexturePackerStrategy(int padding) {
            Padding = padding;
            OuterRect = new Rectangle(0, 0, padding * 2, padding * 2);
            InnerRect = new Rectangle(padding, padding, 0, 0);
        }

        public LazyTexturePackerStrategy(IEnumerable<ITexture> textures, int padding = 0)
        : this(textures?.Select(x => new MockAnimatedTextureFrame(x)).ToArray(), padding)
        {}

        public LazyTexturePackerStrategy(IEnumerable<IAnimatedTextureFrame> textures, int padding = 0) {
            if (textures == null)
                throw new ArgumentNullException(nameof(textures));

            Padding = padding;
            foreach (var tex in textures)
                _ = Add(tex);

            if (NeedsFinish)
                Finish();
        }

        public void Finish() {
            // Nothing to finish.
        }

        public ITexturePackerNode Add(IAnimatedTextureFrame tex) {
            var padding     = Padding;
            var innerWidth  = tex.Width;
            var innerHeight = tex.Height;
            var outerWidth  = innerWidth  + padding * 2;
            var outerHeight = innerHeight + padding * 2;

            return Add(new LazyTexturePackerNode(
                tex,
                new Rectangle(OuterRect.Width + padding, padding, innerWidth, innerHeight),
                new Rectangle(OuterRect.Width, 0, outerWidth, outerHeight)
            ));
        }

        public ITexturePackerNode Add(ITexturePackerNode newChild) {
            var padding = Padding;
            _childList.Add(newChild);

            var outerWidth  = Math.Max(OuterRect.Width,  newChild.OuterRect.Right);
            var outerHeight = Math.Max(OuterRect.Height, newChild.OuterRect.Bottom);
            OuterRect = new Rectangle(0, 0, outerWidth, outerHeight);
            InnerRect = new Rectangle(padding, padding, OuterRect.Width - padding * 2, OuterRect.Height - padding * 2);

            return newChild;
        }

        public ITexturePackerNode RootNode => this;
        public CornerType? TriangleCorner => null;

        public int Padding { get; }

        // Finish() is never necessary for this strategy.
        public bool NeedsFinish => false;

        public IAnimatedTextureFrame Texture => null;
        public TextureFlipType PreFlip => TextureFlipType.NoFlip;
        public TextureRotateType Rotation => TextureRotateType.NoRotation;
        public TextureFlipType PostFlip => TextureFlipType.NoFlip;

        public Rectangle InnerRect { get; private set; } = new Rectangle(0, 0, 0, 0);
        public Rectangle OuterRect { get; private set; } = new Rectangle(0, 0, 0, 0);
        public List<ITexturePackerNode> _childList = new List<ITexturePackerNode>();
        public IEnumerable<ITexturePackerNode> Children => _childList;
    }
}
