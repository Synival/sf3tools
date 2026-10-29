namespace CommonLib.TexturePacker {
    public class ModelTexturePackerFaceConnection {
        public ModelTexturePackerFaceConnection(ModelTexturePackerFaceNode faceFrom, ModelTexturePackerEdgeType edge, ModelTexturePackerFaceNode faceTo, int score) {
            FaceFrom = faceFrom;
            Edge     = edge;
            FaceTo   = faceTo;
            Score    = score;
        }

        public readonly ModelTexturePackerFaceNode FaceFrom;
        public readonly ModelTexturePackerEdgeType Edge;
        public readonly ModelTexturePackerFaceNode FaceTo;
        public readonly int Score;
    }
}
