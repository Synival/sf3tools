namespace CommonLib.Types {
    /// <summary>
    /// The calculations used for determining the normal of a POLYGON.
    /// </summary>
    public enum POLYGON_NormalCalculationMethod {
        /// <summary>
        /// (Shining Force 3 method) Only uses the top-right triangle.
        /// </summary>
        TopRightTriangle,

        /// <summary>
        /// Gathers all corner triangles for each corner, averages them, and normalizes them.
        /// </summary>
        AverageOfAllTriangles,

        /// <summary>
        /// Uses the corner triangle with the highest value for abs(Y).
        /// </summary>
        MostExtremeVerticalTriangle,

        /// <summary>
        /// Gathers all corner triangles, weights them by the 1.05 - abs(Y), and normalizes them.
        /// </summary>
        WeightedVerticalTriangles,

        /// <summary>
        /// Calculates the normal for each vertex using the triangle of each quad connected to it.
        /// </summary>
        AdjacentTriangles,

        /// <summary>
        /// Good but not best method that average vectors of opposite edges for the dot product components.
        /// </summary>
        OppositeEdgeAverage,

        /// <summary>
        /// "Newell's Method", which workss for non-co-planar quads and doesn't have bias.
        /// </summary>
        NewellsMethod,
    }
}
