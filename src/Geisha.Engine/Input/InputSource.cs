using System;
using System.Text;

namespace Geisha.Engine.Input;

/// <summary>
///     Represents a hardware input source such as a keyboard key, mouse button or axis, or gamepad button or axis.
///     Use <see cref="Kind" /> to determine the actual kind of input and the corresponding <c>As</c> method to retrieve
///     the underlying value.
/// </summary>
public readonly record struct InputSource
{
    private readonly Key _keyboardKey;
    private readonly MouseButton _mouseButton;
    private readonly MouseAxis _mouseAxis;
    private readonly GamepadIndex _gamepadIndex;
    private readonly GamepadButton _gamepadButton;
    private readonly GamepadAxis _gamepadAxis;

    /// <summary>
    ///     Creates an input source representing the specified keyboard key.
    /// </summary>
    /// <param name="key">Keyboard key represented by the input source.</param>
    /// <returns>An input source representing the specified keyboard key.</returns>
    public static InputSource Create(Key key) => new(key);

    /// <summary>
    ///     Creates an input source representing the specified mouse button.
    /// </summary>
    /// <param name="mouseButton">Mouse button represented by the input source.</param>
    /// <returns>An input source representing the specified mouse button.</returns>
    public static InputSource Create(MouseButton mouseButton) => new(mouseButton);

    /// <summary>
    ///     Creates an input source representing the specified mouse axis.
    /// </summary>
    /// <param name="mouseAxis">Mouse axis represented by the input source.</param>
    /// <returns>An input source representing the specified mouse axis.</returns>
    public static InputSource Create(MouseAxis mouseAxis) => new(mouseAxis);

    /// <summary>
    ///     Creates an input source representing the specified gamepad button.
    /// </summary>
    /// <param name="gamepadIndex">Index of the gamepad whose button is represented.</param>
    /// <param name="gamepadButton">Gamepad button represented by the input source.</param>
    /// <returns>An input source representing the specified gamepad button.</returns>
    public static InputSource Create(GamepadIndex gamepadIndex, GamepadButton gamepadButton) => new(gamepadIndex, gamepadButton);

    /// <summary>
    ///     Creates an input source representing the specified gamepad axis.
    /// </summary>
    /// <param name="gamepadIndex">Index of the gamepad whose axis is represented.</param>
    /// <param name="gamepadAxis">Gamepad axis represented by the input source.</param>
    /// <returns>An input source representing the specified gamepad axis.</returns>
    public static InputSource Create(GamepadIndex gamepadIndex, GamepadAxis gamepadAxis) => new(gamepadIndex, gamepadAxis);

    private InputSource(Key keyboardKey)
    {
        _keyboardKey = keyboardKey;
        _mouseButton = default;
        _mouseAxis = default;
        _gamepadIndex = default;
        _gamepadButton = default;
        _gamepadAxis = default;
        Kind = InputKind.KeyboardKey;
    }

    private InputSource(MouseButton mouseButton)
    {
        _keyboardKey = default;
        _mouseButton = mouseButton;
        _mouseAxis = default;
        _gamepadIndex = default;
        _gamepadButton = default;
        _gamepadAxis = default;
        Kind = InputKind.MouseButton;
    }

    private InputSource(MouseAxis mouseAxis)
    {
        _keyboardKey = default;
        _mouseButton = default;
        _mouseAxis = mouseAxis;
        _gamepadIndex = default;
        _gamepadButton = default;
        _gamepadAxis = default;
        Kind = InputKind.MouseAxis;
    }

    private InputSource(GamepadIndex gamepadIndex, GamepadButton gamepadButton)
    {
        _keyboardKey = default;
        _mouseButton = default;
        _mouseAxis = default;
        _gamepadIndex = gamepadIndex;
        _gamepadButton = gamepadButton;
        _gamepadAxis = default;
        Kind = InputKind.GamepadButton;
    }

    private InputSource(GamepadIndex gamepadIndex, GamepadAxis gamepadAxis)
    {
        _keyboardKey = default;
        _mouseButton = default;
        _mouseAxis = default;
        _gamepadIndex = gamepadIndex;
        _gamepadButton = default;
        _gamepadAxis = gamepadAxis;
        Kind = InputKind.GamepadAxis;
    }

    /// <summary>
    ///     Specifies the kind of hardware input represented by an <see cref="InputSource" />.
    /// </summary>
    public enum InputKind
    {
        /// <summary>
        ///     A keyboard key.
        /// </summary>
        KeyboardKey,

        /// <summary>
        ///     A mouse button.
        /// </summary>
        MouseButton,

        /// <summary>
        ///     A mouse axis.
        /// </summary>
        MouseAxis,

        /// <summary>
        ///     A gamepad button.
        /// </summary>
        GamepadButton,

        /// <summary>
        ///     A gamepad axis.
        /// </summary>
        GamepadAxis
    }

    /// <summary>
    ///     The kind of hardware input represented by this <see cref="InputSource" />.
    /// </summary>
    public InputKind Kind { get; }

    /// <summary>
    ///     Returns the keyboard key represented by this input source.
    /// </summary>
    /// <returns>The keyboard key represented by this input source.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when this input source does not represent a keyboard key.
    /// </exception>
    public Key AsKeyboardKey() => Kind is InputKind.KeyboardKey ? _keyboardKey : throw CreateInvalidInputKindException(Kind);

    /// <summary>
    ///     Returns the mouse button represented by this input source.
    /// </summary>
    /// <returns>The mouse button represented by this input source.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when this input source does not represent a mouse button.
    /// </exception>
    public MouseButton AsMouseButton() => Kind is InputKind.MouseButton ? _mouseButton : throw CreateInvalidInputKindException(Kind);

    /// <summary>
    ///     Returns the mouse axis represented by this input source.
    /// </summary>
    /// <returns>The mouse axis represented by this input source.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when this input source does not represent a mouse axis.
    /// </exception>
    public MouseAxis AsMouseAxis() => Kind is InputKind.MouseAxis ? _mouseAxis : throw CreateInvalidInputKindException(Kind);

    /// <summary>
    ///     Returns the gamepad index and button represented by this input source.
    /// </summary>
    /// <returns>The gamepad index and button represented by this input source.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when this input source does not represent a gamepad button.
    /// </exception>
    public (GamepadIndex Index, GamepadButton Button) AsGamepadButton()
        => Kind is InputKind.GamepadButton ? (_gamepadIndex, _gamepadButton) : throw CreateInvalidInputKindException(Kind);

    /// <summary>
    ///     Returns the gamepad index and axis represented by this input source.
    /// </summary>
    /// <returns>The gamepad index and axis represented by this input source.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when this input source does not represent a gamepad axis.
    /// </exception>
    public (GamepadIndex Index, GamepadAxis Axis) AsGamepadAxis()
        => Kind is InputKind.GamepadAxis ? (_gamepadIndex, _gamepadAxis) : throw CreateInvalidInputKindException(Kind);

    /// <summary>
    ///     Custom <see cref="PrintMembers"/> for synthesized <see cref="ToString" />.
    /// </summary>
    private bool PrintMembers(StringBuilder builder)
    {
        switch (Kind)
        {
            case InputKind.KeyboardKey:
                builder.Append($"{nameof(Kind)} = {Kind}, Key = {_keyboardKey}");
                break;
            case InputKind.MouseButton:
                builder.Append($"{nameof(Kind)} = {Kind}, Button = {_mouseButton}");
                break;
            case InputKind.MouseAxis:
                builder.Append($"{nameof(Kind)} = {Kind}, Axis = {_mouseAxis}");
                break;
            case InputKind.GamepadButton:
                builder.Append($"{nameof(Kind)} = {Kind}, Index = {_gamepadIndex}, Button = {_gamepadButton}");
                break;
            case InputKind.GamepadAxis:
                builder.Append($"{nameof(Kind)} = {Kind}, Index = {_gamepadIndex}, Axis = {_gamepadAxis}");
                break;
            default:
                throw new InvalidOperationException(); // TODO Convert to unreachable exception?
        }

        return true;
    }

    private static InvalidOperationException CreateInvalidInputKindException(InputKind inputKind)
    {
        return new InvalidOperationException($"Operation is not valid for input kind: {inputKind}.");
    }
}