using System;

namespace CommonLib.Extensions {
    public static partial class ArrayExtensions {

        private static readonly string[][] _numbers = new string[][] {
            new string[] {
                " ### ",
                "## ##",
                "## ##",
                "## ##",
                " ### ",
            },

            new string[] {
                "  ## ",
                " ### ",
                "  ## ",
                "  ## ",
                "  ## ",
            },

            new string[] {
                " ### ",
                "## ##",
                "  ## ",
                " ##  ",
                "#####",
            },

            new string[] {
                " ### ",
                "## ##",
                "  ###",
                "## ##",
                " ### ",
            },

            new string[] {
                "## ##",
                "## ##",
                "#####",
                "   ##",
                "   ##",
            },

            new string[] {
                "#####",
                "###  ",
                "  ###",
                "## ##",
                " ### ",
            },

            new string[] {
                " ### ",
                "##   ",
                "#### ",
                "## ##",
                " ### ",
            },

            new string[] {
                "#####",
                "   ##",
                "  ## ",
                " ##  ",
                " ##  ",
            },

            new string[] {
                " ### ",
                "## ##",
                " ### ",
                "## ##",
                " ### ",
            },

            new string[] {
                " ### ",
                "## ##",
                " ####",
                "  ## ",
                " ##  ",
            },

            new string[] {
                "  #  ",
                " ### ",
                "## ##",
                "#####",
                "## ##",
            },

            new string[] {
                "#### ",
                "## ##",
                "#### ",
                "## ##",
                "#### ",
            },

            new string[] {
                " ### ",
                "## ##",
                "##   ",
                "## ##",
                " ### ",
            },

            new string[] {
                "#### ",
                "## ##",
                "## ##",
                "## ##",
                "#### ",
            },

            new string[] {
                "#####",
                "##   ",
                "#### ",
                "##   ",
                "#####",
            },

            new string[] {
                "#####",
                "##   ",
                "#### ",
                "##   ",
                "##   ",
            },
        };

        public static void DrawDigit(this ushort[,] data, int x, int y, int num) {
            int maxX = Math.Min(7, data.GetLength(0) - x);
            int maxY = Math.Min(7, data.GetLength(1) - y);
            for (int ix = 0; ix < maxX; ix++) {
                var numx = ix - 1;
                if (ix + x < 0)
                    continue;
                for (int iy = 0; iy < maxY; iy++) {
                    if (iy + y < 0)
                        continue;
                    var numy = iy - 1;
                    data[ix + x, iy + y] = (ushort) ((numx >= 0 && numx < 5 && numy >= 0 && numy < 5 && _numbers[num][numy][numx] == '#') ? 0xFFFF : 0x8000);
                }
            }
        }

        public static void DrawNumber(this ushort[,] data, int x, int y, int num) {
            int digits = 1;
            var n = num;
            while (n >= 0x10) {
                digits++;
                n /= 0x10;
            }

            n = num;
            while (digits > 0) {
                digits--;
                data.DrawDigit(digits * 7 + x, y, n % 0x10);
                n /= 0x10;
            }
        }
    }
}
