namespace Geisha.Engine.Input;

/// <summary>
///     Configuration of the engine's input subsystem.
/// </summary>
public sealed record InputConfiguration
{
    /// <summary>
    ///     Specifies whether the default thumbstick dead zones and trigger threshold are applied to gamepad input. Default
    ///     is <see langword="true" />.
    /// </summary>
    /// <remarks>
    ///     This value initializes the input backend setting when the engine starts. To change it at runtime, use
    ///     <see cref="IInputSystem.UseDefaultDeadZones" />.
    /// </remarks>
    public bool UseDefaultDeadZones { get; init; } = true;
}