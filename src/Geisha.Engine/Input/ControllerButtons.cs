using System;

namespace Geisha.Engine.Input;

// TODO: Add documentation.
// TODO: Should it be named Controller Buttons or Gamepad buttons?
[Flags]
public enum ControllerButtons
{
    None = 0,
    DPadUp = 1,
    DPadDown = 2,
    DPadLeft = 4,
    DPadRight = 8,
    Start = 0x10,
    Back = 0x20,
    LeftStick = 0x40,
    RightStick = 0x80,
    LeftShoulder = 0x100,
    RightShoulder = 0x200,
    FaceBottom = 0x1000,
    FaceRight = 0x2000,
    FaceLeft = 0x4000,
    FaceTop = 0x8000
}