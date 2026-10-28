namespace CommonLib.TexturePacker {
    public class ModelTexturePackerFaceConnection {
        public ModelTexturePackerFaceConnection(ModelTexturePackerFaceNode faceFrom, ModelTexturePackerEdge edge, ModelTexturePackerFaceNode faceTo) {
            FaceFrom = faceFrom;
            Edge     = edge;
            FaceTo   = faceTo;
        }

        public readonly ModelTexturePackerFaceNode FaceFrom;
        public readonly ModelTexturePackerEdge     Edge;
        public readonly ModelTexturePackerFaceNode FaceTo;

        public float GetEdgeConnectionScore() {
            // TODO: The actual thing
            return 1.0f;
        }
    }
}
