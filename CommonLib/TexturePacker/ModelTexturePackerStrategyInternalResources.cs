using System.Collections.Generic;
using System.Linq;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerStrategyInternalResources {
        public ModelTexturePackerFaceNode GetBiggestFaceToPlace()
            => FacesToPlace.OrderByDescending(x => x.TexSize).FirstOrDefault();

        // TODO: Wrong node type!
        public LazyTexturePackerStrategy RootNode = null;
        public List<ModelTexturePackerFaceNode> FacesToPlace = new List<ModelTexturePackerFaceNode>();
    }
}
