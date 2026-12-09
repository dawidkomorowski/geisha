using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Geisha.Engine.Input.Assets.Serialization;

/// <summary>
///     Represents the deserialized content of an input mapping asset used to create an <see cref="InputMapping" />.
/// </summary>
/// <remarks>
///     Both mapping dictionaries must be present and non-null when the asset is loaded.
/// </remarks>
public sealed class InputMappingAssetContent
{
    /// <summary>
    ///     Hardware actions grouped by logical action name.
    /// </summary>
    public Dictionary<string, SerializableHardwareAction[]>? ActionMappings { get; init; }

    /// <summary>
    ///     Hardware axes grouped by logical axis name.
    /// </summary>
    public Dictionary<string, SerializableHardwareAxis[]>? AxisMappings { get; init; }
}

/// <summary>
///     Describes one hardware input mapped to a logical action in an input mapping asset.
/// </summary>
/// <remarks>
///     Specify exactly one source: a keyboard key, a mouse button, or a gamepad index paired with either a gamepad button
///     or a gamepad axis.
/// </remarks>
public readonly record struct SerializableHardwareAction
{
    /// <summary>
    ///     Keyboard key mapped to the logical action.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Key? Key { get; init; }

    /// <summary>
    ///     Mouse button mapped to the logical action.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MouseButton? MouseButton { get; init; }

    /// <summary>
    ///     Gamepad index paired with <see cref="GamepadButton" /> or <see cref="GamepadAxis" />.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadIndex? GamepadIndex { get; init; }

    /// <summary>
    ///     Gamepad button mapped to the logical action; must be paired with <see cref="GamepadIndex" />.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadButton? GamepadButton { get; init; }

    /// <summary>
    ///     Gamepad axis mapped to the logical action; must be paired with <see cref="GamepadIndex" />.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadAxis? GamepadAxis { get; init; }

    /// <summary>
    ///     Optional activation threshold for a gamepad-axis action. If omitted, the threshold is zero.
    /// </summary>
    public double? Threshold { get; init; }
}

/// <summary>
///     Describes one hardware input mapped to a logical axis in an input mapping asset.
/// </summary>
/// <remarks>
///     Specify exactly one source: a keyboard key, a mouse axis, or a gamepad index paired with a gamepad axis.
/// </remarks>
public readonly record struct SerializableHardwareAxis
{
    /// <summary>
    ///     Keyboard key mapped to the logical axis.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Key? Key { get; init; }

    /// <summary>
    ///     Mouse axis mapped to the logical axis.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MouseAxis? MouseAxis { get; init; }

    /// <summary>
    ///     Gamepad index paired with <see cref="GamepadAxis" />.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadIndex? GamepadIndex { get; init; }

    /// <summary>
    ///     Gamepad axis mapped to the logical axis; must be paired with <see cref="GamepadIndex" />.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GamepadAxis? GamepadAxis { get; init; }

    /// <summary>
    ///     Multiplier applied to the hardware input value when computing the logical axis value.
    /// </summary>
    public double Scale { get; init; }
}