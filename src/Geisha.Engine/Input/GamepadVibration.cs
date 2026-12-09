namespace Geisha.Engine.Input;

/// <summary>
///     Specifies the requested vibration levels for a gamepad's motors.
/// </summary>
public readonly record struct GamepadVibration
{
    /// <summary>
    ///     Gets or initializes the normalized speed requested for the left vibration motor. A value of <c>0.0</c>
    ///     requests no vibration, and <c>1.0</c> requests maximum vibration.
    /// </summary>
    public double LeftMotorSpeed { get; init; }

    /// <summary>
    ///     Gets or initializes the normalized speed requested for the right vibration motor. A value of <c>0.0</c>
    ///     requests no vibration, and <c>1.0</c> requests maximum vibration.
    /// </summary>
    public double RightMotorSpeed { get; init; }
}