using System;
using Geisha.Engine.Core.Math;

namespace Geisha.Engine.Input;

// TODO: Add documentation.
// TODO: Other types use name "input" for similar state concept like KeyboardInput, MouseInput. Is it valid naming?
public readonly record struct ControllerState
{
    public ControllerIndex Index { get; init; }
    public bool IsConnected { get; init; }
    public int PacketNumber { get; init; }
    public ControllerButtons Buttons { get; init; }
    public double LeftTrigger { get; init; }
    public double RightTrigger { get; init; }
    public Vector2 LeftStick { get; init; }
    public Vector2 RightStick { get; init; }

    public bool ButtonDPadUp => (Buttons & ControllerButtons.DPadUp) == ControllerButtons.DPadUp;
    public bool ButtonDPadDown => (Buttons & ControllerButtons.DPadDown) == ControllerButtons.DPadDown;
    public bool ButtonDPadLeft => (Buttons & ControllerButtons.DPadLeft) == ControllerButtons.DPadLeft;
    public bool ButtonDPadRight => (Buttons & ControllerButtons.DPadRight) == ControllerButtons.DPadRight;
    public bool ButtonStart => (Buttons & ControllerButtons.Start) == ControllerButtons.Start;
    public bool ButtonBack => (Buttons & ControllerButtons.Back) == ControllerButtons.Back;
    public bool ButtonLeftStick => (Buttons & ControllerButtons.LeftStick) == ControllerButtons.LeftStick;
    public bool ButtonRightStick => (Buttons & ControllerButtons.RightStick) == ControllerButtons.RightStick;
    public bool ButtonLeftShoulder => (Buttons & ControllerButtons.LeftShoulder) == ControllerButtons.LeftShoulder;
    public bool ButtonRightShoulder => (Buttons & ControllerButtons.RightShoulder) == ControllerButtons.RightShoulder;
    public bool ButtonFaceBottom => (Buttons & ControllerButtons.FaceBottom) == ControllerButtons.FaceBottom;
    public bool ButtonFaceRight => (Buttons & ControllerButtons.FaceRight) == ControllerButtons.FaceRight;
    public bool ButtonFaceLeft => (Buttons & ControllerButtons.FaceLeft) == ControllerButtons.FaceLeft;
    public bool ButtonFaceTop => (Buttons & ControllerButtons.FaceTop) == ControllerButtons.FaceTop;

    public bool this[ControllerButton button] => button switch
    {
        ControllerButton.DPadUp => ButtonDPadUp,
        ControllerButton.DPadDown => ButtonDPadDown,
        ControllerButton.DPadLeft => ButtonDPadLeft,
        ControllerButton.DPadRight => ButtonDPadRight,
        ControllerButton.Start => ButtonStart,
        ControllerButton.Back => ButtonBack,
        ControllerButton.LeftStick => ButtonLeftStick,
        ControllerButton.RightStick => ButtonRightStick,
        ControllerButton.LeftShoulder => ButtonLeftShoulder,
        ControllerButton.RightShoulder => ButtonRightShoulder,
        ControllerButton.FaceBottom => ButtonFaceBottom,
        ControllerButton.FaceRight => ButtonFaceRight,
        ControllerButton.FaceLeft => ButtonFaceLeft,
        ControllerButton.FaceTop => ButtonFaceTop,
        _ => throw new ArgumentOutOfRangeException(nameof(button), button, null)
    };
}