// Original code by Thomas Alexander (https://gist.github.com/ttalexander2)
// https://gist.github.com/ttalexander2/88a40eec0fd0ea5b31cc2453d6bbddad
// Modified by Synival

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Numerics;
using CommonLib.Imaging;
using CommonLib.Types;
using CommonLib.Utils;
using static CommonLib.Types.CornerTypeConsts;
using static CommonLib.Utils.MemoryUtils;

namespace CommonLib.TexturePacker {
    public class TextureAtlas : IDisposable {
        public TextureAtlas(ITexturePackerStrategyImpl strategy, bool drawPadding = false) {
            _strategyImpl = strategy;
            DrawPadding = drawPadding;
            PopulateTextureDictionarySub(strategy.RootNode);
        }

        private void PopulateTextureDictionarySub(ITexturePackerNode node) {
            var tex = node.Texture;
            if (tex != null)
                _nodeByTextureIDFrame[(tex.TextureID, tex.Frame)] = node;
            foreach (var childNode in node.Children)
                PopulateTextureDictionarySub(childNode);
        }

        public ITexturePackerNode Insert(IAnimatedTextureFrame tex) {
            if (_nodeByTextureIDFrame.ContainsKey((tex.TextureID, tex.Frame)))
                throw new ArgumentException(nameof(tex));

            var node = _strategyImpl.Add(tex);
            if (node == null)
                throw new InvalidOperationException("Couldn't fit texture");

            _nodeByTextureIDFrame[(tex.TextureID, tex.Frame)] = node;
            return node;
        }

        public ITexturePackerNode[] GetAllNodes()
            => _nodeByTextureIDFrame.Values.ToArray();

        public ITexturePackerNode GetNodeByTextureIDFrame(int id, int frame) {
            var key = (id, frame);
            return _nodeByTextureIDFrame.ContainsKey(key) ? _nodeByTextureIDFrame[key] : null;
        }

        public Vector2[] GetUVCoordinatesByTextureIDFrame(int id, int frame, int width, int height, TextureRotateType rotation, TextureFlipType flip, float pixelBorder = 0.0f) {
            var node = GetNodeByTextureIDFrame(id, frame);
            if (node == null)
                throw new ArgumentException(nameof(id) + ", " + nameof(frame));

            var widthf  = (float) width;
            var heightf = (float) height;

            // Perform calculations in texture coordinates, where (0, 0) is the top-left corner.
            var x1 = (node.InnerRect.Left   + CornerType.TopLeft.GetUVDirectionX()     * pixelBorder) / widthf;
            var y1 = (node.InnerRect.Top    + CornerType.TopLeft.GetUVDirectionY()     * pixelBorder) / heightf;
            var x2 = (node.InnerRect.Right  + CornerType.BottomRight.GetUVDirectionX() * pixelBorder) / widthf;
            var y2 = (node.InnerRect.Bottom + CornerType.BottomRight.GetUVDirectionY() * pixelBorder) / heightf;

            var tl = new Vector2(x1, y1);
            var tr = new Vector2(x2, y1);
            var br = new Vector2(x2, y2);
            var bl = new Vector2(x1, y2);

            // If the node was rotated, the UV coordinates must be rotated in reverse order here.
            var cwRotateCount = node.Rotation.GetCWRotationCount();
            for (int i = 0; i < cwRotateCount; i++)
                (tl, tr, br, bl) = (tr, br, bl, tl);

            // Rotation is applied first...
            if (rotation == TextureRotateType.Rotate270CW)
                (tl, tr, br, bl) = (tr, br, bl, tl);
            else if (rotation == TextureRotateType.Rotate180)
                (tl, tr, br, bl) = (br, bl, tl, tr);
            else if (rotation == TextureRotateType.Rotate90CW)
                (tl, tr, br, bl) = (bl, tl, tr, br);

            // ... then flipping.
            if (flip == TextureFlipType.Horizontal)
                (tl, tr, br, bl) = (tr, tl, bl, br);
            else if (flip == TextureFlipType.Vertical)
                (tl, tr, br, bl) = (bl, br, tr, tl);
            else if (flip == TextureFlipType.Both)
                (tl, tr, br, bl) = (br, bl, tl, tr);

            // Convert coordinates to a grid so we can more easily flip them based on some (0 or 1) constants.
            var bitmapCoords = new Vector2[2, 2] {
                        /* y1, y2 */
                /* x1 */ { tl, bl },
                /* x2 */ { tr, br }
            };

            // Return the bitmap coordinates translated into UV coordinates (which may have some flipping).
            return new Vector2[] {
                bitmapCoords[Corner1UVX, Corner1UVY],
                bitmapCoords[Corner2UVX, Corner2UVY],
                bitmapCoords[Corner3UVX, Corner3UVY],
                bitmapCoords[Corner4UVX, Corner4UVY],
            };
        }

