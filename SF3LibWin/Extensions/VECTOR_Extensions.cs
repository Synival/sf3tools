using System.Linq;
using CommonLib.SGL;
using OpenTK.Mathematics;

namespace SF3.Win.Extensions {
    public static class VECTOR_Extensions {
        public static Vector3 ToOpenTKVector3(this VECTOR vec)
            => new(vec.X.Float, vec.Y.Float, vec.Z.Float);
        public static Vector3[] ToOpenTKVector3s(this VECTOR[] vecs)
            => vecs.Select(v => new Vector3(v.X.Float, v.Y.Float, v.Z.Float)).ToArray();

        public static Vector4 ToOpenTKVector4(this VECTOR vec)
            => new(vec.X.Float, vec.Y.Float, vec.Z.Float, 1);
        public static Vector4[] ToOpenTKVector4s(this VECTOR[] vecs)
            => vecs.Select(v => new Vector4(v.X.Float, v.Y.Float, v.Z.Float, 1)).ToArray();
    }
}
