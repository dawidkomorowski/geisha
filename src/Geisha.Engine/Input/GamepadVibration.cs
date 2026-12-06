namespace Geisha.Engine.Input;

// TODO: Add documentation.
public readonly record struct GamepadVibration
{
    public double LeftMotorSpeed { get; init; }
    public double RightMotorSpeed { get; init; }
}