using System.Collections.Generic;
using System.Drawing;
using CommonLib.Imaging;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerIsland {
        public ModelTexturePackerIsland(ModelTexturePackerStrategyInternalResources resources, ModelTexturePackerFaceNode startFace) {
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
