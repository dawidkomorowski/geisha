using System;

namespace Geisha.Engine.Input;

/// <summary>
///     Provides access to captured hardware input and gamepad vibration controls.
/// </summary>
/// <remarks>
///     Hardware input state is captured during input processing. The state returned by this interface is the most recently
///     captured snapshot.
/// </remarks>
public interface IInputSystem
{
    /// <summary>
    ///     Gets or sets whether the default thumbstick dead zones and trigger threshold are applied to gamepad state.
    /// </summary>
    bool UseDefaultDeadZones { get; set; }

    /// <summary>
    ///     Gets the most recently captured state of the keyboard, mouse, and gamepads.
    /// </summary>
    /// <returns>The most recently captured <see cref="HardwareInput" /> snapshot.</returns>
    HardwareInput GetHardwareInput();

    /// <summary>
    ///     Gets the most recently captured state of the specified gamepad.
    /// </summary>
    /// <param name="gamepadIndex">Index of the gamepad.</param>
    /// <returns>The most recently captured state of the specified gamepad.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="gamepadIndex" /> does not identify one of the four gamepad slots.
    /// </exception>
    GamepadState GetGamepadState(GamepadIndex gamepadIndex);

    /// <summary>
    ///     Sets the vibration levels of the specified gamepad.
    /// </summary>
    /// <param name="gamepadIndex">Index of the gamepad.</param>
    /// <param name="vibration">Vibration levels to apply.</param>
    void SetGamepadVibration(GamepadIndex gamepadIndex, GamepadVibration vibration);
}