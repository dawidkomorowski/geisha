namespace Geisha.Engine.Input;

/// <summary>
///     Identifies a button on a logical gamepad layout.
/// </summary>
/// <remarks>
///     Physical gamepads may map their controls to these buttons differently, and may not provide every button.
///     Face button names refer to their positions: on common Xbox layouts, bottom, right, left, and top correspond to
///     A, B, X, and Y; on common PlayStation layouts, they correspond to Cross, Circle, Square, and Triangle.
/// </remarks>
public enum GamepadButton
{
    /// <summary>
    ///     Up direction on the directional pad.
    /// </summary>
    DPadUp,

    /// <summary>
    ///     Down direction on the directional pad.
    /// </summary>
    DPadDown,

    /// <summary>
    ///     Left direction on the directional pad.
    /// </summary>
    DPadLeft,

    /// <summary>
    ///     Right direction on the directional pad.
    /// </summary>
    DPadRight,

    /// <summary>
    ///     Start button.
    /// </summary>
    Start,

    /// <summary>
    ///     Back or select button.
    /// </summary>
    Back,

    /// <summary>
    ///     Left thumbstick button.
    /// </summary>
    LeftStick,

    /// <summary>
    ///     Right thumbstick button.
    /// </summary>
    RightStick,

    /// <summary>
    ///     Left shoulder button.
    /// </summary>
    LeftShoulder,

    /// <summary>
    ///     Right shoulder button.
    /// </summary>
    RightShoulder,

    /// <summary>
    ///     Bottom face button.
    /// </summary>
    FaceBottom,

    /// <summary>
    ///     Right face button.
    /// </summary>
    FaceRight,

    /// <summary>
    ///     Left face button.
    /// </summary>
    FaceLeft,

    /// <summary>
    ///     Top face button.
    /// </summary>
    FaceTop
}