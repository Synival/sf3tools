using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CommonLib.Imaging;
using CommonLib.SGL;
using CommonLib.Utils;
using OpenTK.GLControl;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using SF3.Win.Extensions;
using SF3.Win.OpenGL.GLResources.Shared;
using SF3.Win.OpenGL.Renderers.SGL_Model;
using SF3.Win.OpenGL.Renderers.Shared;
using SF3.Win.Types;
using SF3.Win.Utils;
using static SF3.Win.Utils.EventHandlers;

namespace SF3.Win.Controls {
    public partial class SGL_ModelViewerControl : GLControl {
        public SGL_ModelViewerControl() {
            InitializeComponent();
            MaximumSize = MinimumSize = new System.Drawing.Size(320, 320);
            ForceLighting = null;

            RenderOptions = new RendererOptions() {
                DrawModels      = true,
                DrawExtraModels = true,
                ApplyLighting   = true,
                DrawWireframe   = true,
                SmoothLighting  = true,
            };
        }

        protected override void OnLoad(EventArgs e) {
            MakeCurrent();
            base.OnLoad(e);

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            GL.BlendEquationSeparate(BlendEquationMode.FuncAdd, BlendEquationMode.Max);

            _general  = new GeneralResources();
            _screen   = new ScreenResources();
            _models   = new ModelResources(false, false);
            _lighting = new LightingResources();

            _general.Init();
            _screen.Init();
            _models.Init();
            _lighting.Init();

            _renderer = new SGL_ModelRenderer();

            if (TextureContainer != null && _sglModels.Length != 0)
                Update(TextureContainer, _sglModels);

            _updateLightPalette = true;
            _lightPalette = new Palette(Enumerable.Range(0, 32)
                .Select(i => {
                    var level = Math.Pow(i / 31f, 4.0f);
                    return new PixelChannels() {
                        A = 255,
                        R = (byte) ((level * 1.00f  + 0.000f) * 255),
                        G = (byte) ((level * 0.75f +  0.125f) * 255),
                        B = (byte) ((level * 0.33f  + 0.333f) * 255)
                    };
                })
                .ToArray()
            );

            UpdateLighting();

            _general.ObjectShader.UpdateUniform(ShaderUniformType.LightingMode, 0);
            _general.ObjectShader.UpdateUniform(ShaderUniformType.GlobalGlow, Vector3.Zero);

            foreach (var shader in _general.Shaders) {
                shader.UpdateUniform(ShaderUniformType.ModelMatrix, Matrix4.Identity);
                shader.UpdateUniform(ShaderUniformType.NormalMatrix, Matrix3.Identity);
            }

            if (_globalTimer == null) {
                _globalTimer = new BetterTimer(60);
                _globalTimer.FrameTick += (s, delta) => GlobalYaw = (GlobalYaw + delta * 0.0225f) % 360f;
                _globalTimer.Start();
            }

            _timer = new BetterTimer(60);
            _timer.FrameTick += IncrementFrame;
            _timer.Start();

            Disposed += (s, e) => {
                _timer.FrameTick -= IncrementFrame;
                _timer?.Dispose();
                _timer = null;
            };

            Yaw = GlobalYaw;
            _lastKnownGlobalYaw = GlobalYaw;
        }

        /// <summary>
        /// We have to dispose of resources here because by the time OnDisposeRendering() would
        /// be called via the Disposed event, the context is already gone.
        /// </summary>
        protected override void OnHandleDestroyed(EventArgs e) {
            OnDisposeRendering();
            base.OnHandleDestroyed(e);
        }

        void OnDisposeRendering() {
            if (Context != null) {
                MakeCurrent();

                _general?.Dispose();
                _screen?.Dispose();
                _models?.Dispose();
                _lighting?.Dispose();
            }

            _general  = null;
            _screen   = null;
            _models   = null;
            _lighting = null;
        }

        protected override void OnResize(EventArgs e) {
            MakeCurrent();
            base.OnResize(e);

            GL.Viewport(0, 0, ClientSize.Width, ClientSize.Width);
            UpdateProjectionMatrices();

            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e) {
            base.OnMouseMove(e);
            if (e.Button.HasFlag(MouseButtons.Left))
                _lastDragPos = new Point(e.X, e.Y);
        }

        protected override void OnMouseWheel(MouseEventArgs e) {
            base.OnMouseWheel(e);
            if (e.Delta != 0)
                UserZoom = Math.Clamp(UserZoom * (float) Math.Pow(2.0f, e.Delta / -1000.0f), 0.1f, 10.0f);
        }

