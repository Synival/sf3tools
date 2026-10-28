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
            while (ModelTexturePackerIsland.TryCreate(_internalResources, out var island)) {
                // Finalize and commit the completed island layout to the editing atlas
                island.Commit();
            }
        }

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