        public enum DimensionsMode {
            Compact,
            CompactEvenOnly,
            PowersOfTwo
        }

        public Bitmap CreateBitmap(bool onlyTextures = false, DimensionsMode dimensionsMode = DimensionsMode.Compact) {
            var dimensions = GetDimensions(onlyTextures, dimensionsMode);
            if (dimensions.Width == 0 || dimensions.Height == 0)
                return null;

            var bitmap = new Bitmap(dimensions.Width, dimensions.Height);
            DrawPackedNodes(bitmap);
            return bitmap;
        }

        public Rectangle GetDimensions(bool onlyTextures = false, DimensionsMode dimensionsMode = DimensionsMode.Compact) {
            var width = 0;
            var height = 0;
            GetDimensionsSub(_strategyImpl.RootNode, ref width, ref height, onlyTextures);

            switch (dimensionsMode) {
                case DimensionsMode.Compact:
                    // Nothing to do here.
                    break;

                case DimensionsMode.CompactEvenOnly:
                    width = (width + 1) / 2 * 2;
                    break;

                case DimensionsMode.PowersOfTwo: {
                    if (width >= 2) {
                        var oldWidth = width;
                        width = 1;
                        while (width < oldWidth)
                            width <<= 1;
                    }

                    if (height >= 2) {
                        var oldHeight = height;
                        height = 1;
                        while (height < oldHeight)
                            height <<= 1;
                    }

                    break;
                }
            }

            return new Rectangle(0, 0, width, height);
        }

        private void GetDimensionsSub(ITexturePackerNode node, ref int width, ref int height, bool onlyTextures) {
            if (node == null)
                return;
            if (!onlyTextures || node.Texture != null) {
                if (node.OuterRect.Right > width)
                    width = node.OuterRect.Right;
                if (node.OuterRect.Bottom > height)
                    height = node.OuterRect.Bottom;
            }
            foreach (var childNode in node.Children)
                GetDimensionsSub(childNode, ref width, ref height, onlyTextures);
        }

        private const int c_bitmapBpp = 4;

        public void DrawPackedNodes(Bitmap bitmap) {
            // Should never happen, but in case it does, fail instead of crashing really hard due to memcpy().
            if (bitmap.PixelFormat != PixelFormat.Format32bppArgb)
                throw new InvalidOperationException();

            var bitmapToData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
            var strideTo = Math.Abs(bitmapToData.Stride);
            if (strideTo != c_bitmapBpp * bitmapToData.Width)
                throw new InvalidOperationException();

            // Write to the texture atlas!
            if (DrawPadding)
                DrawPackedNodesSubPadding(bitmapToData, strideTo, _strategyImpl.RootNode);
            DrawPackedNodesSubTexture(bitmapToData, strideTo, _strategyImpl.RootNode);

            bitmap.UnlockBits(bitmapToData);
        }

