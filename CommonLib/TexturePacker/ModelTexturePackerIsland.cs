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
            island.PlaceFaces(force: false);
            island.PlaceFaces(force: true);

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

        private void PlaceFaces(bool force) {
            while (TryPlaceFace(force))
                ; // noop
        }

        private bool TryPlaceFace(bool force) {
            // Fetch unplaced faces connected to the current island
            var candidateFaces = GetConnectedFacesToPlace(ignoreNotPlaced: !force);
            if (!candidateFaces.Any())
                return false;

            // Sort candidates using a composite score:
            // 1. Edge onnection count (descending)
            // 2. Edge connection score (decsending):
            candidateFaces = candidateFaces
                .OrderByDescending(f => f.FaceTo.GetConnectionCount())
                .ThenByDescending(f => f.GetEdgeConnectionScore() * f.FaceTo.TexSize)
                .ToArray();

            foreach (var cf in candidateFaces) {
                bool placed = force ? ForcePlaceFace(cf.FaceTo) : TryPlaceFaceInIdealSlot(cf.FaceTo);
                if (!placed && force) {
                    // Ideal slot unavailable in pass 1; defer for pass 2
                    throw new InvalidOperationException("Forced placement failed; this should always succeed");
                }
            }

            return true;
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
