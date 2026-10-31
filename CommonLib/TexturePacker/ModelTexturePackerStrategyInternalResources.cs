using System.Collections.Generic;
using System.Linq;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerStrategyInternalResources {
        public ModelTexturePackerStrategyInternalResources(int islandPadding, int facePadding) {
            IslandPadding = islandPadding;
            FacePadding   = facePadding;
            RootNode = new LazyTexturePackerStrategy(islandPadding);
        }

        public bool NeedsFinish()
            => FacesToPlace.Any();

        public void Add(ModelTexturePackerFaceNode face)
            => FacesToPlace.Add(face);

        public ModelTexturePackerFaceNode GetBiggestFaceToPlace()
            => FacesToPlace.OrderByDescending(x => x.TexSize).FirstOrDefault();

        public readonly int FacePadding;
        public readonly int IslandPadding;

        // TODO: Wrong node type!
        public readonly LazyTexturePackerStrategy RootNode;
        public readonly HashSet<ModelTexturePackerFaceNode> FacesToPlace = new HashSet<ModelTexturePackerFaceNode>();
    }
}
