namespace Geisha.Engine.Input;

// TODO: Add documentation.
public interface IInputSystem
{
    // TODO: Add documentation.
    bool UseDefaultDeadZones { get; set; }

    // TODO: Add documentation.
    HardwareInput GetHardwareInput();

    // TODO: Add documentation.
    GamepadState GetGamepadState(GamepadIndex gamepadIndex);

    // TODO: Add documentation.
    void SetGamepadVibration(GamepadIndex gamepadIndex, GamepadVibration vibration);
}