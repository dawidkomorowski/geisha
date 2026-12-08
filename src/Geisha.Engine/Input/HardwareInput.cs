using System;

namespace Geisha.Engine.Input;

/// <summary>
///     Represents the state of the keyboard, mouse, and four gamepad slots.
/// </summary>
/// <remarks>
///     The input system collects device states into a <see cref="HardwareInput" /> value during input processing.
/// </remarks>
public sealed class HardwareInput
{
    /// <summary>
    ///     Initializes a new instance with default keyboard and mouse states and disconnected gamepad states.
    /// </summary>
    public HardwareInput()
    {
        KeyboardState = default;
        MouseState = default;
        Gamepad1 = new GamepadState { Index = GamepadIndex.One };
        Gamepad2 = new GamepadState { Index = GamepadIndex.Two };
        Gamepad3 = new GamepadState { Index = GamepadIndex.Three };
        Gamepad4 = new GamepadState { Index = GamepadIndex.Four };
    }

    /// <summary>
    ///     Gets a <see cref="HardwareInput" /> instance with default keyboard and mouse states and disconnected gamepad states.
    /// </summary>
    public static HardwareInput Empty { get; } = new();

    /// <summary>
    ///     Gets or initializes the keyboard state.
    /// </summary>
    public KeyboardState KeyboardState { get; init; }

    /// <summary>
    ///     Gets or initializes the mouse state.
    /// </summary>
    public MouseState MouseState { get; init; }

    /// <summary>
    ///     Gets or initializes the state of gamepad one.
    /// </summary>
    public GamepadState Gamepad1 { get; init; }

    /// <summary>
    ///     Gets or initializes the state of gamepad two.
    /// </summary>
    public GamepadState Gamepad2 { get; init; }

    /// <summary>
    ///     Gets or initializes the state of gamepad three.
    /// </summary>
    public GamepadState Gamepad3 { get; init; }

    /// <summary>
    ///     Gets or initializes the state of gamepad four.
    /// </summary>
    public GamepadState Gamepad4 { get; init; }

    /// <summary>
    ///     Gets the state of the specified gamepad.
    /// </summary>
    /// <param name="index">Index of the gamepad.</param>
    /// <returns>The state of the gamepad identified by <paramref name="index" />.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when <paramref name="index" /> does not identify one of the four gamepad slots.
    /// </exception>
    public GamepadState GetGamepadState(GamepadIndex index) => index switch
    {
        GamepadIndex.One => Gamepad1,
        GamepadIndex.Two => Gamepad2,
        GamepadIndex.Three => Gamepad3,
        GamepadIndex.Four => Gamepad4,
        _ => throw new ArgumentOutOfRangeException(nameof(index), index, null)
    };
}