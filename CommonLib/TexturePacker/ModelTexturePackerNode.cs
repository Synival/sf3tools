using System.Collections.Generic;
using System.Drawing;
using CommonLib.Imaging;
using CommonLib.Types;
using CommonLib.SGL;
using System.Linq;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerNode : ITexturePackerNode {
        public ModelTexturePackerNode(ISGL_ModelFace face, IAnimatedTextureFrame tex, Rectangle innerRect, Rectangle outerRect, TextureRotateType rotation, TextureFlipType flip) {
            Face      = face;
            Texture   = tex;
            InnerRect = innerRect;
            OuterRect = outerRect;
            Rotation  = rotation;
            Flip      = flip;

            UpdateChildren();
        }

        public ISGL_ModelFace Face { get; }
        public IAnimatedTextureFrame Texture { get; }
        public Rectangle InnerRect { get; }
        public Rectangle OuterRect { get; }

        public TextureRotateType Rotation { get; }
        public TextureFlipType Flip { get; }

        private Dictionary<ModelTexturePackerEdge, ModelTexturePackerNode> _childrenList = new Dictionary<ModelTexturePackerEdge, ModelTexturePackerNode>() {
            { ModelTexturePackerEdge.Top,    null },
            { ModelTexturePackerEdge.Right,  null },
            { ModelTexturePackerEdge.Bottom, null },
            { ModelTexturePackerEdge.Left,   null },
        };

        private void UpdateChildren()
            => Children = _childrenList.Values.Where(x => x != null).ToList();

        public IEnumerable<ITexturePackerNode> Children { get; private set; }
    }
}