        private void DrawPackedNodesSubTexture(BitmapData bitmapToData, int strideTo, ITexturePackerNode node) {
            if (node == null)
                return;

            if (node.Texture != null && node.Texture.BitmapDataARGB8888 != null) {
                var imageData = node.Texture.BitmapDataARGB8888;

                // Scan for transparent pixels. If there are any, turn the flag on.
                if (!HasTransparency) {
                    for (var i = 3; i < imageData.Length; i += c_bitmapBpp) {
                        if (imageData[i] != 255) {
                            HasTransparency = true;
                            break;
                        }
                    }
                }

                var dataWidth  = node.Texture.Width;
                var dataHeight = node.Texture.Height;

                if (node.TriangleCorner.HasValue)
                    TriangulateData(ref imageData, dataWidth, dataHeight, node.TriangleCorner.Value);

                FlipData(ref imageData, dataWidth, dataHeight, node.PreFlip);
                RotateData(ref imageData, ref dataWidth, ref dataHeight, node.Rotation);
                FlipData(ref imageData, dataWidth, dataHeight, node.PostFlip);

                // Determine the stride for the input data.
                var rowSizeInBytes = node.InnerRect.Width * c_bitmapBpp;

                // Start writing, row by row.
                var posTo = strideTo * node.InnerRect.Top + node.InnerRect.Left * c_bitmapBpp;
                unsafe {
                    fixed (byte* imageDataPtr = imageData) {
                        var posFrom = 0;
                        for (var row = 0; row < node.InnerRect.Height; row++) {
                            if (rowSizeInBytes + posTo > bitmapToData.Width * bitmapToData.Height * c_bitmapBpp)
                                throw new InvalidOperationException("Size exceeded");
                            _ = MemCpyUnsafe(bitmapToData.Scan0 + posTo, (IntPtr) (imageDataPtr + posFrom), rowSizeInBytes);
                            posTo += strideTo;
                            posFrom += rowSizeInBytes;
                        }
                    }
                }
            }

            foreach (var childNode in node.Children)
                DrawPackedNodesSubTexture(bitmapToData, strideTo, childNode);
        }

        private void DrawPackedNodesSubPadding(BitmapData bitmapToData, int strideTo, ITexturePackerNode node) {
            if (node == null)
                return;

            if (node.Texture != null && node.InnerRect != node.OuterRect) {
                // Determine the stride for the input data.
                var rowWidth = Math.Min(node.OuterRect.Width, bitmapToData.Width - node.OuterRect.Left);
                var numRows = Math.Min(node.OuterRect.Height, bitmapToData.Height - node.OuterRect.Top);
                var rowSizeInBytes = rowWidth * c_bitmapBpp;

                // Start writing, row by row.
                var posTo = strideTo * node.OuterRect.Top + node.OuterRect.Left * c_bitmapBpp;
                unsafe {
                    // Build the alternating light-and-dark pixel row.
                    var rowData = new uint[rowWidth + 1];
                    var iOffset = (node.OuterRect.X + node.OuterRect.Y) % 2;
                    for (int i = 0; i < rowData.Length; i++)
                        rowData[i] = 0xFF333333u + (((i + iOffset) % 2 == 1) ? 0x00333333u : 0u);

                    fixed (void* rowDataPtr = rowData) {
                        for (var row = 0; row < numRows; row++) {
                            if (rowSizeInBytes + posTo > bitmapToData.Width * bitmapToData.Height * c_bitmapBpp)
                                throw new InvalidOperationException("Size exceeded");
                            var outerRowPtr = (byte*) rowDataPtr + ((row % 2 == 1) ? c_bitmapBpp : 0);
                            _ = MemCpyUnsafe(bitmapToData.Scan0 + posTo, (IntPtr) outerRowPtr, rowSizeInBytes);
                            posTo += strideTo;
                        }
                    }
                }
            }

            foreach (var childNode in node.Children)
                DrawPackedNodesSubPadding(bitmapToData, strideTo, childNode);
        }

