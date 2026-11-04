using CommonLib.Types;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerFaceConnection {
        public ModelTexturePackerFaceConnection(
            ModelTexturePackerFaceNode faceFrom,
            EdgeType edge,
            ModelTexturePackerFaceNode faceTo,
            int score
        ) {
            FaceFrom = faceFrom;
            Edge     = edge;
            FaceTo   = faceTo;
            Score    = score;
        }

        public override string ToString() => $"({FaceFrom} => {Edge} => {FaceTo})";

        public readonly ModelTexturePackerFaceNode FaceFrom;
        public readonly EdgeType Edge;
        public readonly ModelTexturePackerFaceNode FaceTo;
        public readonly int Score;
    }
}
