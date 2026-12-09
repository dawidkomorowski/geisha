namespace Geisha.Engine.Input;

/// <summary>
///     Identifies an axis on a logical gamepad layout.
/// </summary>
/// <remarks>
///     Physical gamepads may map their controls to these axes differently. Stick axes are components of the corresponding
///     thumbstick; trigger axes represent the left and right triggers.
/// </remarks>
public enum GamepadAxis
{
    /// <summary>
    ///     Horizontal axis of the left thumbstick.
    /// </summary>
    LeftStickX,

    /// <summary>
    ///     Vertical axis of the left thumbstick.
    /// </summary>
    LeftStickY,

    /// <summary>
    ///     Horizontal axis of the right thumbstick.
    /// </summary>
    RightStickX,

    /// <summary>
    ///     Vertical axis of the right thumbstick.
    /// </summary>
    RightStickY,

    /// <summary>
    ///     Left trigger axis.
    /// </summary>
    LeftTrigger,

    /// <summary>
    ///     Right trigger axis.
    /// </summary>
    RightTrigger
}