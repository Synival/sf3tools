using System;
using System.Collections.Generic;
using System.Linq;
using CommonLib.Imaging;
using CommonLib.SGL;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerStrategy : ITexturePackerStrategyImpl {
        public ModelTexturePackerStrategy(ISGL_Model model, IReadOnlyDictionary<int, IAnimatableTexture> texCollection, int padding = 0) {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (texCollection == null)
                throw new ArgumentNullException(nameof(texCollection));

            _internalResources = new ModelTexturePackerStrategyInternalResources();

            Model   = model;
            Padding = padding;

            foreach (var face in GetFacesAndTextures(model, texCollection))
                Add(face);

            // TODO: wrong!
            _internalResources.RootNode = new LazyTexturePackerStrategy(Padding);
            if (NeedsFinish)
                Finish();
        }

        private ModelTexturePackerFaceNode[] GetFacesAndTextures(ISGL_Model model, IReadOnlyDictionary<int, IAnimatableTexture> texCollection) {
            return model.Faces
                .Where(x => x.Attributes.UseTexture)
                .Select(x => new ModelTexturePackerFaceNode(this, face: x, texture: texCollection.TryGetValue(x.Attributes.TextureNo, out var tex) ? tex : null))
                .Where(x => x.Texture != null)
                .ToArray();
        }

        public bool NeedsFinish => _internalResources.FacesToPlace.Any();

        public void Finish() {
            if (!NeedsFinish)
                return;

            // Execute until all faces have been placed into one or more islands.
            while (true) {
                // Find the largest unplaced quad globally to use as the seed for a new island
                ModelTexturePackerFaceNode startFace = GetBiggestFaceToPlace();
                if (startFace == null) 
                    break; // All faces have been successfully placed

                var island = new ModelTexturePackerIsland(_internalResources, startFace);

                // Two-pass island growing strategy:
                // Pass 1: Try placing faces only in their ideal structural locations
                // Pass 2: Force-place faces that couldn't be placed in the first pass
                for (int pass = 0; pass < 2; pass++) {
                    bool isFirstPass = (pass == 0);

                    while (true) {
                        // Fetch unplaced faces connected to the current island
                        var candidateFaces = island.GetConnectedFacesToPlace(ignoreNotPlaced: isFirstPass);
                        if (!candidateFaces.Any())
                            break;

                        // Sort candidates using a composite score:
                        // 1. Edge onnection count (descending)
                        // 2. Edge connection score (decsending):
                        candidateFaces = candidateFaces
                            .OrderByDescending(f => f.FaceTo.GetConnectionCount())
                            .ThenByDescending(f => f.GetEdgeConnectionScore() * f.FaceTo.TexSize)
                            .ToArray();

                        foreach (var cf in candidateFaces) {
                            bool placed = isFirstPass ? island.TryPlaceFaceInIdealSlot(cf.FaceTo) : island.ForcePlaceFace(cf.FaceTo);
                            if (!placed && !isFirstPass) {
                                // Ideal slot unavailable in pass 1; defer for pass 2
                                throw new InvalidOperationException("Forced placement failed; this should always succeed");
                            }
                        }
                    }
                }

                // Finalize and commit the completed island layout to the editing atlas
                island.Commit();
            }

            return;
        }

        private ModelTexturePackerFaceNode GetBiggestFaceToPlace()
            => _internalResources.FacesToPlace.OrderByDescending(x => x.TexSize).FirstOrDefault();

        public ITexturePackerNode Add(IAnimatedTextureFrame tex)
            => throw new NotSupportedException("Can't add standalone texturess for " + nameof(ModelTexturePackerStrategy));

        public void Add(ModelTexturePackerFaceNode face)
            => _internalResources.FacesToPlace.Add(face);

        private ModelTexturePackerStrategyInternalResources _internalResources;

        public ISGL_Model Model { get; }
        public int Padding { get; }
        public ITexturePackerNode RootNode => _internalResources.RootNode;
    }
}
