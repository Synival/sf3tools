using CommonLib.Types;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerFaceConnection {
        public ModelTexturePackerFaceConnection(
            ModelTexturePackerFaceNode faceFrom,
            EdgeType edge,
            ModelTexturePackerFaceNode faceTo,
            int score,
            TextureRotateType? toRotate,
            bool isFittedTriangle
        ) {
            FaceFrom = faceFrom;
            Edge     = edge;
            FaceTo   = faceTo;
            Score    = score;
            ToRotate = toRotate;
            IsFittedTriangle = isFittedTriangle;
        }

        public override string ToString() => $"({FaceFrom} => {Edge} => {FaceTo})";

        public readonly ModelTexturePackerFaceNode FaceFrom;
        public readonly EdgeType Edge;
        public readonly ModelTexturePackerFaceNode FaceTo;
        public readonly int Score;
        public readonly TextureRotateType? ToRotate;
        public readonly bool IsFittedTriangle;
    }
}
