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
            MarkAsPlaced(startFace, 0, null);
        }

        public bool TryPlaceFaceInIdealSlot(ModelTexturePackerFaceConnection faceConnection) {
            var faceTo = faceConnection.FaceTo;

            // Try it with adjusted rotation based on the connection.
            var oldRotate = faceTo.Rotation;
            if (faceConnection.ToRotate.HasValue)
                faceTo.Rotation = faceConnection.ToRotate.Value;

            var pos = GetIdealFaceNodePosition(faceConnection.FaceFrom, faceConnection.Edge, faceTo);
            faceTo.Position((int) pos.X, (int) pos.Y);

            var firstConflict = _facesPlaced.FirstOrDefault(x => x.InnerRect.IntersectsWith(faceTo.InnerRect));
            if (firstConflict != null) {
                // Reset proposed position and rotation.
                faceTo.Rotation = oldRotate;
                faceTo.Position(0, 0);
                return false;
            }

            MarkAsPlaced(faceTo, faceConnection.Score, faceConnection.IsFittedTriangle ? faceConnection.FaceFrom : null);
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

                    var edgesAreVertical = (placedEdge == EdgeType.Left || placedEdge == EdgeType.Right);
                    var dimensions1 = edgesAreVertical ? placedFace.OuterRect.Height : placedFace.OuterRect.Width;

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
                        var score = (int) new Vector2(idealPos.X, idealPos.Y).Length();

                        var dimensions2 = edgesAreVertical ? connectedFace.OuterRect.Height : connectedFace.OuterRect.Width;
                        var dimensionFit = (dimensions1 > dimensions2) ? ((float) dimensions2 / dimensions1) : ((float) dimensions1 / dimensions2);
                        score += (int) (100f * (1.00f - dimensionFit));

                        if (connectedFace.TriangleCorner.HasValue)
                            score += 2_500;
                        if (((int) placedEdge + 2) % 4 != (int) connectedEdgeBack)
                            score += 5_000;
                        if (placedFace.TriangleCorner.HasValue)
                            score += 10_000;

                        // If placing a triangle, make the edges line up in some meaningful way.
                        TextureRotateType? newRot = null;
                        bool isFitted = false;
                        if (connectedFace.TriangleCorner.HasValue) {
                            CornerType GetTriangleCorner(CornerType rightAngleCorner, TextureRotateType rotate, TextureFlipType flip)
                                => (CornerType) (((int) rightAngleCorner.Flip(flip) + (int) rotate) % 4);

                            var placedTriCorner = placedFace.TriangleCorner.HasValue
                                ? GetTriangleCorner(placedFace.TriangleCorner.Value, placedFace.Rotation, placedFace.Flip) : (CornerType?) null;

                            // If fitting a triangle into another triangle, rotate the connecting triangle to the hyponeneuses fit.
                            bool ShouldFitTriangles() {
                                // Must fit to triangles that don't have a fitted hypoteneuse.
                                if (!placedTriCorner.HasValue)
                                    return false;
                                if (placedFace.TriangleFittedTo != null || placedFace.TriangleFittedFrom != null)
                                    return false;

                                // Two directions work for fitting -- make sure the direction is one of them.
                                var fittingEdge1 = (EdgeType) (((int) placedTriCorner.Value + 1) % 4);
                                var fittingEdge2 = (EdgeType) (((int) placedTriCorner.Value + 2) % 4);
                                return placedEdge == fittingEdge1 || placedEdge == fittingEdge2;
                            };
                            if (ShouldFitTriangles()) {
                                var targetCorner = (CornerType) (((int) placedTriCorner.Value + 2) % 4);

                                // Adjust rotation.
                                TextureRotateType GetFittingRotate() {
                                    for (int i = 0; i < 4; i++) {
                                        var r = (TextureRotateType) i;
                                        if (GetTriangleCorner(connectedFace.TriangleCorner.Value, r, connectedFace.Flip) == targetCorner)
                                            return r;
                                    }
                                    throw new InvalidOperationException($"One of those should have worked!");
                                };

                                var fittingRot = GetFittingRotate();
                                if (fittingRot != connectedFace.Rotation) {
                                    newRot = fittingRot;
                                    score += 1_000;
                                }

                                isFitted = true;
                            }
                            // Otherwise, rotate the closest way (1 CW or 1 CCW) so an edge lines up.
                            // (We should never be connecting to a hypoeneuse here, if the logic above is doing its job.)
                            else {
                                int EdgeRotateDir(CornerType rightAngleCorner, EdgeType edge) {
                                    switch (edge) {
                                        case EdgeType.Top:    return rightAngleCorner == CornerType.TopLeft     ? -1 : rightAngleCorner == CornerType.TopRight    ? 1 : 0;
                                        case EdgeType.Right:  return rightAngleCorner == CornerType.TopRight    ? -1 : rightAngleCorner == CornerType.BottomRight ? 1 : 0;
                                        case EdgeType.Bottom: return rightAngleCorner == CornerType.BottomRight ? -1 : rightAngleCorner == CornerType.BottomLeft  ? 1 : 0;
                                        case EdgeType.Left:   return rightAngleCorner == CornerType.BottomLeft  ? -1 : rightAngleCorner == CornerType.TopLeft     ? 1 : 0;
                                        default: return 0;
                                    }
                                }

                                var connectedTriCorner = GetTriangleCorner(connectedFace.TriangleCorner.Value, connectedFace.Rotation, connectedFace.Flip);
                                var dir = EdgeRotateDir(connectedTriCorner, placedEdge);
                                if (dir != 0) {
                                    score += 1_000;
                                    newRot = (TextureRotateType) ((((int) connectedFace.Rotation) + 4 + dir) % 4);
                                }
                            }
                        }

                        // All done! Looks like we can consider placing this.
                        faces.Add(new ModelTexturePackerFaceConnection(placedFace, placedEdge, connectedFace, score, newRot, isFitted));
                    }
                }
            }

            return faces.OrderBy(x => x.Score).ToArray();
        }

        private bool IsPlacableFace(ModelTexturePackerFaceNode face)
            => _internalResources.FacesToPlace.Contains(face);

        private void MarkAsPlaced(ModelTexturePackerFaceNode face, int score, ModelTexturePackerFaceNode fittedFrom) {
            face.Score = score;
            if (fittedFrom != null) {
                fittedFrom.TriangleFittedTo = face;
                face.TriangleFittedFrom = fittedFrom;
            }
            _internalResources.FacesToPlace.Remove(face);
            _facesPlaced.Add(face);
        }

        private ModelTexturePackerStrategyInternalResources _internalResources = null;
        private HashSet<ModelTexturePackerFaceNode> _facesPlaced = new HashSet<ModelTexturePackerFaceNode>();
    };
}
