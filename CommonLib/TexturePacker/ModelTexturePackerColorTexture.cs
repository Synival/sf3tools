using System;
using CommonLib.Imaging;
using CommonLib.Types;
using CommonLib.Utils;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerColorTexture : IAnimatableTexture {
        public const int SideLength = 3;

        public ModelTexturePackerColorTexture(int collectionId, int texId, ushort color) {
            TextureCollectionID = collectionId;
            TextureID = texId;
            Color = color;

            _colorImage = new ushort[SideLength, SideLength] {
                { color, color, color },
                { color, color, color },
                { color, color, color },
            };

            _colorBitmap16 = BitmapUtils.ConvertABGR1555DataToARGB1555BitmapData(_colorImage);
            _colorBitmap32 = BitmapUtils.ConvertABGR1555DataToARGB8888BitmapData(_colorImage);
        }

        public byte[] GetBitmapDataARGB1555(bool highlightEndcodes = false) => _colorBitmap16;
        public byte[] GetBitmapDataARGB8888(bool highlightEndcodes = false) => _colorBitmap32;
        public void SetImageData8Bit(byte[,] data, IPalette palette) {}
        public string Validate8BitImageData(byte[,] data, IPalette palette, int? oldStoredSize, int? newStoredSize) => null;

        public byte[,] ImageData8Bit => throw new NotSupportedException();
        public IPalette Palette => throw new NotSupportedException();
        public bool ZeroIsTransparent => throw new NotSupportedException();
        public string Validate16BitImageData(ushort[,] data, int? oldStoredSize, int? newStoredSize) => throw new NotSupportedException();

        public int TextureCollectionID { get; }
        public int TextureID { get; }
        public ushort Color { get; }

        public IAnimatedTexture Animation => null;

        public int BytesPerPixel => 4;
        public TexturePixelFormat PixelFormat => TexturePixelFormat.ABGR1555;
        public int Width => _colorImage.GetLength(0);
        public int Height => _colorImage.GetLength(1);
        public int ImageDataSize => 4;
        public ImageDataCanSet CanSetImageData { get => ImageDataCanSet.Never; set {} }

        private readonly ushort[,] _colorImage;
        public ushort[,] ImageData16Bit { get => _colorImage; set {} }

        private readonly byte[] _colorBitmap16;
        public byte[] BitmapDataARGB1555 => _colorBitmap16;

        private readonly byte[] _colorBitmap32;
        public byte[] BitmapDataARGB8888 => _colorBitmap32;

        public string Hash => $"Mock_{TextureCollectionID * 10000 + TextureID}";

        public event EventHandler Invalidated;
    }
}
