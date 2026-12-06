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
    ///     Creates a new instance of <see cref="InputSource" /> representing the specified keyboard key.
    /// </summary>
    /// <param name="key">Keyboard key to be represented by the <see cref="InputSource" /> instance.</param>
    /// <returns><see cref="InputSource" /> representing the specified keyboard key.</returns>
    public static InputSource Create(Key key) => new(key);

    /// <summary>
    ///     Creates a new instance of <see cref="InputSource" /> representing the specified mouse button.
    /// </summary>
    /// <param name="mouseButton">Mouse button to be represented by the <see cref="InputSource" /> instance.</param>
    /// <returns><see cref="InputSource" /> representing the specified mouse button.</returns>
    public static InputSource Create(MouseButton mouseButton) => new(mouseButton);

    /// <summary>
    ///     Creates a new instance of <see cref="InputSource" /> representing the specified mouse axis.
    /// </summary>
    /// <param name="mouseAxis">Mouse axis to be represented by the <see cref="InputSource" /> instance.</param>
    /// <returns><see cref="InputSource" /> representing the specified mouse axis.</returns>
    public static InputSource Create(MouseAxis mouseAxis) => new(mouseAxis);

    // TODO: Add documentation.
    public static InputSource Create(GamepadIndex gamepadIndex, GamepadButton gamepadButton) => new(gamepadIndex, gamepadButton);

    // TODO: Add documentation.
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

        // TODO: Add documentation.
        GamepadButton,

        // TODO: Add documentation.
        GamepadAxis
    }

    /// <summary>
    ///     The kind of hardware input represented by this <see cref="InputSource" />.
    /// </summary>
    public InputKind Kind { get; }

    /// <summary>
    ///     Returns the <see cref="Key" /> represented by this <see cref="InputSource" />.
    /// </summary>
    /// <returns><see cref="Key" /> represented by this instance.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <see cref="Kind" /> is not <see cref="InputKind.KeyboardKey" />.
    /// </exception>
    public Key AsKeyboardKey() => Kind is InputKind.KeyboardKey ? _keyboardKey : throw CreateInvalidInputKindException(Kind);

    /// <summary>
    ///     Returns the <see cref="MouseButton" /> represented by this <see cref="InputSource" />.
    /// </summary>
    /// <returns><see cref="MouseButton" /> represented by this instance.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <see cref="Kind" /> is not <see cref="InputKind.MouseButton" />.
    /// </exception>
    public MouseButton AsMouseButton() => Kind is InputKind.MouseButton ? _mouseButton : throw CreateInvalidInputKindException(Kind);

    /// <summary>
    ///     Returns the <see cref="MouseAxis" /> represented by this <see cref="InputSource" />.
    /// </summary>
    /// <returns><see cref="MouseAxis" /> represented by this instance.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <see cref="Kind" /> is not <see cref="InputKind.MouseAxis" />.
    /// </exception>
    public MouseAxis AsMouseAxis() => Kind is InputKind.MouseAxis ? _mouseAxis : throw CreateInvalidInputKindException(Kind);

    // TODO: Add documentation.
    public (GamepadIndex Index, GamepadButton Button) AsGamepadButton()
        => Kind is InputKind.GamepadButton ? (_gamepadIndex, _gamepadButton) : throw CreateInvalidInputKindException(Kind);

    // TODO: Add documentation.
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