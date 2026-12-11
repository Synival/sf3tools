using System;
using CommonLib.Extensions;
using CommonLib.SGL;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SF3.MPD.Interfaces;

namespace SF3.MPD.Extensions {
    public static class IMPD_LightingExtensions {
        public static string ToJSON_String(this IMPD_Lighting lighting)
            => lighting.ToJToken().ToString(Formatting.Indented);

        public static JToken ToJToken(this IMPD_Lighting lighting) => lighting.ToJObject();
        public static JObject ToJObject(this IMPD_Lighting lighting) {
            return new JObject {
                { "Palette", lighting.Palette?.ToJArray() },
                { "Pitch",   lighting.Pitch },
                { "Yaw",     lighting.Yaw },
            };
        }

        public static VECTOR ToVector(this IMPD_Lighting lighting) {
            var pitchInRadians = lighting.Pitch / 180.0f * Math.PI;
            var pitchSin = -Math.Sin(pitchInRadians);
            var pitchCos = Math.Cos(pitchInRadians);

            var yawInRadians = lighting.Yaw / 180.0f * Math.PI;
            var x = (float) (-Math.Sin(yawInRadians) * pitchCos);
            var y = (float) pitchSin;
            var z = (float) (Math.Cos(yawInRadians) * pitchCos);

            return new VECTOR(x, y, z);
        }
    }
}
