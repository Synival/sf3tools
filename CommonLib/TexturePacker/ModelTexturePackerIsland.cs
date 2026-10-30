using System;
﻿using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using CommonLib.Imaging;
using CommonLib.Types;
using CommonLib.Utils;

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
            island.PlaceFaces();
            islandOut = island;

            return true;
        }

        private ModelTexturePackerIsland(ModelTexturePackerStrategyInternalResources resources, ModelTexturePackerFaceNode startFace) {
            _internalResources = resources;
            MarkAsPlaced(startFace, 0);
        }

        public bool TryPlaceFaceInIdealSlot(ModelTexturePackerFaceConnection faceConnection) {
            var faceTo = faceConnection.FaceTo;
            (faceTo.X, faceTo.Y) = GetIdealFaceNodePosition(faceConnection);

            if (_facesPlaced.Any(x => x.InnerRect.IntersectsWith(faceTo.InnerRect))) {
                (faceTo.X, faceTo.Y) = (0, 0);
                MarkAsNotPlaced(faceConnection.FaceTo);
                return false;
            }

            MarkAsPlaced(faceConnection.FaceTo, faceConnection.Score);
            return true;
        }

        public (int, int) GetIdealFaceNodePosition(ModelTexturePackerFaceConnection faceConnection) {
            var from     = faceConnection.FaceFrom;
            var to       = faceConnection.FaceTo;
            var padding  = from.Padding + to.Padding;
            var fromRect = from.InnerRect;

            switch (faceConnection.Edge) {
                case EdgeType.Top:    return (fromRect.X, fromRect.Top - padding - (int) Math.Ceiling(to.Height / 2.0f));
                case EdgeType.Right:  return (fromRect.Right + padding + (int) Math.Floor(to.Width / 2.0f), fromRect.Y);
                case EdgeType.Bottom: return (fromRect.X, fromRect.Bottom + padding + (int) Math.Floor(to.Height / 2.0f));
                case EdgeType.Left:   return (fromRect.Left  - padding - (int) Math.Ceiling(to.Width / 2.0f), fromRect.Y);
                default: throw new InvalidOperationException($"Unknown case {faceConnection.Edge}");
            }
        }

        public void Commit() {
            // TODO: The actual thing
            int padding = _internalResources.Padding;

            foreach (var face in _facesPlaced) {
                // TODO: Would be cool to have these, too.
                if (face.Texture == null)
                    continue;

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

        private void PlaceFaces() {
            while (TryPlaceFace())
                ; // noop
        }

        private bool TryPlaceFace() {
            // Fetch unplaced faces connected to the current island
            var candidateFaces = GetFacesConnectedToPlaced();
            if (!candidateFaces.Any())
                return false;

            var facePlaced = false;
            foreach (var cf in candidateFaces) {
                // It's possible that this was already placed in the loop because there were two versions of the same connection.
                // Skip it if possible.
                if (!IsPlacableFace(cf.FaceTo))
                    continue;

                if (TryPlaceFaceInIdealSlot(cf))
                    facePlaced = true;
            }

            return facePlaced;
        }

        private ModelTexturePackerFaceConnection[] GetFacesConnectedToPlaced() {
            var faces = new Dictionary<ModelTexturePackerFaceNode, ModelTexturePackerFaceConnection>();
            foreach (var placedFace in _facesPlaced) {
                var placedFaceVertices = placedFace.Face.VertexIndices.ToArray();
                foreach (var connectedEdge in placedFace.ConnectedEdges) {
                    bool placedEdgeLowToHigh = PolygonUtils.FindEdgeForGLQuad(placedFaceVertices, connectedEdge.LowerIdx, connectedEdge.HigherIdx).HasValue ? true : false;

                    foreach (var connectedFace in connectedEdge.ConnectedFaces) {
                        // Face can't be connected to itself. Skip.
                        if (connectedFace == placedFace)
                            continue;

                        // Face must be available to place and not already attempted in this island.
                        if (!IsPlacableFace(connectedFace))
                            continue;

                        // Edges must have the opposite order to be connected. Just one of those 3D math things.
                        var connectedFaceVertices = placedFace.Face.VertexIndices.ToArray();
                        bool connectedEdgeLowToHigh = PolygonUtils.FindEdgeForGLQuad(connectedFaceVertices, connectedEdge.LowerIdx, connectedEdge.HigherIdx).HasValue ? true : false;
                        if (placedEdgeLowToHigh == connectedEdgeLowToHigh)
                            continue;

                        // Looks like we can try this! Calculate the score for the connection. Prioritize more-connected notes with big textures.
                        // We want the *lowest* score to have highest priority, so it's a bit inverted.
                        var score = placedFace.Score + (100000 / (placedFace.TexSize * placedFace.ConnectedEdges.Count));

                        // All done! Looks like we can consider placing this.
                        faces.Add(connectedFace, new ModelTexturePackerFaceConnection(
                            placedFace,
                            PolygonUtils.FindEdgeForGLQuad(placedFace.Face.VertexIndices.ToArray(), connectedEdge.LowerIdx, connectedEdge.HigherIdx, placedFace.Rotation).Value,
                            connectedFace,
                            score
                        ));
                    }
                }
            }

            return faces.Values.OrderBy(x => x.Score).ToArray();
        }

        private bool IsPlacableFace(ModelTexturePackerFaceNode face)
            => _internalResources.FacesToPlace.Contains(face) || _facesNotPlaced.Contains(face);

        private void MarkAsPlaced(ModelTexturePackerFaceNode face, int score) {
            if (_internalResources.FacesToPlace.Contains(face)) {
                face.Score = score;
                _internalResources.FacesToPlace.Remove(face);
                _facesPlaced.Add(face);
                _facesNotPlaced.Remove(face);
            }
        }

        private void MarkAsNotPlaced(ModelTexturePackerFaceNode face) {
            if (!_internalResources.FacesToPlace.Contains(face)) {
                _internalResources.FacesToPlace.Add(face);
                _facesPlaced.Remove(face);
                _facesNotPlaced.Add(face);
            }
        }

        private ModelTexturePackerStrategyInternalResources _internalResources = null;
        private HashSet<ModelTexturePackerFaceNode> _facesPlaced     = new HashSet<ModelTexturePackerFaceNode>();
        private HashSet<ModelTexturePackerFaceNode> _facesNotPlaced  = new HashSet<ModelTexturePackerFaceNode>();
    };
}
