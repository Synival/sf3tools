using System;

namespace SF3.Types {
    public class ActorCommandParams : Attribute {
        public ActorCommandParams(params string[] @params) {
            Params = @params;
        }

        public string[] Params { get; }
    }

    public enum ActorCommandType {
        [ActorCommandParams("frames")] Wait = 0x00,
        [ActorCommandParams()] WaitUntilAtTargetPosition = 0x01,
        [ActorCommandParams("posX", "posY", "posZ")] SetPosition = 0x02,
        [ActorCommandParams("posX", "posY", "posZ")] SetTargetPosition = 0x03,
        [ActorCommandParams("posX", "posY", "posZ")] ModifyTargetPosition = 0x04,
        [ActorCommandParams("modifyPosX", "modifyPosY", "modifyPosZ")] ModifyPositionFromPov = 0x05,
        [ActorCommandParams("turnAngle", "distance")] SetTargetPositionAhead = 0x06,
        [ActorCommandParams("angle", "distance")] SetTargetPositionInDirection = 0x07,
        [ActorCommandParams("dist1", "dist2", "maxFromHome")] WanderWithCollision = 0x08,
        [ActorCommandParams("dist1", "dist2", "maxFromHome")] WanderWithoutCollision = 0x09,
        [ActorCommandParams()] UpdateFollowTargetPosition = 0x0A,
        [ActorCommandParams()] MoveTowardTargetActor = 0x0B,
        [ActorCommandParams("times", "scriptPosition/label")] LoopNTimes = 0x0C,
        [ActorCommandParams("scriptPosition/label")] Goto = 0x0D,
        [ActorCommandParams("scriptPosition/label")] GotoIfTestIsTrue = 0x0E,
        [ActorCommandParams("scriptPosition/label")] GotoIfTestIsFalse = 0x0F,
        [ActorCommandParams()] Done = 0x10,
        [ActorCommandParams("gameFlag")] TestIfGameFlagIsSet = 0x11,
        [ActorCommandParams("gameFlag")] GameFlagOn = 0x12,
        [ActorCommandParams("gameFlag")] GameFlagOff = 0x13,
        [ActorCommandParams("gameFlag")] GameFlagToggle = 0x14,
        [ActorCommandParams("property", "value")] SetProperty = 0x15,
        [ActorCommandParams("property", "value")] ModifyProperty = 0x16,
        [ActorCommandParams("property", "value")] TestIfPropertyHasValue = 0x17,
        [ActorCommandParams()] MoveIfButtonDown = 0x18,
        [ActorCommandParams()] MoveIfButtonDownWithPushing = 0x19,
        [ActorCommandParams()] CheckForFieldMenuAction = 0x1A,
        [ActorCommandParams()] DeleteSelf = 0x1B,
        [ActorCommandParams("animation")] SetSpriteAnimation = 0x1C,
        [ActorCommandParams("unused")] SkipValue = 0x1D,
        [ActorCommandParams("music/sound")] PlayMusicOrSound = 0x1E,
        [ActorCommandParams("scriptAddr")] SwitchToScript = 0x1F, /* keeps going */
        [ActorCommandParams()] Reserved0x20 = 0x20,
        [ActorCommandParams()] Reserved0x21 = 0x21,
        [ActorCommandParams("functionAddr")] RunFunction = 0x22,
        [ActorCommandParams()] Reserved0x23 = 0x23,
        [ActorCommandParams()] Reserved0x24 = 0x24,
        [ActorCommandParams()] Reserved0x25 = 0x25,
        [ActorCommandParams()] Reserved0x26 = 0x26,
        [ActorCommandParams()] Reserved0x27 = 0x27,
        [ActorCommandParams()] Reserved0x28 = 0x28,
        [ActorCommandParams()] Reserved0x29 = 0x29,
        [ActorCommandParams()] Reserved0x2A = 0x2A,
        [ActorCommandParams()] Reserved0x2B = 0x2B,
        [ActorCommandParams()] Reserved0x2C = 0x2C,
        [ActorCommandParams()] Reserved0x2D = 0x2D,
        [ActorCommandParams()] Reserved0x2E = 0x2E,
    }
}
