namespace Geisha.Engine.Input.Backend;

// TODO: Improve these docs?
/// <summary>
///     Defines interface of input backend used by the engine.
/// </summary>
/// <remarks>
///     Input backend provides API for reading state of input devices.
/// </remarks>
public interface IInputBackend
{
    // TODO: Add documentation.
    bool UseDefaultDeadZones { get; set; }

    // TODO: Add documentation.
    KeyboardInput GetKeyboardInput();

    // TODO: Add documentation.
    MouseInput GetMouseInput();

    // TODO: Add documentation.
    // TODO: Document reconnect interval.
    GamepadState GetGamepadState(GamepadIndex gamepadIndex);

    // TODO: Add documentation.
    // TODO: Document vibration command is lost when gamepad is disconnected.
    void SetGamepadVibration(GamepadIndex gamepadIndex, GamepadVibration vibration);
}