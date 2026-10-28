using System.Collections.Generic;
using System.Linq;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerStrategyInternalResources {
        public ModelTexturePackerStrategyInternalResources(int padding) {
            Padding = padding;

            // TODO: wrong!
            RootNode = new LazyTexturePackerStrategy(Padding);
        }

        public ModelTexturePackerFaceNode GetBiggestFaceToPlace()
            => FacesToPlace.OrderByDescending(x => x.TexSize).FirstOrDefault();

        public readonly int Padding;

        // TODO: Wrong node type!
        public readonly LazyTexturePackerStrategy RootNode;
        public readonly List<ModelTexturePackerFaceNode> FacesToPlace = new List<ModelTexturePackerFaceNode>();
    }
}
