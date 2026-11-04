using System;
using System.ComponentModel;
using System.Linq;
using OpenTK.Mathematics;
using SF3.MPD.Extensions;
using SF3.Win.App;
using SF3.Win.OpenGL.GLResources.MPD;

namespace SF3.Win.Controls {
    public partial class MPD_ViewerGLControl {
        private static Vector3? s_lastPosition = null;
        private static float? s_lastPitch      = null;
        private static float? s_lastYaw        = null;

        public void LookAtTarget(Vector3 target) {
            // Calculate the pitch/yaw to point the camera to that target.
            var posMinusTarget = Position - target;
            Pitch = -MathHelper.RadiansToDegrees((float) Math.Atan2(posMinusTarget.Y, double.Hypot(posMinusTarget.X, posMinusTarget.Z)));
            Yaw   =  MathHelper.RadiansToDegrees((float) Math.Atan2(posMinusTarget.X, posMinusTarget.Z));
        }

        public void LookAtSelectableObject(ISelectableObject obj) {
            var targetDist = GetSelectableObjectTargetAndDistance(obj);
            if (!targetDist.HasValue)
                return;

            LookAtTarget(targetDist.Value.Target);
            InvalidateFrame();
        }

        public void PanToSelectableObject(ISelectableObject obj) {
            var targetDist = GetSelectableObjectTargetAndDistance(obj);
            if (!targetDist.HasValue)
                return;

            var distVec = new Vector3(0, 0, targetDist.Value.Distance);
            var distForward = -distVec
                * Matrix3.CreateRotationX(MathHelper.DegreesToRadians(Pitch))
                * Matrix3.CreateRotationY(MathHelper.DegreesToRadians(Yaw));

            Position = targetDist.Value.Target - distForward;
            InvalidateFrame();
        }

        public void MoveCameraForward(float amount) {
            Position += new Vector3(0, 0, amount)
                * Matrix3.CreateRotationX(MathHelper.DegreesToRadians(Pitch))
                * Matrix3.CreateRotationY(MathHelper.DegreesToRadians(Yaw));
            InvalidateFrame();
        }

        public struct TargetAndDistance {
            public Vector3 Target;
            public float Distance;
        }

        public TargetAndDistance? GetSelectableObjectTargetAndDistance(ISelectableObject obj) {
            Vector3? target = null;

            if (obj is SelectableTile tileObj) {
                var tile = MPD_File.Surface.GetTile(tileObj.X, tileObj.Y);
                var tileVertices = tile.GetVertices(MPD_ModelResources.ModelOffsetX, MPD_ModelResources.ModelOffsetZ);
                target = new Vector3(
                    (tileObj.X + MPD_ModelResources.ModelOffsetX + 0.5f) * 32.0f,
                    tileVertices.Select(x => x.Y.Float).Average() * 32.0f,
                    (63 - tileObj.Y + MPD_ModelResources.ModelOffsetZ + 0.5f) * 32.0f
                );
            }
            else if (obj is SelectableModel modelObj) {
                if (MPD_File.ModelCollections.TryGetValue(modelObj.Collection, out var collection)) {
                    var modelInstance = collection.ModelInstances.FirstOrDefault(x => x.ModelInstanceID == modelObj.InstanceID);
                    if (modelInstance != null) {
                        target =
                            new Vector3(
                                modelInstance.PositionX,
                                -modelInstance.PositionY,
                                -modelInstance.PositionZ
                            )
                            * Matrix3.CreateRotationY(MPD_File.Settings.ModelsYRotation / -180.0f * (float) Math.PI)
                            + new Vector3(MPD_ModelResources.ModelOffsetX, 0, -MPD_ModelResources.ModelOffsetZ);
                    }
                }
            }
            else if (obj is SelectableActor actorObj) {
                var actor = AppResources.Get().ActiveScene?.Scene?.Actors?.FirstOrDefault(x => x.ID == actorObj.ID);
                if (actor != null) {
                    target = new Vector3(
                        actor.ActorX /  MPD_ModelResources.ModelOffsetX,
                        -actor.ActorY,
                        -actor.ActorZ - MPD_ModelResources.ModelOffsetZ
                    );
                }
            }

            if (!target.HasValue)
                return null;

            var dist = (float) Math.Sqrt(
                Math.Pow(target.Value.X - Position.X, 2) +
                Math.Pow(target.Value.Y - Position.Y, 2) +
                Math.Pow(target.Value.Z - Position.Z, 2)
            );

            return new TargetAndDistance { Target = target.Value, Distance = dist };
        }

        public void ResetCamera()
            => ResetCamera((0, 160.0f, 0), 140.0f);

        public void ResetCamera(Vector3 offset, float distance) {
            Position = new Vector3(0.0f, 13.312f, 29.088f) * distance + offset;
            LookAtTarget(offset);
        }

        private void SetInitialCameraPosition() {
            if (!s_lastPosition.HasValue || !s_lastPitch.HasValue || !s_lastYaw.HasValue)
                ResetCamera();
            else {
                Position = s_lastPosition.Value;
                Pitch    = s_lastPitch.Value;
                Yaw      = s_lastYaw.Value;
            }
        }

        private Vector3 _position = new Vector3(0, 0, 0);

        /// <summary>
        /// Position of the camera
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Vector3 Position {
            get => _position;
            set {
                if (value != _position) {
                    _position = value;
                    s_lastPosition = value;
                }
            }
        }

        private float _pitch = 0;

        /// <summary>
        /// Pitch, in degrees
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Pitch {
            get => _pitch;
            set {
                _pitch = Math.Clamp(value, -90, 90);
                s_lastPitch = _pitch;
                _renderer.InvalidateSpriteMatrices(_models);
            }
        }

        private float _yaw = 0;

        /// <summary>
        /// Yaw, in degrees
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Yaw {
            get => _yaw;
            set {
                _yaw = value - 360.0f * ((int) value / 360);
                s_lastYaw = _yaw;
                _renderer.InvalidateSpriteMatrices(_models);
            }
        }
    }
}
