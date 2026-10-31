using System;
using CommonLib.Imaging;
using CommonLib.Types;

namespace CommonLib.TexturePacker {
    public class ModelTexturePackerEmptyTexture : IAnimatableTexture {
        public ModelTexturePackerEmptyTexture(int collectionId, int texId) {
            TextureCollectionID = collectionId;
            TextureID = texId;
        }

        public byte[] GetBitmapDataARGB1555(bool highlightEndcodes = false) => _whiteBitmap16;
        public byte[] GetBitmapDataARGB8888(bool highlightEndcodes = false) => _whiteBitmap32;
        public void SetImageData8Bit(byte[,] data, IPalette palette) {}
        public string Validate8BitImageData(byte[,] data, IPalette palette, int? oldStoredSize, int? newStoredSize) => null;

        public byte[,] ImageData8Bit => throw new NotSupportedException();
        public IPalette Palette => throw new NotSupportedException();
        public bool ZeroIsTransparent => throw new NotSupportedException();
        public string Validate16BitImageData(ushort[,] data, int? oldStoredSize, int? newStoredSize) => throw new NotSupportedException();

        public int TextureCollectionID { get; }
        public int TextureID { get; }

        public IAnimatedTexture Animation => null;

        public int BytesPerPixel => 4;
        public TexturePixelFormat PixelFormat => TexturePixelFormat.ABGR1555;
        public int Width => 1;
        public int Height => 1;
        public int ImageDataSize => 4;
        public ImageDataCanSet CanSetImageData { get => ImageDataCanSet.Never; set {} }

        private readonly ushort[,] _whiteImage = new ushort[1, 1] { { 0xFFFF } };
        public ushort[,] ImageData16Bit { get => _whiteImage; set {} }

        private readonly byte[] _whiteBitmap16 = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF };
        public byte[] BitmapDataARGB1555 => _whiteBitmap16;

        private readonly byte[] _whiteBitmap32 = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
        public byte[] BitmapDataARGB8888 => _whiteBitmap32;

        public string Hash => $"Mock_{TextureCollectionID * 10000 + TextureID}";

        public event EventHandler Invalidated;
    }
}
