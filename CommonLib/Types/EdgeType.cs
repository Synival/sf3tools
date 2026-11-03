namespace CommonLib.Types {
    public enum EdgeType {
        Top    = 0,
        Right  = 1,
        Bottom = 2,
        Left   = 3
    }

    public static class EdgeTypeExtensions {
        public static EdgeType FlipH(this EdgeType edge) {
            switch (edge) {
                case EdgeType.Top:    return EdgeType.Top;
                case EdgeType.Right:  return EdgeType.Left;
                case EdgeType.Bottom: return EdgeType.Bottom;
                case EdgeType.Left:   return EdgeType.Right;
                default:              return EdgeType.Top;
            }
        }
    }
}
