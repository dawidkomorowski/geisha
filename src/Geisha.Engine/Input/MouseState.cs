using Geisha.Engine.Core.Math;

namespace Geisha.Engine.Input;

/// <summary>
///     Represents state of the mouse.
/// </summary>
/// <remarks>
///     Value <c>true</c> of button state means the button is in pressed state. Value <c>false</c> of button state means
///     the button is in released state.
/// </remarks>
public readonly struct MouseState
{
    /// <summary>
    ///     Creates new instance of <see cref="MouseState" /> struct initialized as defined by
    ///     <see cref="MouseStateBuilder" /> instance.
    /// </summary>
    /// <param name="mouseStateBuilder">
    ///     <see cref="MouseStateBuilder" /> instance that defines position, scroll delta and state of all mouse buttons.
    /// </param>
    public MouseState(MouseStateBuilder mouseStateBuilder)
    {
        Position = mouseStateBuilder.Position;
        PositionDelta = mouseStateBuilder.PositionDelta;
        LeftButton = mouseStateBuilder.LeftButton;
        MiddleButton = mouseStateBuilder.MiddleButton;
        RightButton = mouseStateBuilder.RightButton;
        XButton1 = mouseStateBuilder.XButton1;
        XButton2 = mouseStateBuilder.XButton2;
        ScrollDelta = mouseStateBuilder.ScrollDelta;
    }

    /// <summary>
    ///     Position of the mouse relative to left upper corner of the window with X axis towards right and Y axis towards
    ///     bottom of the window.
    /// </summary>
    public Vector2 Position { get; }

    /// <summary>
    ///     Delta of the mouse position since last input capture. It is mouse movement vector relative to last captured
    ///     position of the mouse. <see cref="PositionDelta" /> is defined in the same coordinates as <see cref="Position" />.
    /// </summary>
    public Vector2 PositionDelta { get; }

    /// <summary>
    ///     State of the left mouse button. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
    /// </summary>
    public bool LeftButton { get; }

    /// <summary>
    ///     State of the middle mouse button. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
    /// </summary>
    public bool MiddleButton { get; }

    /// <summary>
    ///     State of the right mouse button. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
    /// </summary>
    public bool RightButton { get; }

    /// <summary>
    ///     State of the first extended mouse button. <c>true</c> indicates pressed state, while <c>false</c> indicates
    ///     released state.
    /// </summary>
    public bool XButton1 { get; }

    /// <summary>
    ///     State of the second extended mouse button. <c>true</c> indicates pressed state, while <c>false</c> indicates
    ///     released state.
    /// </summary>
    public bool XButton2 { get; }

    /// <summary>
    ///     Value indicating rotation of mouse wheel since last mouse input capture (typically last fixed update). Sign of the
    ///     value defines direction of rotation.
    /// </summary>
    /// <remarks>
    ///     This value is not normalized so the game should check for a positive or negative value rather than an aggregate
    ///     total.
    /// </remarks>
    public int ScrollDelta { get; }
}