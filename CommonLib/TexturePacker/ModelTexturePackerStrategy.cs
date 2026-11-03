using System;
using System.Collections.Generic;
using System.Linq;
using CommonLib.Imaging;
using CommonLib.SGL;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerStrategy : ITexturePackerStrategyImpl {
        public ModelTexturePackerStrategy(ISGL_Model model, IReadOnlyDictionary<int, IAnimatableTexture> texCollection, int islandPadding, int facePadding) {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (texCollection == null)
                throw new ArgumentNullException(nameof(texCollection));

            _internalResources = new ModelTexturePackerStrategyInternalResources(islandPadding, facePadding);
            Model = model;

            var edges = model.Faces
                .SelectMany(x => ModelTexturePackerEdge.FromFace(x))
                .GroupBy(x => x.GetHashCode())
                .Select(x => x.First())
                .ToDictionary(x => x.GetHashCode(), x => x);

            var faces = GetFacesAndTextures(model, texCollection, edges);
            foreach (var face in faces)
                Add(face);

            if (NeedsFinish)
                Finish();
        }

        private ModelTexturePackerFaceNode[] GetFacesAndTextures(ISGL_Model model, IReadOnlyDictionary<int, IAnimatableTexture> texCollection, Dictionary<int, ModelTexturePackerEdge> edges) {
            var vertices = model.Vertices.ToArray();
            var faces = model.Faces
                .Select(x => new ModelTexturePackerFaceNode(
                    this,
                    face: x,
                    modelVertices: vertices,
                    texture: (x.Attributes.UseTexture && texCollection.TryGetValue(x.Attributes.TextureNo, out var tex)) ? tex : null,
                    edges, _internalResources.FacePadding
                ))
                .ToArray();
            var maxTexelDensity = faces.Any() ? faces.Max(x => x.TexelDensity) : 1.0f;
            foreach (var f in faces)
                f.RelativeTexelDensity = f.TexelDensity / maxTexelDensity;
            return faces;
        }

        public bool NeedsFinish => _internalResources.NeedsFinish();

        public void Finish() {
            if (!NeedsFinish)
                return;

            // Execute until all faces have been placed into one or more islands.
            while (ModelTexturePackerIsland.TryCreate(_internalResources, out var island)) {
                // Finalize and commit the completed island layout to the editing atlas
                island.Commit();
            }
        }

        public ITexturePackerNode Add(IAnimatedTextureFrame tex)
            => throw new NotSupportedException("Can't add standalone texturess for " + nameof(ModelTexturePackerStrategy));

        public void Add(ModelTexturePackerFaceNode face)
            => _internalResources.Add(face);

        public ISGL_Model Model { get; }
        public int Padding => _internalResources.IslandPadding;
        public ITexturePackerNode RootNode => _internalResources.RootNode;

        private readonly ModelTexturePackerStrategyInternalResources _internalResources;
    }
}
