using System;
﻿using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using CommonLib.Imaging;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerIsland {
        public static bool TryCreate(ModelTexturePackerStrategyInternalResources resources, out ModelTexturePackerIsland islandOut) {
            // Find the largest unplaced quad globally to use as the seed for a new island
            ModelTexturePackerFaceNode startFace = resources.GetFirstFaceToPlace();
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
            var pos = GetIdealFaceNodePosition(faceConnection.FaceFrom, faceConnection.Edge, faceTo);
            faceTo.Position((int) pos.X, (int) pos.Y);

            var firstConflict = _facesPlaced.FirstOrDefault(x => x.InnerRect.IntersectsWith(faceTo.InnerRect));
            if (firstConflict != null) {
                faceTo.Position(0, 0);
                return false;
            }

            MarkAsPlaced(faceTo, faceConnection.Score);
            return true;
        }

        public Vector2 GetIdealFaceNodePosition(ModelTexturePackerFaceNode faceFrom, EdgeType edge, ModelTexturePackerFaceNode faceTo) {
            var padding  = Math.Max(faceFrom.Padding, faceTo.Padding);
            var fromRect = faceFrom.InnerRect;

            switch (edge) {
                case EdgeType.Top:    return new Vector2(faceFrom.X, fromRect.Top    - padding - (int) Math.Ceiling(faceTo.TexHeight / 2.0f));
                case EdgeType.Bottom: return new Vector2(faceFrom.X, fromRect.Bottom + padding + (int) Math.Floor  (faceTo.TexHeight / 2.0f));

                // These are intentionally flipped to account for how every model is horizontally flipped.
                case EdgeType.Right: return  new Vector2(fromRect.Right + padding + (int) Math.Floor  (faceTo.TexWidth / 2.0f), faceFrom.Y);
                case EdgeType.Left:  return  new Vector2(fromRect.Left  - padding - (int) Math.Ceiling(faceTo.TexWidth / 2.0f), faceFrom.Y);

                default: throw new InvalidOperationException($"Unknown case {edge}");
            }
        }

        public void Commit() {
            var maxOuterRight = (_internalResources.RootNode.InnerRect.Width == 0)
                ? 0 : _internalResources.RootNode.OuterRect.Right + _internalResources.IslandPadding;

            var islandMinOuterLeft = _facesPlaced.Min(x => x.OuterRect.Left);
            var islandMinOuterTop  = _facesPlaced.Min(x => x.OuterRect.Top);

            var xOffset = -islandMinOuterLeft + maxOuterRight;
            var yOffset = -islandMinOuterTop;

            int colorTexIdx = 0;
            foreach (var face in _facesPlaced) {
                var tex = new MockAnimatedTextureFrame(face.Texture ?? new ModelTexturePackerColorTexture(0, (colorTexIdx++) + 1000, (ushort) (face.Face.Attributes.ColorNo | 0x8000)));

                // Rotate the node bounding boxes if 90 or 270 degrees.
                _ = _internalResources.RootNode.Add(new ModelTexturePackerNode(
                    face.Face, tex,
                    new Rectangle(face.InnerRect.X + xOffset, face.InnerRect.Y + yOffset, face.InnerRect.Width, face.InnerRect.Height),
                    new Rectangle(face.OuterRect.X + xOffset, face.OuterRect.Y + yOffset, face.OuterRect.Width, face.OuterRect.Height),
                    face.Flip, face.Rotation, face.TriangleCorner
                ));
            }

            _facesPlaced.Clear();
        }

        private void PlaceFaces() {
            while (TryPlaceFace())
                ; // noop
        }

        private bool TryPlaceFace() {
            // Fetch unplaced faces connected to the current island
            var candidateFaces = GetBestConnectedFacesToPlace();

            foreach (var face in candidateFaces)
                if (TryPlaceFaceInIdealSlot(face))
                    return true;

            return false;
        }

        private ModelTexturePackerFaceConnection[] GetBestConnectedFacesToPlace() {
            var faces = new List<ModelTexturePackerFaceConnection>();
            foreach (var placedFace in _facesPlaced) {
                var placedFaceVertices = placedFace.Face.VertexIndices.ToArray();
                foreach (var connectedEdge in placedFace.ConnectedEdges) {
                    var placedEdge1 = PolygonUtils.FindEdgeForGLQuad(placedFaceVertices, connectedEdge.LowerIdx, connectedEdge.HigherIdx, placedFace.Rotation.Reverse());
                    var placedEdge2 = PolygonUtils.FindEdgeForGLQuad(placedFaceVertices, connectedEdge.HigherIdx, connectedEdge.LowerIdx, placedFace.Rotation.Reverse());
                    var placedEdgeLowToHigh = placedEdge1.HasValue;
                    var placedEdge = (placedEdge1 ?? placedEdge2.Value).FlipH();

                    foreach (var connectedFace in connectedEdge.ConnectedFaces) {
                        // Face can't be connected to itself. Skip.
                        if (connectedFace == placedFace)
                            continue;

                        // Face must be available to place and not already attempted in this island.
                        if (!IsPlacableFace(connectedFace))
                            continue;

                        // Edges must have the opposite order to be connected. Just one of those 3D math things.
                        var connectedFaceVertices = connectedFace.Face.VertexIndices.ToArray();
                        var connectedEdgeBack1 = PolygonUtils.FindEdgeForGLQuad(connectedFaceVertices, connectedEdge.LowerIdx, connectedEdge.HigherIdx, connectedFace.Rotation.Reverse());
                        var connectedEdgeBack2 = PolygonUtils.FindEdgeForGLQuad(connectedFaceVertices, connectedEdge.HigherIdx, connectedEdge.LowerIdx, connectedFace.Rotation.Reverse());
                        var connectedEdgeBackLowToHigh = connectedEdgeBack1.HasValue;
                        if (placedEdgeLowToHigh == connectedEdgeBackLowToHigh)
                            continue;
                        var connectedEdgeBack = (connectedEdgeBack1 ?? connectedEdgeBack2.Value).FlipH();

                        // Looks like we can try this! Calculate the score for the connection. Try to place the closest vert from the island center, penalizing vertical distance.
                        // We want the *lowest* score to have highest priority, so it's a bit inverted.
                        var idealPos = GetIdealFaceNodePosition(placedFace, placedEdge, connectedFace);
                        var score = (int) new Vector2(idealPos.X, idealPos.Y * 3).Length();

                        if (connectedFace.TriangleCorner.HasValue)
                            score += 2_500;
                        if (((int) placedEdge + 2) % 4 != (int) connectedEdgeBack)
                            score += 5_000;
                        if (placedFace.TriangleCorner.HasValue)
                            score += 10_000;

                        // All done! Looks like we can consider placing this.
                        faces.Add(new ModelTexturePackerFaceConnection(placedFace, placedEdge, connectedFace, score));
                    }
                }
            }

            return faces.OrderBy(x => x.Score).ToArray();
        }

        private bool IsPlacableFace(ModelTexturePackerFaceNode face)
            => _internalResources.FacesToPlace.Contains(face);

        private void MarkAsPlaced(ModelTexturePackerFaceNode face, int score) {
            face.Score = score;
            _internalResources.FacesToPlace.Remove(face);
            _facesPlaced.Add(face);
        }

        private ModelTexturePackerStrategyInternalResources _internalResources = null;
        private HashSet<ModelTexturePackerFaceNode> _facesPlaced = new HashSet<ModelTexturePackerFaceNode>();
    };
}
