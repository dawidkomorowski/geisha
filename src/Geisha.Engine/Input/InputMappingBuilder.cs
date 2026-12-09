using System.Collections.Generic;
using System.Collections.Immutable;

namespace Geisha.Engine.Input;

/// <summary>
///     Builds <see cref="InputMapping" /> by mapping hardware input sources to logical actions and axes.
/// </summary>
/// <remarks>
///     Sources mapped to the same action name are grouped, and the action is active when any source is active. Sources
///     mapped to the same axis name are grouped, and their scaled values are summed to produce the logical axis value.
/// </remarks>
public sealed class InputMappingBuilder
{
    private readonly Dictionary<string, ImmutableArray<HardwareAction>.Builder> _actionMappings = new();
    private readonly Dictionary<string, ImmutableArray<HardwareAxis>.Builder> _axisMappings = new();

    /// <summary>
    ///     Maps a keyboard key to a logical action.
    /// </summary>
    /// <param name="actionName">Name of the logical action.</param>
    /// <param name="key">Keyboard key that activates the action.</param>
    /// <returns>This <see cref="InputMappingBuilder" /> instance.</returns>
    public InputMappingBuilder MapAction(string actionName, Key key) => MapAction(actionName, InputSource.Create(key), 0);

    /// <summary>
    ///     Maps a mouse button to a logical action.
    /// </summary>
    /// <param name="actionName">Name of the logical action.</param>
    /// <param name="mouseButton">Mouse button that activates the action.</param>
    /// <returns>This <see cref="InputMappingBuilder" /> instance.</returns>
    public InputMappingBuilder MapAction(string actionName, MouseButton mouseButton) => MapAction(actionName, InputSource.Create(mouseButton), 0);

    /// <summary>
    ///     Maps a gamepad button to a logical action.
    /// </summary>
    /// <param name="actionName">Name of the logical action.</param>
    /// <param name="gamepadIndex">Index of the gamepad.</param>
    /// <param name="gamepadButton">Gamepad button that activates the action.</param>
    /// <returns>This <see cref="InputMappingBuilder" /> instance.</returns>
    public InputMappingBuilder MapAction(string actionName, GamepadIndex gamepadIndex, GamepadButton gamepadButton)
        => MapAction(actionName, InputSource.Create(gamepadIndex, gamepadButton), 0);

    /// <summary>
    ///     Maps a gamepad axis to a logical action.
    /// </summary>
    /// <param name="actionName">Name of the logical action.</param>
    /// <param name="gamepadIndex">Index of the gamepad.</param>
    /// <param name="gamepadAxis">Gamepad axis whose value determines whether the action activates.</param>
    /// <param name="threshold">
    ///     Activation threshold. If non-negative, the action activates when the axis value is greater than or equal to
    ///     this value; if negative, it activates when the axis value is less than or equal to this value.
    /// </param>
    /// <returns>This <see cref="InputMappingBuilder" /> instance.</returns>
    public InputMappingBuilder MapAction(string actionName, GamepadIndex gamepadIndex, GamepadAxis gamepadAxis, double threshold)
        => MapAction(actionName, InputSource.Create(gamepadIndex, gamepadAxis), threshold);

    /// <summary>
    ///     Maps a keyboard key to a logical axis.
    /// </summary>
    /// <param name="axisName">Name of the logical axis.</param>
    /// <param name="key">Keyboard key that contributes to the logical axis value.</param>
    /// <param name="scale">Multiplier applied to the source value before it is added to the logical axis value.</param>
    /// <returns>This <see cref="InputMappingBuilder" /> instance.</returns>
    public InputMappingBuilder MapAxis(string axisName, Key key, double scale) => MapAxis(axisName, InputSource.Create(key), scale);

    /// <summary>
    ///     Maps a mouse axis to a logical axis.
    /// </summary>
    /// <param name="axisName">Name of the logical axis.</param>
    /// <param name="mouseAxis">Mouse axis that contributes to the logical axis value.</param>
    /// <param name="scale">Multiplier applied to the source value before it is added to the logical axis value.</param>
    /// <returns>This <see cref="InputMappingBuilder" /> instance.</returns>
    public InputMappingBuilder MapAxis(string axisName, MouseAxis mouseAxis, double scale) => MapAxis(axisName, InputSource.Create(mouseAxis), scale);

    /// <summary>
    ///     Maps a gamepad axis to a logical axis.
    /// </summary>
    /// <param name="axisName">Name of the logical axis.</param>
    /// <param name="gamepadIndex">Index of the gamepad.</param>
    /// <param name="gamepadAxis">Gamepad axis that contributes to the logical axis value.</param>
    /// <param name="scale">Multiplier applied to the source value before it is added to the logical axis value.</param>
    /// <returns>This <see cref="InputMappingBuilder" /> instance.</returns>
    public InputMappingBuilder MapAxis(string axisName, GamepadIndex gamepadIndex, GamepadAxis gamepadAxis, double scale)
        => MapAxis(axisName, InputSource.Create(gamepadIndex, gamepadAxis), scale);

    /// <summary>
    ///     Builds an <see cref="InputMapping" /> from mappings added to this builder.
    /// </summary>
    /// <returns>The input mapping built from the mappings added to this builder.</returns>
    public InputMapping Build()
    {
        var actionMappingsBuilder = ImmutableArray.CreateBuilder<ActionMapping>();

        foreach (var (actionName, builder) in _actionMappings)
        {
            actionMappingsBuilder.Add(new ActionMapping
            {
                ActionName = actionName,
                HardwareActions = builder.ToImmutable()
            });
        }

        var axisMappingsBuilder = ImmutableArray.CreateBuilder<AxisMapping>();

        foreach (var (axisName, builder) in _axisMappings)
        {
            axisMappingsBuilder.Add(new AxisMapping
            {
                AxisName = axisName,
                HardwareAxes = builder.ToImmutable()
            });
        }

        return new InputMapping
        {
            ActionMappings = actionMappingsBuilder.ToImmutable(),
            AxisMappings = axisMappingsBuilder.ToImmutable()
        };
    }

    private InputMappingBuilder MapAction(string actionName, InputSource inputSource, double threshold)
    {
        if (!_actionMappings.TryGetValue(actionName, out var builder))
        {
            builder = ImmutableArray.CreateBuilder<HardwareAction>();
            _actionMappings.Add(actionName, builder);
        }

        builder.Add(new HardwareAction { InputSource = inputSource, Threshold = threshold });

        return this;
    }

    private InputMappingBuilder MapAxis(string axisName, InputSource inputSource, double scale)
    {
        if (!_axisMappings.TryGetValue(axisName, out var builder))
        {
            builder = ImmutableArray.CreateBuilder<HardwareAxis>();
            _axisMappings.Add(axisName, builder);
        }

        builder.Add(new HardwareAxis { InputSource = inputSource, Scale = scale });

        return this;
    }
}