using CommonLib.Attributes;
using CommonLib.Imaging;
using CommonLib.Utils;
using SF3.ByteData;
using static CommonLib.Imaging.PixelConversion;

namespace SF3.Models.Structs.Shared {
    public class Color : Struct {
        private readonly int _colorABGR1555Addr;

        public Color(IByteData data, int id, string name, int address)
        : base(data, id, name, address, 2) {
            _colorABGR1555Addr = Address + 0x00; // 2 bytes
        }

        [BulkCopy]
        [TableViewModelColumn(addressField: nameof(_colorABGR1555Addr), displayName: "Color (ABGR1555)", displayOrder: 0, displayFormat: "X4")]
        public ushort ColorABGR1555 {
            get => Data.GetUInt16(_colorABGR1555Addr);
            set => Data.SetUInt16(_colorABGR1555Addr, value);
        }

        [TableViewModelColumn(addressField: nameof(_colorABGR1555Addr), displayName: "HTML Color", displayOrder: 1, displayFormat: "X", minWidth: 80)]
        public string HtmlColor {
            get => ABGR1555toChannels(ColorABGR1555).ToHtmlColor();
            set {
                if (!IsValidHtmlColor(value))
                    return;
                ColorABGR1555 = PixelChannels.FromHtmlColor(value, 0).ToABGR1555();
            }
        }

        [TableViewModelColumn(displayOrder: 2, minWidth: 80)]
        public float Hue {
            get => ABGR1555toChannels(ColorABGR1555).ToHSV().Hue;
            set {
                var hsv = ABGR1555toChannels(ColorABGR1555).ToHSV();
                hsv.Hue = MathHelpers.ActualMod(value, 360.0f);
                ColorABGR1555 = hsv.ToRGB().ToABGR1555();
            }
        }

        [TableViewModelColumn(displayOrder: 3, displayName: "Sat", minWidth: 80)]
        public float Saturation {
            get => ABGR1555toChannels(ColorABGR1555).ToHSV().Saturation;
            set {
                var hsv = ABGR1555toChannels(ColorABGR1555).ToHSV();
                hsv.Saturation = MathHelpers.Clamp(value, 0f, 1f);
                ColorABGR1555 = hsv.ToRGB().ToABGR1555();
            }
        }

        [TableViewModelColumn(displayOrder: 4, minWidth: 80)]
        public float Value {
            get => ABGR1555toChannels(ColorABGR1555).ToHSV().Value;
            set {
                var hsv = ABGR1555toChannels(ColorABGR1555).ToHSV();
                hsv.Value = MathHelpers.Clamp(value, 0f, 1f);
                ColorABGR1555 = hsv.ToRGB().ToABGR1555();
            }
        }
    }
}
