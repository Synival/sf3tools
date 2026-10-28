using System.Collections.Generic;
using System.Drawing;
using CommonLib.Imaging;
using CommonLib.Types;
using CommonLib.SGL;
using System.Linq;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerNode : ITexturePackerNode {
        public ModelTexturePackerNode(ISGL_ModelFace face, IAnimatedTextureFrame tex, Rectangle innerRect, Rectangle outerRect, TextureFlipType flip, TextureRotateType rotation) {
            Face      = face;
            Texture   = tex;
            InnerRect = innerRect;
            OuterRect = outerRect;
            Rotation  = rotation;
            PreFlip   = flip;

            // This is to account for how SF3 models are naturally flipped by the time the are rendered, making all textures backward.
            PostFlip  = TextureFlipType.Horizontal;

            UpdateChildren();
        }

        public ISGL_ModelFace Face { get; }
        public IAnimatedTextureFrame Texture { get; }
        public Rectangle InnerRect { get; }
        public Rectangle OuterRect { get; }

        public TextureFlipType PreFlip { get; }
        public TextureRotateType Rotation { get; }
        public TextureFlipType PostFlip { get; }

        private Dictionary<ModelTexturePackerEdgeType, ModelTexturePackerNode> _childrenList = new Dictionary<ModelTexturePackerEdgeType, ModelTexturePackerNode>() {
            { ModelTexturePackerEdgeType.Top,    null },
            { ModelTexturePackerEdgeType.Right,  null },
            { ModelTexturePackerEdgeType.Bottom, null },
            { ModelTexturePackerEdgeType.Left,   null },
        };

        private void UpdateChildren()
            => Children = _childrenList.Values.Where(x => x != null).ToList();

        public IEnumerable<ITexturePackerNode> Children { get; private set; }
    }
}
