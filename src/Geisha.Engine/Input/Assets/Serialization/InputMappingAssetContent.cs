using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Geisha.Engine.Input.Assets.Serialization;

/// <summary>
///     Defines input mapping asset content to be used to load <see cref="InputMapping" /> from a file into memory.
/// </summary>
public sealed class InputMappingAssetContent
{
    /// <summary>
    ///     Action mappings dictionary. Dictionary key is an action name and value is a list of hardware actions.
    /// </summary>
    public Dictionary<string, SerializableHardwareAction[]>? ActionMappings { get; init; }

    /// <summary>
    ///     Axis mappings dictionary. Dictionary key is an axis name and value is a list of hardware axes.
    /// </summary>
    public Dictionary<string, SerializableHardwareAxis[]>? AxisMappings { get; init; }
}

/// <summary>
///     Defines <see cref="HardwareAction" /> in input mapping asset content.
/// </summary>
public readonly record struct SerializableHardwareAction
{
    /// <summary>
    ///     Keyboard key mapped to action.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Key? Key { get; init; }

    /// <summary>
    ///     Mouse button mapped to action.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MouseButton? MouseButton { get; init; }

    // TODO: Add documentation.
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadIndex? GamepadIndex { get; init; }

    // TODO: Add documentation.
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadButton? GamepadButton { get; init; }

    // TODO: Add documentation.
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadAxis? GamepadAxis { get; init; }

    // TODO: Add documentation.
    public double? Threshold { get; init; }
}

/// <summary>
///     Defines <see cref="HardwareAxis" /> in input mapping asset content.
/// </summary>
public readonly record struct SerializableHardwareAxis
{
    /// <summary>
    ///     Keyboard key mapped to axis.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Key? Key { get; init; }

    /// <summary>
    ///     Mouse axis mapped to axis.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MouseAxis? MouseAxis { get; init; }

    // TODO: Add documentation.
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadIndex? GamepadIndex { get; init; }

    // TODO: Add documentation.
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadAxis? GamepadAxis { get; init; }

    /// <summary>
    ///     Scaling factor of hardware axis state to logical axis state.
    /// </summary>
    public double Scale { get; init; }
}