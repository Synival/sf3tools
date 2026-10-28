using System.Linq;
using CommonLib.Extensions;
using CommonLib.Types;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using SF3.MPD.Interfaces;
using SF3.Win.Extensions;
using static CommonLib.Types.CornerTypeConsts;
using static SF3.Win.OpenGL.Shader;

namespace SF3.Win.OpenGL.GLResources.MPD {
    public class MPD_SkyModelResources : ResourcesBase, IMPD_Resources {
        protected override void PerformInit() { }
        public override void DeInit() { }

        public override void Reset() {
            Model?.Dispose();
            Texture?.Dispose();

            Model = null;
            Texture = null;
        }

        private static readonly Vector3[] c_skyCoords =
            AllCornersCcw.Select(x => new Vector3(x.GetDirectionX() * 2, x.GetDirectionY() * 2, 0)).ToArray();
        private static readonly float[,] c_skyUvCoords =
            AllCornersCcw.SelectMany(x => new float[] { x.GetUVX() * 2, x.GetUVY() * 2 }).ToArray().To2DArray(4, 2);

        public void Update(IMPD mpdFile) {
            Reset();
            if (mpdFile?.Planes?.SkyImage == null || mpdFile?.Flags?.Bit_0x0800_HasCutsceneSky != true)
                return;

            Texture = new Texture(mpdFile.Planes.SkyImage.CreateBitmapARGB8888(), clampToEdge: false);

            var quad = new Quad(c_skyCoords);
            var texInfo = GetTextureInfo(TextureUnit.Texture0);
            quad.AddAttribute(new PolyAttribute(1, ActiveAttribType.FloatVec2, texInfo.TexCoordName, 4, c_skyUvCoords));

            Model = new QuadModel([quad]);
        }

        public QuadModel Model { get; private set; }
        public Texture Texture { get; private set; }
    }
}
