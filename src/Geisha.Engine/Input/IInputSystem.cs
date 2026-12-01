namespace Geisha.Engine.Input;

// TODO: Add documentation.
// TODO: Test dependency injection for this interface.
public interface IInputSystem
{
    // TODO: Add documentation.
    // TODO: Should it be part of engine configuration?
    bool UseDefaultDeadZones { get; set; }

    // TODO: Add documentation.
    HardwareInput GetHardwareInput();

    // TODO: Add documentation.
    ControllerState GetControllerState(ControllerIndex controllerIndex);

    // TODO: Add documentation.
    void SetControllerVibration(ControllerIndex controllerIndex, Vibration vibration);
}