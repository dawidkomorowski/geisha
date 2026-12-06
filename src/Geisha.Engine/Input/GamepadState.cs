using System;
using Geisha.Engine.Core.Math;

namespace Geisha.Engine.Input;

// TODO: Add missing documentation.
// TODO: Other types use name "input" for similar state concept like KeyboardInput, MouseInput. Is it valid naming?
/// <summary>
///     Represents the state of a logical gamepad layout. Physical devices may map their controls to this layout
///     differently, and not every control may be available.
/// </summary>
public readonly record struct GamepadState
{
    public GamepadIndex Index { get; init; }
    public bool IsConnected { get; init; }
    public int PacketNumber { get; init; }
    public GamepadButtons Buttons { get; init; }
    public double LeftTrigger { get; init; }
    public double RightTrigger { get; init; }
    public Vector2 LeftStick { get; init; }
    public Vector2 RightStick { get; init; }

    public bool ButtonDPadUp => (Buttons & GamepadButtons.DPadUp) == GamepadButtons.DPadUp;
    public bool ButtonDPadDown => (Buttons & GamepadButtons.DPadDown) == GamepadButtons.DPadDown;
    public bool ButtonDPadLeft => (Buttons & GamepadButtons.DPadLeft) == GamepadButtons.DPadLeft;
    public bool ButtonDPadRight => (Buttons & GamepadButtons.DPadRight) == GamepadButtons.DPadRight;
    public bool ButtonStart => (Buttons & GamepadButtons.Start) == GamepadButtons.Start;
    public bool ButtonBack => (Buttons & GamepadButtons.Back) == GamepadButtons.Back;
    public bool ButtonLeftStick => (Buttons & GamepadButtons.LeftStick) == GamepadButtons.LeftStick;
    public bool ButtonRightStick => (Buttons & GamepadButtons.RightStick) == GamepadButtons.RightStick;
    public bool ButtonLeftShoulder => (Buttons & GamepadButtons.LeftShoulder) == GamepadButtons.LeftShoulder;
    public bool ButtonRightShoulder => (Buttons & GamepadButtons.RightShoulder) == GamepadButtons.RightShoulder;
    public bool ButtonFaceBottom => (Buttons & GamepadButtons.FaceBottom) == GamepadButtons.FaceBottom;
    public bool ButtonFaceRight => (Buttons & GamepadButtons.FaceRight) == GamepadButtons.FaceRight;
    public bool ButtonFaceLeft => (Buttons & GamepadButtons.FaceLeft) == GamepadButtons.FaceLeft;
    public bool ButtonFaceTop => (Buttons & GamepadButtons.FaceTop) == GamepadButtons.FaceTop;

    public bool this[GamepadButton button] => button switch
    {
        GamepadButton.DPadUp => ButtonDPadUp,
        GamepadButton.DPadDown => ButtonDPadDown,
        GamepadButton.DPadLeft => ButtonDPadLeft,
        GamepadButton.DPadRight => ButtonDPadRight,
        GamepadButton.Start => ButtonStart,
        GamepadButton.Back => ButtonBack,
        GamepadButton.LeftStick => ButtonLeftStick,
        GamepadButton.RightStick => ButtonRightStick,
        GamepadButton.LeftShoulder => ButtonLeftShoulder,
        GamepadButton.RightShoulder => ButtonRightShoulder,
        GamepadButton.FaceBottom => ButtonFaceBottom,
        GamepadButton.FaceRight => ButtonFaceRight,
        GamepadButton.FaceLeft => ButtonFaceLeft,
        GamepadButton.FaceTop => ButtonFaceTop,
        _ => throw new ArgumentOutOfRangeException(nameof(button), button, null)
    };
}