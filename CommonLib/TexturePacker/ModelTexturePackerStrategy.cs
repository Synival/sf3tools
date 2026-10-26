using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using CommonLib.Imaging;
using CommonLib.SGL;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerStrategy : ITexturePackerStrategyImpl {
        public class FaceNode {
            public FaceNode(ModelTexturePackerStrategy strategy, ISGL_ModelFace face, IAnimatableTexture texture) {
                Strategy = strategy;
                Face     = face;
                Texture  = texture;
                TexSize  = (texture == null) ? 0 : texture.Width * texture.Height;
                Rotation = DetermineRotation();
                Flip     = DetermineFlip();
            }

            private TextureRotateType DetermineRotation() {
                var points = Face.VertexIndices.Select(x => Strategy.Model.Vertices[x]).ToArray();
                return (TextureRotateType) ((4 - (int) PolygonUtils.GetClosestWorldOrientationForTexture(points)) % 4);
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

        private class Island {
            public Island(ModelTexturePackerStrategy strategy, FaceNode startFace) {
                Strategy = strategy;
                MarkAsPlaced(startFace);
            }

            public FaceConnection[] GetConnectedFacesToPlace(bool ignoreNotPlaced) {
                // TODO: The actual thing
                return new FaceConnection[0];
            }

            public bool TryPlaceFaceInIdealSlot(FaceNode face) {
                // TODO: The actual thing
                MarkAsNotPlaced(face);
                return true;
            }

            public bool ForcePlaceFace(FaceNode face) {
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

                    _ = Strategy._rootNode.Add(new ModelTexturePackerNode(face.Face, tex,
                        new Rectangle(Strategy._rootNode.OuterRect.Right + padding, padding, w, h),
                        new Rectangle(Strategy._rootNode.OuterRect.Right, 0, w + padding * 2, h + padding * 2),
                        face.Flip, face.Rotation
                    ));
                }
                _facesPlaced.Clear();
                _facesNotPlaced.Clear();
            }

            private void MarkAsPlaced(FaceNode face) {
                if (Strategy._facesToPlace.Remove(face) || _facesNotPlaced.Remove(face))
                    _facesPlaced.Add(face);
            }

            private void MarkAsNotPlaced(FaceNode face) {
                if (Strategy._facesToPlace.Remove(face) || _facesPlaced.Remove(face))
                    _facesNotPlaced.Add(face);
            }

            public ModelTexturePackerStrategy Strategy { get; }

            private List<FaceNode> _facesPlaced    = new List<FaceNode>();
            private List<FaceNode> _facesNotPlaced = new List<FaceNode>();
        };

        private class FaceConnection {
            public FaceConnection(FaceNode faceFrom, ModelTexturePackerEdge edge, FaceNode faceTo) {
                FaceFrom = faceFrom;
                Edge     = edge;
                FaceTo   = faceTo;
            }

            public readonly FaceNode FaceFrom;
            public readonly ModelTexturePackerEdge Edge;
            public readonly FaceNode FaceTo;

            public float GetEdgeConnectionScore() {
                // TODO: The actual thing
                return 1.0f;
            }
        }

        public ModelTexturePackerStrategy(ISGL_Model model, IReadOnlyDictionary<int, IAnimatableTexture> texCollection, int padding = 0) {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (texCollection == null)
                throw new ArgumentNullException(nameof(texCollection));

            Model   = model;
            Padding = padding;

            foreach (var face in GetFacesAndTextures(model, texCollection))
                Add(face);

            // TODO: wrong!
            _rootNode = new LazyTexturePackerStrategy(Padding);
            if (NeedsFinish)
                Finish();
        }

        private FaceNode[] GetFacesAndTextures(ISGL_Model model, IReadOnlyDictionary<int, IAnimatableTexture> texCollection) {
            return model.Faces
                .Where(x => x.Attributes.UseTexture)
                .Select(x => new FaceNode(this, face: x, texture: texCollection.TryGetValue(x.Attributes.TextureNo, out var tex) ? tex : null))
                .Where(x => x.Texture != null)
                .ToArray();
        }

        public bool NeedsFinish => _facesToPlace.Any();

        public void Finish() {
            if (!NeedsFinish)
                return;

            // Execute until all faces have been placed into one or more islands.
            while (true) {
                // Find the largest unplaced quad globally to use as the seed for a new island
                FaceNode startFace = GetBiggestFaceToPlace();
                if (startFace == null) 
                    break; // All faces have been successfully placed

                Island island = new Island(this, startFace);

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

        private FaceNode GetBiggestFaceToPlace()
            => _facesToPlace.OrderByDescending(x => x.TexSize).FirstOrDefault();

        public ITexturePackerNode Add(IAnimatedTextureFrame tex)
            => throw new NotSupportedException("Can't add standalone texturess for " + nameof(ModelTexturePackerStrategy));

        public void Add(FaceNode face)
            => _facesToPlace.Add(face);

        // TODO: Wrong node type!
        private LazyTexturePackerStrategy _rootNode = null;
        private List<FaceNode> _facesToPlace = new List<FaceNode>();

        public ISGL_Model Model { get; }
        public int Padding { get; }
        public ITexturePackerNode RootNode => _rootNode;
    }
}
