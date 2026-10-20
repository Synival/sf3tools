using System;
using System.Collections.Generic;
using System.Linq;
using CommonLib.Imaging;
using CommonLib.SGL;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerStrategy : ITexturePackerStrategyImpl {
        public class FaceWithTexture {
            public FaceWithTexture(ISGL_ModelFace face, IAnimatableTexture texture) {
                Face     = face;
                Texture  = texture;
                IsPlaced = false;
            }

            public readonly ISGL_ModelFace Face;
            public readonly IAnimatableTexture Texture;

            public bool IsPlaced = false;
            public bool CouldntPlace = false;
        }

        public ModelTexturePackerStrategy(ISGL_Model model, IReadOnlyDictionary<int, IAnimatableTexture> texCollection, int padding = 0) {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (texCollection == null)
                throw new ArgumentNullException(nameof(texCollection));

            Padding = padding;

            foreach (var ft in GetFacesAndTextures(model, texCollection))
                Add(ft);

            // TODO: wrong!
            _rootNode = new LazyTexturePackerStrategy(Padding);
            if (NeedsFinish)
                Finish();
        }

        private static FaceWithTexture[] GetFacesAndTextures(ISGL_Model model, IReadOnlyDictionary<int, IAnimatableTexture> texCollection) {
            return model.Faces
                .Where(x => x.Attributes.UseTexture)
                .Select(x => new FaceWithTexture(face: x, texture: texCollection.TryGetValue(x.Attributes.TextureNo, out var tex) ? tex : null))
                .Where(x => x.Texture != null)
                .ToArray();
        }

        public bool NeedsFinish => _faceToPlace.Any();

        public void Finish() {
            if (!NeedsFinish)
                return;

            // TODO: Actually do the right thing!
            foreach (var ft in _faceToPlace)
                _rootNode.Add(new MockAnimatedTextureFrame(ft.Texture));
            _faceToPlace.Clear();

            return;
        }

        public ITexturePackerNode Add(IAnimatedTextureFrame tex)
            => throw new NotSupportedException("Can't add standalone texturess for " + nameof(ModelTexturePackerStrategy));

        public void Add(FaceWithTexture ft)
            => _faceToPlace.Add(ft);

        // TODO: Wrong node type!
        private LazyTexturePackerStrategy _rootNode = null;
        private List<FaceWithTexture> _faceToPlace = new List<FaceWithTexture>();

        public int Padding { get; }
        public ITexturePackerNode RootNode => _rootNode;
    }
}
