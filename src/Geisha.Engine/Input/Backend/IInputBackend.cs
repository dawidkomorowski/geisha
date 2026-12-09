namespace Geisha.Engine.Input.Backend;

/// <summary>
///     Provides access to the state and vibration controls of input devices.
/// </summary>
/// <remarks>
///     Implementations connect platform-specific input APIs to the engine's keyboard, mouse, and gamepad state, and
///     handle gamepad vibration requests.
/// </remarks>
public interface IInputBackend
{
    /// <summary>
    ///     Gets or sets whether the backend applies its default dead zones when reading gamepad axes and triggers.
    /// </summary>
    bool UseDefaultDeadZones { get; set; }

    /// <summary>
    ///     Gets the current keyboard state.
    /// </summary>
    KeyboardState GetKeyboardState();

    /// <summary>
    ///     Gets the current mouse state.
    /// </summary>
    MouseState GetMouseState();

    /// <summary>
    ///     Gets the current state of the specified gamepad.
    /// </summary>
    /// <param name="gamepadIndex">The gamepad to query.</param>
    /// <returns>The state of the specified gamepad, including whether it is connected.</returns>
    GamepadState GetGamepadState(GamepadIndex gamepadIndex);

    /// <summary>
    ///     Sets the vibration levels of the specified gamepad.
    /// </summary>
    /// <param name="gamepadIndex">The gamepad to control.</param>
    /// <param name="vibration">The vibration levels to apply.</param>
    void SetGamepadVibration(GamepadIndex gamepadIndex, GamepadVibration vibration);
}