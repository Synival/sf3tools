namespace CommonLib.Types {
    public enum TextureFlipType {
        NoFlip,
        Horizontal,
        Vertical,
        Both,
    }

    public static class TextureFlipExtensions {
        public static TextureFlipType FlipH(this TextureFlipType type) {
            switch (type) {
                case TextureFlipType.NoFlip:     return TextureFlipType.Horizontal;
                case TextureFlipType.Horizontal: return TextureFlipType.NoFlip;
                case TextureFlipType.Vertical:   return TextureFlipType.Both;
                case TextureFlipType.Both:       return TextureFlipType.Vertical;
                default:                         return TextureFlipType.NoFlip;
            }
        }
    }
}
