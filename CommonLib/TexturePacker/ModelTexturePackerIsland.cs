using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using CommonLib.Imaging;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerIsland {
        public static bool TryCreate(ModelTexturePackerStrategyInternalResources resources, out ModelTexturePackerIsland islandOut) {
            // Find the largest unplaced quad globally to use as the seed for a new island
            ModelTexturePackerFaceNode startFace = resources.GetBiggestFaceToPlace();
            if (startFace == null) {
                islandOut = null;
                return false; // All faces have been successfully placed
            }

            var island = new ModelTexturePackerIsland(resources, startFace);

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

            islandOut = island;
            return true;
        }

        private ModelTexturePackerIsland(ModelTexturePackerStrategyInternalResources resources, ModelTexturePackerFaceNode startFace) {
            _internalResources = resources;
            MarkAsPlaced(startFace);
        }

        public ModelTexturePackerFaceConnection[] GetConnectedFacesToPlace(bool ignoreNotPlaced) {
            // TODO: The actual thing
            return new ModelTexturePackerFaceConnection[0];
        }

        public bool TryPlaceFaceInIdealSlot(ModelTexturePackerFaceNode face) {
            // TODO: The actual thing
            MarkAsNotPlaced(face);
            return true;
        }

        public bool ForcePlaceFace(ModelTexturePackerFaceNode face) {
            // TODO: The actual thing
            MarkAsPlaced(face);
            return true;
        }

        public void Commit() {
            // TODO: The actual thing
            const int padding = 1;

            foreach (var face in _facesPlaced) {
                var tex = new MockAnimatedTextureFrame(face.Texture);

                // Rotate the node bounding boxes if 90 or 270 degrees.
                (var w, var h) = (tex.Width, tex.Height);
                if (((int) face.Rotation) % 2 == 1)
                    (w, h) = (h, w);

                _ = _internalResources.RootNode.Add(new ModelTexturePackerNode(face.Face, tex,
                    new Rectangle(_internalResources.RootNode.OuterRect.Right + padding, padding, w, h),
                    new Rectangle(_internalResources.RootNode.OuterRect.Right, 0, w + padding * 2, h + padding * 2),
                    face.Flip, face.Rotation
                ));
            }
            _facesPlaced.Clear();
            _facesNotPlaced.Clear();
        }

        private void MarkAsPlaced(ModelTexturePackerFaceNode face) {
            if (_internalResources.FacesToPlace.Remove(face) || _facesNotPlaced.Remove(face))
                _facesPlaced.Add(face);
        }

        private void MarkAsNotPlaced(ModelTexturePackerFaceNode face) {
            if (_internalResources.FacesToPlace.Remove(face) || _facesPlaced.Remove(face))
                _facesNotPlaced.Add(face);
        }

        private ModelTexturePackerStrategyInternalResources _internalResources = null;
        private List<ModelTexturePackerFaceNode> _facesPlaced    = new List<ModelTexturePackerFaceNode>();
        private List<ModelTexturePackerFaceNode> _facesNotPlaced = new List<ModelTexturePackerFaceNode>();
    };
}
