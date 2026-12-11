using CommonLib.Types;

namespace SF3.Types {
    public class NormalCalculationSettings {
        public NormalCalculationSettings(
            POLYGON_NormalCalculationMethod calculationMethod = POLYGON_NormalCalculationMethod.WeightedVerticalTriangles,
            bool halfHeight = true,
            bool fixPositiveOneHalfSignFlipping = true,
            bool ignoreBlankTiles = true,
            float? maxAngleOfIncidence = null
        ) {
            CalculationMethod          = calculationMethod;
            HalfHeight                 = halfHeight;
            FixPositiveOneHalfSignFlipping = fixPositiveOneHalfSignFlipping;
            IgnoreBlankTiles           = ignoreBlankTiles;
            MaxAngleOfIncidence        = maxAngleOfIncidence;
        }

        public POLYGON_NormalCalculationMethod CalculationMethod;
        public bool HalfHeight;
        public bool FixPositiveOneHalfSignFlipping;
        public bool IgnoreBlankTiles;
        public float? MaxAngleOfIncidence;
    }
}
