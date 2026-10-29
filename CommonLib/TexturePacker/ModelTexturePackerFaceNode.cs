using System.Linq;
using CommonLib.Imaging;
using CommonLib.SGL;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerFaceNode {
        public ModelTexturePackerFaceNode(ModelTexturePackerStrategy strategy, ISGL_ModelFace face, IAnimatableTexture texture) {
            Strategy = strategy;
            Face     = face;
            Texture  = texture;
            TexSize  = (texture == null) ? 0 : texture.Width * texture.Height;
            Rotation = DetermineRotation();
            Flip     = DetermineFlip();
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

        public int GetConnectionCount() {
            // TODO: The actual thing
            return 0;
        }
    }
}
