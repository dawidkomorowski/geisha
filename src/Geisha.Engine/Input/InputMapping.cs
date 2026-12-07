using System.Collections.Immutable;

namespace Geisha.Engine.Input;

/// <summary>
///     Defines mappings from hardware input sources to logical actions and axes.
/// </summary>
public sealed class InputMapping
{
    /// <summary>
    ///     Creates a builder for defining input mappings.
    /// </summary>
    /// <returns>A new <see cref="InputMappingBuilder" /> instance.</returns>
    public static InputMappingBuilder CreateBuilder() => new();

    /// <summary>
    ///     Action mappings that associate hardware inputs with named logical actions.
    /// </summary>
    public ImmutableArray<ActionMapping> ActionMappings { get; init; } = ImmutableArray<ActionMapping>.Empty;

    /// <summary>
    ///     Axis mappings that combine hardware input values into named logical axes.
    /// </summary>
    public ImmutableArray<AxisMapping> AxisMappings { get; init; } = ImmutableArray<AxisMapping>.Empty;
}

/// <summary>
///     Defines the hardware inputs associated with a logical action.
/// </summary>
public readonly record struct ActionMapping()
{
    /// <summary>
    ///     Name identifying the logical action.
    /// </summary>
    public string ActionName { get; init; } = string.Empty;

    /// <summary>
    ///     Hardware inputs that can activate the logical action.
    /// </summary>
    public ImmutableArray<HardwareAction> HardwareActions { get; init; } = ImmutableArray<HardwareAction>.Empty;
}

/// <summary>
///     Defines the hardware axes combined to produce a logical axis.
/// </summary>
public readonly record struct AxisMapping()
{
    /// <summary>
    ///     Name identifying the logical axis.
    /// </summary>
    public string AxisName { get; init; } = string.Empty;

    /// <summary>
    ///     Hardware axes whose scaled values are combined to produce the logical axis.
    /// </summary>
    public ImmutableArray<HardwareAxis> HardwareAxes { get; init; } = ImmutableArray<HardwareAxis>.Empty;
}

/// <summary>
///     Represents a hardware input, such as a keyboard key, mouse button, or gamepad button or axis, that can activate a
///     logical action.
/// </summary>
public readonly record struct HardwareAction
{
    /// <summary>
    ///     Hardware input source evaluated for this action mapping.
    /// </summary>
    public InputSource InputSource { get; init; }

    /// <summary>
    ///     Threshold used to determine whether a gamepad-axis input activates the action.
    /// </summary>
    /// <remarks>
    ///     For a non-negative threshold, the action is active when the axis value is greater than or equal to the
    ///     threshold. For a negative threshold, it is active when the axis value is less than or equal to the threshold.
    ///     This value does not affect keyboard, mouse-button, or gamepad-button inputs.
    /// </remarks>
    public double Threshold { get; init; }
}

/// <summary>
///     Represents a hardware input, such as a keyboard key, mouse axis, or gamepad axis, that contributes to a logical
///     axis.
/// </summary>
public readonly record struct HardwareAxis
{
    /// <summary>
    ///     Hardware input source whose value contributes to the logical axis.
    /// </summary>
    public InputSource InputSource { get; init; }

    /// <summary>
    ///     Multiplier applied to the hardware input value before it is added to the logical axis value.
    /// </summary>
    /// <remarks>
    ///     For keyboard inputs, <c>+1</c> and <c>-1</c> commonly produce positive and negative contributions; for analog
    ///     inputs, the scale can adjust sensitivity.
    /// </remarks>
    public double Scale { get; init; }
}