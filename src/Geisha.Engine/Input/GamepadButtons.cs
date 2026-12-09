using System;

namespace Geisha.Engine.Input;

/// <summary>
///     Specifies a combination of pressed buttons on a gamepad.
/// </summary>
/// <remarks>
///     This enumeration supports bitwise combinations of its values.
/// </remarks>
[Flags]
public enum GamepadButtons
{
    /// <summary>
    ///     No buttons are pressed.
    /// </summary>
    None = 0,

    /// <summary>
    ///     Up direction on the directional pad.
    /// </summary>
    DPadUp = 1 << 0,

    /// <summary>
    ///     Down direction on the directional pad.
    /// </summary>
    DPadDown = 1 << 1,

    /// <summary>
    ///     Left direction on the directional pad.
    /// </summary>
    DPadLeft = 1 << 2,

    /// <summary>
    ///     Right direction on the directional pad.
    /// </summary>
    DPadRight = 1 << 3,

    /// <summary>
    ///     Start button.
    /// </summary>
    Start = 1 << 4,

    /// <summary>
    ///     Back or select button.
    /// </summary>
    Back = 1 << 5,

    /// <summary>
    ///     Left thumbstick button.
    /// </summary>
    LeftStick = 1 << 6,

    /// <summary>
    ///     Right thumbstick button.
    /// </summary>
    RightStick = 1 << 7,

    /// <summary>
    ///     Left shoulder button.
    /// </summary>
    LeftShoulder = 1 << 8,

    /// <summary>
    ///     Right shoulder button.
    /// </summary>
    RightShoulder = 1 << 9,

    /// <summary>
    ///     Bottom face button.
    /// </summary>
    FaceBottom = 1 << 10,

    /// <summary>
    ///     Right face button.
    /// </summary>
    FaceRight = 1 << 11,

    /// <summary>
    ///     Left face button.
    /// </summary>
    FaceLeft = 1 << 12,

    /// <summary>
    ///     Top face button.
    /// </summary>
    FaceTop = 1 << 13
}