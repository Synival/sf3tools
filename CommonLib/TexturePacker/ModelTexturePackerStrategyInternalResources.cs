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

        public ModelTexturePackerFaceNode GetFirstFaceToPlace() {
            // Get the largest non-triangle followed by the largest triangle. Double the score if the normal is front-facing.
            var orderedBySize = FacesToPlace.OrderByDescending(x => x.TexSize * (x.FrontFacingScore + 1.0f)).ToArray();
            var nonTriangle = orderedBySize.FirstOrDefault(x => !x.TriangleCorner.HasValue);
            return nonTriangle ?? orderedBySize.FirstOrDefault();
        }

        public readonly int FacePadding;
        public readonly int IslandPadding;

        // TODO: Wrong node type!
        public readonly LazyTexturePackerStrategy RootNode;
        public readonly HashSet<ModelTexturePackerFaceNode> FacesToPlace = new HashSet<ModelTexturePackerFaceNode>();
    }
}
