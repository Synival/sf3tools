using System;
using CommonLib.Utils;

namespace CommonLib.Imaging {
    public struct PixelChannels {
        public static PixelChannels FromHtmlColor(string htmlColor, byte defaultAlpha) {
            if (htmlColor == null)
                throw new ArgumentNullException(nameof(htmlColor));

            if (htmlColor.Length >= 1 && htmlColor[0] == '#')
                htmlColor = htmlColor.Substring(1);
            if (htmlColor.Length != 3 && htmlColor.Length != 4 && htmlColor.Length != 6 && htmlColor.Length != 8)
                throw new ArgumentException(nameof(htmlColor));

            if (htmlColor.Length == 3 || htmlColor.Length == 4) {
                return new PixelChannels {
                    R = Convert.ToByte(new string(htmlColor[0], 2), 16),
                    G = Convert.ToByte(new string(htmlColor[1], 2), 16),
                    B = Convert.ToByte(new string(htmlColor[2], 2), 16),
                    A = (htmlColor.Length == 3) ? defaultAlpha : Convert.ToByte(new string(htmlColor[3], 2), 16),
                };
            }
            else {
                return new PixelChannels {
                    R = Convert.ToByte(htmlColor.Substring(0, 2), 16),
                    G = Convert.ToByte(htmlColor.Substring(2, 2), 16),
                    B = Convert.ToByte(htmlColor.Substring(4, 2), 16),
                    A = (htmlColor.Length == 6) ? defaultAlpha : Convert.ToByte(htmlColor.Substring(6, 2), 16),
                };
            }
        }

        public byte A, R, G, B;

        public ushort ToARGB1555()
            => (ushort) (((A >= 127) ? 0x8000 : 0x0000) |
                         ((R >> 3) << 10) |
                         ((G >> 3) << 5)  |
                         ((B >> 3) << 0));

        public ushort ToABGR1555()
            => (ushort) (((A >= 127) ? 0x8000 : 0x0000) |
                         ((B >> 3) << 10) |
                         ((G >> 3) << 5)  |
                         ((R >> 3) << 0));

        public uint ToARGB8888()
            => (uint) ((A << 24) |
                       (R << 16) |
                       (G << 8)  |
                       (B << 0));

        public uint ToABGR8888()
            => (uint) ((A << 24) |
                       (R << 0) |
                       (G << 8)  |
                       (B << 16));

        public uint ToBGRA8888()
            => (uint) ((A << 0) |
                       (R << 8) |
                       (G << 16)  |
                       (B << 24));

        public string ToHtmlColor() {
            return "#" +
                R.ToString("X2") +
                G.ToString("X2") +
                B.ToString("X2") +
                A.ToString("X2");
        }

        public struct HSV {
            public PixelChannels ToRGB()
            {
                float h = ((Hue % 360f) + 360f) % 360f;
                float s = MathHelpers.Clamp(Saturation, 0f, 1f);
                float v = MathHelpers.Clamp(Value, 0f, 1f);

                float c = v * s;
                float x = c * (1f - Math.Abs((h / 60f) % 2f - 1f));
                float m = v - c;

                float rf = 0f, gf = 0f, bf = 0f;

                     if (h < 60f)  { rf = c;  gf = x;  bf = 0f; }
                else if (h < 120f) { rf = x;  gf = c;  bf = 0f; }
                else if (h < 180f) { rf = 0f; gf = c;  bf = x; }
                else if (h < 240f) { rf = 0f; gf = x;  bf = c; }
                else if (h < 300f) { rf = x;  gf = 0f; bf = c; }
                else               { rf = c;  gf = 0f; bf = x; }

                byte r = (byte) MathHelpers.Clamp((float) Math.Round((rf + m) * 255f), 0f, 255f);
                byte g = (byte) MathHelpers.Clamp((float) Math.Round((gf + m) * 255f), 0f, 255f);
                byte b = (byte) MathHelpers.Clamp((float) Math.Round((bf + m) * 255f), 0f, 255f);

                return new PixelChannels() { R = r, G = g, B = b };
            }

            public float Hue;
            public float Saturation;
            public float Value;
        }

        public HSV ToHSV()
        {
            var Rf = R / 255.0f;
            var Gf = G / 255.0f;
            var Bf = B / 255.0f;

            var max = (float) Math.Max(Rf, Math.Max(Gf, Bf));
            var min = (float) Math.Min(Rf, Math.Min(Gf, Bf));
            var delta = max - min;

            var hue = 0f;
            if (delta > 0) {
                     if (max == Rf)  hue = 60 * (((Gf - Bf) / delta) % 6);
                else if (max == Gf)  hue = 60 * (((Bf - Rf) / delta) + 2);
                else   /*max == Bf*/ hue = 60 * (((Rf - Gf) / delta) + 4);

                if (hue < 0)
                    hue += 360;
            }

            float saturation = max == 0 ? 0 : delta / max;
            float value = max;

            return new HSV { Hue = hue, Saturation = saturation, Value = value };
        }
    }
}