        protected override void OnMouseUp(MouseEventArgs e) {
            base.OnMouseMove(e);
            if (e.Button.HasFlag(MouseButtons.Left))
                _lastDragPos = null;
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);
            if (e.Button.HasFlag(MouseButtons.Left) && _lastDragPos.HasValue) {
                Yaw = MathHelpers.ActualMod(Yaw - (e.X - _lastDragPos.Value.X) * 0.5f, 360);
                Pitch = MathHelpers.ActualMod(Pitch - (e.Y - _lastDragPos.Value.Y) * 0.5f, 360);

                _lastDragPos = new Point(e.X, e.Y);
            }
        }

        protected override void OnDoubleClick(EventArgs e) {
            base.OnDoubleClick(e);
            AutoRotate ^= true;
        }

        private void UpdateProjectionMatrix() {
            _projectionMatrix =
                Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(22.50f), 1f, 0.05f, 65536.0f) *
                Matrix4.CreateTranslation(0, (float) (Height - Width) / Width, 0);
        }

        private void UpdateProjectionMatrices() {
            MakeCurrent();
            UpdateProjectionMatrix();
            if (_general?.Shaders?.Count > 0)
                foreach (var shader in _general.Shaders)
                    shader.UpdateUniform(ShaderUniformType.ProjectionMatrix, ref _projectionMatrix);
        }

        private void UpdateLighting() {
            MakeCurrent();

            if (_updateLightPalette)
                _lighting.Update(LightPalette, null);

            var lightPos = LightDirection.Normalized()
                * Matrix3.CreateRotationY(MathHelper.DegreesToRadians(Yaw));

            foreach (var shader in _general.Shaders) {
                using (shader.Use())
                    shader.UpdateUniform(ShaderUniformType.LightPosition, ref lightPos);
            }
        }

        private void UpdateModelOffsets() {
            // Build transformation matrices for each model instance.
            var vertexMatrices = _sglModels.Select(x =>
                Matrix4.CreateScale(x.ScaleX, -x.ScaleY, -x.ScaleZ) *
                Matrix4.CreateRotationX( x.AngleX * (float) Math.PI / 180.0f) *
                Matrix4.CreateRotationY(-x.AngleY * (float) Math.PI / 180.0f) *
                Matrix4.CreateRotationZ(-x.AngleZ * (float) Math.PI / 180.0f) *
                Matrix4.CreateTranslation(x.PositionX, -x.PositionY, -x.PositionZ) *
                (x.Matrix?.ToOpenTKMarix() ?? Matrix4.Identity)
            ).ToArray();

            static bool HasZeroVolume(Matrix4 m, float epsilon = 1e-6f) {
                float det = m.M11 * (m.M22 * m.M33 - m.M23 * m.M32)
                          - m.M12 * (m.M21 * m.M33 - m.M23 * m.M31)
                          + m.M13 * (m.M21 * m.M32 - m.M22 * m.M31);
                return Math.Abs(det) < epsilon;
            }

            var transformedVertices = _sglModels
                .Select((x, i) => (Instance: x, Matrix: vertexMatrices[i]))
                .Where(x => !HasZeroVolume(x.Matrix))
                .SelectMany(x => x.Instance.GetModel(0).Vertices.Select(y => (y.ToOpenTKVector4() * x.Matrix).Xyz))
                .ToArray();

            // Recalculate bounds.
            if (transformedVertices.Length > 0) {
                _minX = transformedVertices.Min(x => x.X);
                _minY = transformedVertices.Min(x => x.Y);
                _minZ = transformedVertices.Min(x => x.Z);

                _maxX = transformedVertices.Max(x => x.X);
                _maxY = transformedVertices.Max(x => x.Y);
                _maxZ = transformedVertices.Max(x => x.Z);
            }
            else {
                _minX = _minY = _minZ = -1.0f;
                _maxX = _maxY = _maxZ = 1.0f;
            }

            _width  = _maxX - _minX;
            _height = _maxY - _minY;
            _depth  = _maxZ - _minZ;

            _size   = Math.Max(0.1f, Math.Max(_width, Math.Max(_height, _depth)));

            _targetCenter = new Vector3((_minX + _maxX) / 2, (_minY + _maxY) / 2, (_minZ + _maxZ) / 2);
            _targetDist   = (float) Math.Pow(_size, 0.875f) * 6.5f / Zoom;

            if (!(_center.HasValue && _dist.HasValue)) {
                _center = _targetCenter;
                _dist   = _targetDist;
            }
        }

        private void UpdateCameraPosition() {
            var yawRadians = MathHelper.DegreesToRadians(Yaw);

            Position = new Vector3(0.0f, 0.0f, 1.0f)
                * Matrix3.CreateRotationX(Pitch * (float) Math.PI / 180.0f)
                * Matrix3.CreateRotationY(Yaw   * (float) Math.PI / 180.0f)
                * (float) ((_dist ?? 1f) * UserZoom);

            Position += (_center ?? new Vector3());
        }

        private void UpdateViewMatrix() {
            MakeCurrent();
            UpdateModelOffsets();
            UpdateCameraPosition();
            UpdateLighting();
            _viewMatrix = Matrix4.CreateTranslation(-Position)
                * Matrix4.CreateRotationY(MathHelper.DegreesToRadians(-Yaw))
                * Matrix4.CreateRotationX(MathHelper.DegreesToRadians(-Pitch));
        }

        protected override void OnPaint(PaintEventArgs e) {
            MakeCurrent();

            if (_modelsNeedUpdate) {
                Update(TextureContainer, _sglModels, force: true);
                _modelsNeedUpdate = false;
            }

            UpdateViewMatrix();
            foreach (var shader in _general.Shaders)
                shader.UpdateUniform(ShaderUniformType.ViewMatrix, ref _viewMatrix);

            GL.ClearColor(BackgroundColor);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit | ClearBufferMask.StencilBufferBit);

            _renderer.InvalidateModelMatrices();
            _renderer.DrawScene(
                new SGL_ModelRendererResources() {
                    General  = _general,
                    Screen   = _screen,
                    Models   = _models,
                    Lighting = _lighting,
                },
                RenderOptions,
                new RendererState() {
                    CameraYaw        = Yaw,
                    CameraPitch      = Pitch,
                    ScreenWidth      = ClientSize.Width,
                    ScreenHeight     = ClientSize.Height,
                    ProjectionMatrix = _projectionMatrix,
                    ViewMatrix       = _viewMatrix,
                }
            );

            SwapBuffers();
        }

        public ITextureMetaCollection TextureContainer { get; private set; } = null;
        private ISGL_ModelInstance[] _sglModels = [];

        public void Update(ITextureMetaCollection texContainer, ISGL_Model sglModel, bool force = false)
            => Update(texContainer, (sglModel == null) ? [] : [sglModel], force);

        public void Update(ITextureMetaCollection texContainer, ISGL_Model[] sglModels, bool force = false) {
            Update(texContainer, sglModels
                .Select((x, i) => new SGL_ModelInstance((_, _) => x) {
                    ModelID = x.ModelID, ModelCollectionID = x.ModelCollectionID, ModelInstanceID = i
                })
                .ToArray(),
                force
            );
        }

        public void Update(ITextureMetaCollection texContainer, ISGL_ModelInstance sglModel, bool force = false)
            => Update(texContainer, (sglModel == null) ? [] : [sglModel], force);

        public void Update(ITextureMetaCollection texContainer, ISGL_ModelInstance[] sglModels, bool force = false) {
            sglModels ??= [];
            _modelsNeedUpdate = false;

            if (!force && Enumerable.SequenceEqual(_sglModels, sglModels))
                return;

            MakeCurrent();

            // Always use the first collection ID.
            var collectionId = sglModels.Length == 0 ? -1 : sglModels[0].ModelCollectionID;
            sglModels = sglModels.Where(x => x.ModelCollectionID == collectionId).ToArray();

            TextureContainer = texContainer;
            _sglModels       = sglModels;
            _center          = null;
            _dist            = null;
            _targetCenter    = null;
            _targetDist      = null;
            _size            = 1.0f;

            if (_models != null) {
                _models.Reset();
                if (TextureContainer != null) {
                    var texturesById = texContainer.GetAnimatableTexturesByModelCollectionID(collectionId);

                    // TODO: this should also use instances instead of models!!!
                    var models = sglModels
                        .Select(
                            x => { return x.GetModel(0); }
                        ).ToArray();
                    _models.Update(
                        models, texturesById, (idx) => sglModels[idx],
                        forceSemiTransparentValues: sglModels.Select(x => x.ForceTransparency).ToArray(),
                        isHideMesh: false, forceLighting: ForceLighting, forceBlackIfTransparentNonIndexed: false
                    );
                }
                else {
                    // TODO: throw?? what to do here???
                }
            }

            Invalidate();
        }

        public void InvalidateModels()
            => _modelsNeedUpdate = true;

        private float _updateTexMs = 0;
        private bool _wasInvisible = true;

        private void IncrementFrame(object sender, float deltaInMs) {
            if (IsDisposed)
                return;

            if (AutoRotate && !_lastDragPos.HasValue)
                Yaw = MathHelpers.ActualMod(Yaw + GlobalYaw - _lastKnownGlobalYaw, 360);
            _lastKnownGlobalYaw = GlobalYaw;

            if (!Visible) {
                if (!_wasInvisible)
                    _modelsNeedUpdate = true;
                _wasInvisible = true;
                return;
            }
            _wasInvisible = false;

            if (_targetCenter.HasValue && _targetDist.HasValue) {
                if (_center.HasValue && _dist.HasValue) {
                    _center = Approach(_center.Value, _targetCenter.Value, 250f, deltaInMs);
                    _dist   = Approach(_dist.Value, _targetDist.Value, 250f, deltaInMs);
                }
                else {
                    _center = _targetCenter;
                    _dist = _targetDist;
                }
            }

            MakeCurrent();

            _updateTexMs += deltaInMs;
            if (_updateTexMs > 500)
                _updateTexMs = 500;

            while (_updateTexMs >= 33.33f) {
                _updateTexMs -= 33.33f;
                var collectionIds = _sglModels.Select(x => x.ModelCollectionID).Distinct().ToArray();
                foreach (var collectionId in collectionIds)
                    foreach (var modelGroup in _models.ModelGroupsByIDByCollection[collectionId].Values)
                        foreach (var model in modelGroup.Models)
                            _ = model.UpdateAnimatedTextures();
            }

            Invalidate();

            // Run any custom timers attached.
            FrameTick?.Invoke(this, deltaInMs);
        }

        private Vector3 Approach(Vector3 start, Vector3 target, float halfDistTime, float t) {
            var distVec = target - start;
            var dist = distVec.Length;
            if (dist < 0.01f)
                return target;
            var approachedDist = Approach(0, dist, halfDistTime, t);
            return start + distVec.Normalized() * approachedDist;
        }

        private float Approach(float start, float target, float halfDistTime, float t) {
            if (Math.Abs(target - start) < 0.01f)
                return target;
            return target + (start - target) * (float) Math.Pow(2.0f, -t / halfDistTime);
        }

        public Vector3 Position { get; private set; }
        public static float GlobalYaw { get; set; }
        public RendererOptions RenderOptions { get; }

        public bool AutoRotate { get; set; } = true;
        private float _lastKnownGlobalYaw = 0;

        public float Yaw { get; set; } = 0;
        public float Pitch { get; set; } = -30.0f;
        public bool? ForceLighting { get; set; }

        public float _zoom = 1.0f;
        public float Zoom {
            get => _zoom;
            set {
                if (_zoom != value) {
                    _zoom = value;
                    _dist = null;
                }
            }
        }

        public float _userZoom = 1.0f;
        public float UserZoom {
            get => _userZoom;
            set {
                if (_userZoom != value) {
                    _userZoom = value;
                    _dist = null;
                }
            }
        }

        public float PosHeight { get; set; } = 0.45f;
        public Vector3 LightDirection { get; set; } = new Vector3(-0.50f, 0.25f, 0.75f);

        private bool _updateLightPalette = false;
        private Palette _lightPalette;
        public Palette LightPalette {
            get => _lightPalette;
            set {
                if (_lightPalette != value) {
                    if (value == null)
                        throw new ArgumentNullException(nameof(LightPalette));
                    if (value.ColorCount != 0x20)
                        throw new ArgumentOutOfRangeException(nameof(LightPalette));
                    _lightPalette = value;
                    _updateLightPalette = true;
                }
            }
        }

        public Color4 BackgroundColor = new(0.2f, 0.3f, 0.3f, 1.0f);

        private Point? _lastDragPos = null;

        private float _minX = 0f;
        private float _minY = 0f;
        private float _minZ = 0f;

        private float _maxX = 0f;
        private float _maxY = 0f;
        private float _maxZ = 0f;

        private float _width  = 0f;
        private float _height = 0f;
        private float _depth  = 0f;

        private float _size = 0f;
        private Vector3? _targetCenter;
        private float? _targetDist;
        private Vector3? _center;
        private float? _dist = 0f;

        private Matrix4 _projectionMatrix;
        private Matrix4 _viewMatrix;

        private bool _modelsNeedUpdate = false;

        private GeneralResources   _general  = null;
        private ScreenResources    _screen   = null;
        private ModelResources     _models   = null;
        private LightingResources  _lighting = null;

        private SGL_ModelRenderer _renderer = null;
        private BetterTimer _timer = null;

        private static BetterTimer _globalTimer = null;

        public event FrameTickEventHandler FrameTick;
    }
}
