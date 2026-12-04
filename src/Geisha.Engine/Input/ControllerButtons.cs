using System;

namespace Geisha.Engine.Input;

// TODO: Add documentation.
// TODO: Should it be named Controller Buttons or Gamepad buttons?
[Flags]
public enum ControllerButtons
{
    None = 0,
    DPadUp = 1 << 0,
    DPadDown = 1 << 1,
    DPadLeft = 1 << 2,
    DPadRight = 1 << 3,
    Start = 1 << 4,
    Back = 1 << 5,
    LeftStick = 1 << 6,
    RightStick = 1 << 7,
    LeftShoulder = 1 << 8,
    RightShoulder = 1 << 9,
    FaceBottom = 1 << 10,
    FaceRight = 1 << 11,
    FaceLeft = 1 << 12,
    FaceTop = 1 << 13
}