        private void TriangulateData(ref byte[] imageData, int dataWidth, int dataHeight, CornerType rightAngleCorner) {
            var newImageData = new byte[imageData.Length];
            var xyTo   = 0;
            var xyFrom = 0;
            for (var y = 0; y < dataHeight; y++) {
                for (var x = 0; x < dataWidth; x++) {
                    var triUV = new Vector2(
                        x / (float) (dataWidth - 1),
                        y / (float) (dataHeight - 1)
                    );

                    // TODO: horizontal expansion!
                    var quadUV = TextureUtils.DetriangulateUVCoordinates(rightAngleCorner, expandVertically: true, triUV);

                    var xFrom = quadUV.X * (dataWidth - 1);
                    var yFrom = quadUV.Y * (dataHeight - 1);

                    if (xFrom <= -1 || yFrom <= -1 || xFrom >= dataWidth || yFrom >= dataHeight || float.IsNaN(quadUV.X) || float.IsNaN(quadUV.Y)) {
                        for (int i = 0; i < c_bitmapBpp; i++)
                            newImageData[xyTo++] = 0;
                        continue;
                    }
                    else {
                        xFrom = MathHelpers.Clamp(xFrom, 0, dataWidth - 1);
                        yFrom = MathHelpers.Clamp(yFrom, 0, dataHeight - 1);

                        var xyFromX1Y1 = (int) (Math.Floor(yFrom) * dataWidth + Math.Floor(xFrom)) * c_bitmapBpp;
                        var xyFromX2Y1 = (int) (Math.Floor(yFrom) * dataWidth + Math.Ceiling(xFrom)) * c_bitmapBpp;
                        var xyFromX1Y2 = (int) (Math.Ceiling(yFrom) * dataWidth + Math.Floor(xFrom)) * c_bitmapBpp;
                        var xyFromX2Y2 = (int) (Math.Ceiling(yFrom) * dataWidth + Math.Ceiling(xFrom)) * c_bitmapBpp;

                        var interpX = xFrom - Math.Floor(xFrom);
                        var interpY = yFrom - Math.Floor(yFrom);

                        for (int i = 0; i < c_bitmapBpp; i++) {
                            var valY1 = ((1.0f - interpX) * imageData[xyFromX1Y1++]) + interpX * imageData[xyFromX2Y1++];
                            var valY2 = ((1.0f - interpX) * imageData[xyFromX1Y2++]) + interpX * imageData[xyFromX2Y2++];
                            var val = ((1.0f - interpY) * valY1) + interpY * valY2;
                            newImageData[xyTo++] = (byte) val;
                        }
                    }
                }
            }
            imageData = newImageData;
        }

        private void FlipData(ref byte[] imageData, int dataWidth, int dataHeight, TextureFlipType flip) {
            if (flip == TextureFlipType.NoFlip)
                return;

            var swapX = (flip & TextureFlipType.Horizontal) != 0;
            var swapY = (flip & TextureFlipType.Vertical) != 0;

            var newImageData = new byte[imageData.Length];
            for (var y = 0; y < dataHeight; y++) {
                var inY = swapY ? (dataHeight - y - 1) : y;
                for (var x = 0; x < dataWidth; x++) {
                    var inX = swapX ? (dataWidth - x - 1) : x;
                    for (var c = 0; c < 4; c++)
                        newImageData[((y * dataWidth) + x) * 4 + c] = imageData[((inY * dataWidth) + inX) * 4 + c];
                }
            }

            imageData = newImageData;
        }

        private void RotateData(ref byte[] imageData, ref int dataWidth, ref int dataHeight, TextureRotateType rotate) {
            // Rotate the byte array clockwise if rotated.
            // TODO: This does kind of a lazy method of rotating clockwise 'n' times to avoid branching. Is slow!
            var rotations = rotate.GetCWRotationCount();
            if (rotations == 0)
                return;

            for (var i = 0; i < rotations; i++) {
                var newImageData = new byte[imageData.Length];
                var posIn = 0;
                for (var inY = 0; inY < dataHeight; inY++) {
                    var outX = dataHeight - inY - 1;
                    for (var inX = 0; inX < dataWidth; inX++) {
                        var outY = inX;
                        var posOut = (outY * dataHeight + outX) * 4;
                        for (var c = 0; c < 4; c++)
                            newImageData[posOut++] = imageData[posIn++];
                    }
                }

                imageData = newImageData;
                (dataWidth, dataHeight) = (dataHeight, dataWidth);
            }
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing) {
            if (disposed)
                return;

            if (disposing) {
                (_strategyImpl as IDisposable)?.Dispose();
                _strategyImpl = null;
            }

            disposed = true;
        }

        public void Dispose() {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~TextureAtlas() {
            Dispose(false);
        }

        private ITexturePackerStrategyImpl _strategyImpl = null;

        public ITexturePackerStrategy Strategy => _strategyImpl;
        public bool DrawPadding { get; }

        public bool HasTransparency { get; private set; } = false;
        private readonly Dictionary<(int, int), ITexturePackerNode> _nodeByTextureIDFrame = new Dictionary<(int, int), ITexturePackerNode>();
    }
}