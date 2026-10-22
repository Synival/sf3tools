using System;
using Newtonsoft.Json.Linq;

namespace CommonLib.SGL {
    public struct VECTOR {
        public VECTOR(FIXED x, FIXED y, FIXED z) {
            X = x;
            Y = y;
            Z = z;
        }

        public VECTOR(int x, int y, int z, bool isRaw) {
            X = new FIXED(x, isRaw);
            Y = new FIXED(y, isRaw);
            Z = new FIXED(z, isRaw);
        }

        public VECTOR(short x, short y, short z) {
            X = new FIXED(x, false);
            Y = new FIXED(y, false);
            Z = new FIXED(z, false);
        }

        public VECTOR(float x, float y, float z) {
            X = new FIXED(x, 0);
            Y = new FIXED(y, 0);
            Z = new FIXED(z, 0);
        }

        public VECTOR(VECTOR original) {
            X = original.X;
            Y = original.Y;
            Z = original.Z;
        }

        public static VECTOR FromJToken(JToken token) => new VECTOR(token);
        private VECTOR(JToken token) {
            var jObject = (JObject) token;
            X = new FIXED((float) jObject["X"], 0);
            Y = new FIXED((float) jObject["Y"], 0);
            Z = new FIXED((float) jObject["Z"], 0);
        }

        public FIXED X;
        public FIXED Y;
        public FIXED Z;

        public override bool Equals(object obj)
            => obj is VECTOR vector && X == vector.X && Y == vector.Y && Z == vector.Z;

        public override int GetHashCode() {
            var hashCode = -307843816;
            hashCode = hashCode * -1521134295 + X.GetHashCode();
            hashCode = hashCode * -1521134295 + Y.GetHashCode();
            hashCode = hashCode * -1521134295 + Z.GetHashCode();
            return hashCode;
        }

        public override string ToString() =>
            "{" + X.Float + ", " + Y.Float + ", " + Z.Float + "}";

        public static bool operator ==(VECTOR lhs, VECTOR rhs)
            => lhs.X == rhs.X && lhs.Y == rhs.Y && lhs.Z == rhs.Z;

        public static bool operator !=(VECTOR lhs, VECTOR rhs)
            => lhs.X != rhs.X || lhs.Y != rhs.Y || lhs.Z != rhs.Z;

        public static VECTOR operator +(VECTOR lhs, VECTOR rhs)
            => new VECTOR(lhs.X + rhs.X, lhs.Y + rhs.Y, lhs.Z + rhs.Z);

        public static VECTOR operator -(VECTOR lhs, VECTOR rhs)
            => new VECTOR(lhs.X - rhs.X, lhs.Y - rhs.Y, lhs.Z - rhs.Z);

        public static VECTOR operator *(float mult, VECTOR rhs) => rhs * mult;
        public static VECTOR operator *(VECTOR lhs, float mult) {
            return new VECTOR(
                lhs.X.Float * mult,
                lhs.Y.Float * mult,
                lhs.Z.Float * mult
            );
        }

        public static VECTOR operator /(VECTOR lhs, float div) {
            return new VECTOR(
                lhs.X.Float / div,
                lhs.Y.Float / div,
                lhs.Z.Float / div
            );
        }

        public static VECTOR operator -(VECTOR vec)
            => new VECTOR(-vec.X, -vec.Y, -vec.Z);

        public static VECTOR Cross(VECTOR lhs, VECTOR rhs) {
            return new VECTOR(
                lhs.Y.Float * rhs.Z.Float - lhs.Z.Float * rhs.Y.Float,
                lhs.Z.Float * rhs.X.Float - lhs.X.Float * rhs.Z.Float,
                lhs.X.Float * rhs.Y.Float - lhs.Y.Float * rhs.X.Float
            );
        }

        public float GetLengthSquared() {
            float x = X.Float;
            float y = Y.Float;
            float z = Z.Float;
            return x*x + y*y + z*z;
        }

        public float GetLength()
            => (float) Math.Sqrt(GetLengthSquared());

        public VECTOR Normalized() {
            var length = GetLength();
            return (length == 0) ? this : this / length;
        }

        public JObject ToJObject() {
            return new JObject {
                { "X", X.Float },
                { "Y", Y.Float },
                { "Z", Z.Float },
            };
        }

        public static float Dot(VECTOR a, VECTOR b)
            => (a.X.Float * b.X.Float) + (a.Y.Float * b.Y.Float) + (a.Z.Float * b.Z.Float);
    }
}
