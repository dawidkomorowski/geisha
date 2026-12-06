using System;

namespace Geisha.Engine.Input;

// TODO: Revisit documentation.
/// <summary>
///     Represents state of input devices.
/// </summary>
public sealed class HardwareInput
{
    // TODO: Add documentation.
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
    ///     Empty hardware input.
    /// </summary>
    public static HardwareInput Empty { get; } = new();

    /// <summary>
    ///     State of keyboard.
    /// </summary>
    public KeyboardState KeyboardState { get; init; }

    /// <summary>
    ///     State of mouse.
    /// </summary>
    public MouseState MouseState { get; init; }

    // TODO: Add documentation.
    public GamepadState Gamepad1 { get; init; }

    // TODO: Add documentation.
    public GamepadState Gamepad2 { get; init; }

    // TODO: Add documentation.
    public GamepadState Gamepad3 { get; init; }

    // TODO: Add documentation.
    public GamepadState Gamepad4 { get; init; }

    // TODO: Add documentation.
    public GamepadState GetGamepadState(GamepadIndex index) => index switch
    {
        GamepadIndex.One => Gamepad1,
        GamepadIndex.Two => Gamepad2,
        GamepadIndex.Three => Gamepad3,
        GamepadIndex.Four => Gamepad4,
        _ => throw new ArgumentOutOfRangeException(nameof(index), index, null)
    };
}