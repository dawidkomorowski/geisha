using System;
using Geisha.Engine.Core.Math;

namespace Geisha.Engine.Input;

/// <summary>
///     Represents the state of a logical gamepad layout. Physical devices may map their controls to this layout
///     differently, and not every control may be available.
/// </summary>
public readonly record struct GamepadState
{
    /// <summary>
    ///     Gets or initializes the gamepad slot this state represents.
    /// </summary>
    public GamepadIndex Index { get; init; }

    /// <summary>
    ///     Gets or initializes whether a gamepad is connected in this slot.
    /// </summary>
    public bool IsConnected { get; init; }

    /// <summary>
    ///     Gets or initializes the packet number reported with this gamepad state.
    /// </summary>
    public int PacketNumber { get; init; }

    /// <summary>
    ///     Gets or initializes the set of pressed buttons.
    /// </summary>
    public GamepadButtons Buttons { get; init; }

    /// <summary>
    ///     Gets or initializes the normalized left trigger value, from <c>0.0</c> (released) to <c>1.0</c> (fully pressed).
    /// </summary>
    public double LeftTrigger { get; init; }

    /// <summary>
    ///     Gets or initializes the normalized right trigger value, from <c>0.0</c> (released) to <c>1.0</c> (fully pressed).
    /// </summary>
    public double RightTrigger { get; init; }

    /// <summary>
    ///     Gets or initializes the normalized left thumbstick position. Each component ranges from <c>-1.0</c> to
    ///     <c>1.0</c>, and the vector's magnitude is at most <c>1.0</c>.
    /// </summary>
    public Vector2 LeftStick { get; init; }

    /// <summary>
    ///     Gets or initializes the normalized right thumbstick position. Each component ranges from <c>-1.0</c> to
    ///     <c>1.0</c>, and the vector's magnitude is at most <c>1.0</c>.
    /// </summary>
    public Vector2 RightStick { get; init; }

    /// <summary>
    ///     Gets whether the up direction on the directional pad is pressed.
    /// </summary>
    public bool ButtonDPadUp => (Buttons & GamepadButtons.DPadUp) == GamepadButtons.DPadUp;

    /// <summary>
    ///     Gets whether the down direction on the directional pad is pressed.
    /// </summary>
    public bool ButtonDPadDown => (Buttons & GamepadButtons.DPadDown) == GamepadButtons.DPadDown;

    /// <summary>
    ///     Gets whether the left direction on the directional pad is pressed.
    /// </summary>
    public bool ButtonDPadLeft => (Buttons & GamepadButtons.DPadLeft) == GamepadButtons.DPadLeft;

    /// <summary>
    ///     Gets whether the right direction on the directional pad is pressed.
    /// </summary>
    public bool ButtonDPadRight => (Buttons & GamepadButtons.DPadRight) == GamepadButtons.DPadRight;

    /// <summary>
    ///     Gets whether the Start button is pressed.
    /// </summary>
    public bool ButtonStart => (Buttons & GamepadButtons.Start) == GamepadButtons.Start;

    /// <summary>
    ///     Gets whether the Back or select button is pressed.
    /// </summary>
    public bool ButtonBack => (Buttons & GamepadButtons.Back) == GamepadButtons.Back;

    /// <summary>
    ///     Gets whether the left thumbstick button is pressed.
    /// </summary>
    public bool ButtonLeftStick => (Buttons & GamepadButtons.LeftStick) == GamepadButtons.LeftStick;

    /// <summary>
    ///     Gets whether the right thumbstick button is pressed.
    /// </summary>
    public bool ButtonRightStick => (Buttons & GamepadButtons.RightStick) == GamepadButtons.RightStick;

    /// <summary>
    ///     Gets whether the left shoulder button is pressed.
    /// </summary>
    public bool ButtonLeftShoulder => (Buttons & GamepadButtons.LeftShoulder) == GamepadButtons.LeftShoulder;

    /// <summary>
    ///     Gets whether the right shoulder button is pressed.
    /// </summary>
    public bool ButtonRightShoulder => (Buttons & GamepadButtons.RightShoulder) == GamepadButtons.RightShoulder;

    /// <summary>
    ///     Gets whether the bottom face button is pressed.
    /// </summary>
    public bool ButtonFaceBottom => (Buttons & GamepadButtons.FaceBottom) == GamepadButtons.FaceBottom;

    /// <summary>
    ///     Gets whether the right face button is pressed.
    /// </summary>
    public bool ButtonFaceRight => (Buttons & GamepadButtons.FaceRight) == GamepadButtons.FaceRight;

    /// <summary>
    ///     Gets whether the left face button is pressed.
    /// </summary>
    public bool ButtonFaceLeft => (Buttons & GamepadButtons.FaceLeft) == GamepadButtons.FaceLeft;

    /// <summary>
    ///     Gets whether the top face button is pressed.
    /// </summary>
    public bool ButtonFaceTop => (Buttons & GamepadButtons.FaceTop) == GamepadButtons.FaceTop;

    /// <summary>
    ///     Gets whether the specified gamepad button is pressed.
    /// </summary>
    /// <param name="button">The gamepad button to check.</param>
    /// <returns><see langword="true" /> if the button is pressed; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="button" /> is not a defined <see cref="GamepadButton" /> value.
    /// </exception>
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