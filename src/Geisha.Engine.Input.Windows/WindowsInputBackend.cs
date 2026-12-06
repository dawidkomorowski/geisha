using System;
using System.Drawing;
using System.Windows.Forms;
using Geisha.Engine.Core.Math;
using Geisha.Engine.Input.Backend;

namespace Geisha.Engine.Input.Windows;

/// <summary>
///     Input backend implementation for Windows. This implementation depends on WinForms, Win32 and XInput.
/// </summary>
public sealed class WindowsInputBackend : IInputBackend
{
    private readonly Form _form;

    private readonly KeyboardStateBuilder _keyboardStateBuilder = new();
    private readonly MouseStateBuilder _mouseStateBuilder = new();
    private Vector2 _lastCapturedMousePosition;
    private bool _cursorLocked;

    /// <summary>
    ///     Creates new instance of <see cref="WindowsInputBackend" /> that handles input for specified <see cref="Form" />
    ///     instance.
    /// </summary>
    /// <param name="form"><see cref="Form" /> instance for which input backend handles input.</param>
    public WindowsInputBackend(Form form)
    {
        _form = form;

        _form.KeyDown += FormOnKeyDown;
        _form.MouseDown += FormOnMouseDown;
        _form.MouseUp += FormOnMouseUp;
        _form.MouseMove += FormOnMouseMove;
        _form.MouseWheel += FormOnMouseWheel;
        _form.LostFocus += FormOnLostFocus;
        _form.GotFocus += FormOnGotFocus;
    }

    // TODO: Add documentation.
    public bool UseDefaultDeadZones { get; set; } = true;

    // TODO: Add documentation.
    public KeyboardState GetKeyboardState()
    {
        NativeKeyboard.SetBuilderToCurrentState(_keyboardStateBuilder);
        return _keyboardStateBuilder.Build();
    }

    // TODO: Add documentation.
    public MouseState GetMouseState()
    {
        if (_cursorLocked && _form.Focused)
        {
            // TODO: Proper implementation to calculate mouse position delta, especially for locked cursor,
            //       is to use RAW Input API that provides physical HID device packets with hardware delta.
            //       This is only a workaround for current mouse handling based on Cursor/MouseMoveEvent API.
            // TODO: Rebaseline when entering locked mode to avoid a spurious initial delta.
            // TODO: Rebaseline when leaving locked mode to exclude the last cursor warp.
            // TODO: Rebaseline when the window center changes to avoid a spurious delta.
            var clientSize = _form.ClientSize;
            var windowCenter = new Point(clientSize.Width / 2, clientSize.Height / 2);
            var screeMouseTarget = _form.PointToScreen(windowCenter);

            var cursorPosition = _form.PointToClient(Cursor.Position);
            Cursor.Position = screeMouseTarget;

            _mouseStateBuilder.Position = new Vector2(cursorPosition.X, cursorPosition.Y);
            _lastCapturedMousePosition = new Vector2(windowCenter.X, windowCenter.Y);
        }

        _mouseStateBuilder.PositionDelta = _mouseStateBuilder.Position - _lastCapturedMousePosition;
        var mouseState = _mouseStateBuilder.Build();
        _mouseStateBuilder.ScrollDelta = 0;
        _lastCapturedMousePosition = mouseState.Position;

        return mouseState;
    }

    // TODO: Add documentation.
    public GamepadState GetGamepadState(GamepadIndex gamepadIndex) => XInputController.GetState(gamepadIndex, UseDefaultDeadZones);

    // TODO: Add documentation.
    public void SetGamepadVibration(GamepadIndex gamepadIndex, GamepadVibration vibration) => XInputController.SetVibration(gamepadIndex, vibration);

    #region Event handlers

    // TODO: Add documentation.
    // TODO: Document it is current workaround for Locked mode and position delta.
    public bool OnCursorLockedCallback(bool locked)
    {
        _cursorLocked = locked;
        return true;
    }

    private void FormOnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F10)
        {
            e.SuppressKeyPress = true;
        }

        if (e.Modifiers == Keys.Alt)
        {
            e.SuppressKeyPress = true;
        }
    }

    private void FormOnMouseDown(object? sender, MouseEventArgs e)
    {
        switch (e.Button)
        {
            case MouseButtons.Left:
                _mouseStateBuilder.LeftButton = true;
                break;
            case MouseButtons.Middle:
                _mouseStateBuilder.MiddleButton = true;
                break;
            case MouseButtons.Right:
                _mouseStateBuilder.RightButton = true;
                break;
            case MouseButtons.XButton1:
                _mouseStateBuilder.XButton1 = true;
                break;
            case MouseButtons.XButton2:
                _mouseStateBuilder.XButton2 = true;
                break;
        }
    }

    private void FormOnMouseUp(object? sender, MouseEventArgs e)
    {
        switch (e.Button)
        {
            case MouseButtons.Left:
                _mouseStateBuilder.LeftButton = false;
                break;
            case MouseButtons.Middle:
                _mouseStateBuilder.MiddleButton = false;
                break;
            case MouseButtons.Right:
                _mouseStateBuilder.RightButton = false;
                break;
            case MouseButtons.XButton1:
                _mouseStateBuilder.XButton1 = false;
                break;
            case MouseButtons.XButton2:
                _mouseStateBuilder.XButton2 = false;
                break;
        }
    }

    private void FormOnMouseMove(object? sender, MouseEventArgs e)
    {
        _mouseStateBuilder.Position = new Vector2(e.X, e.Y);
    }

    private void FormOnMouseWheel(object? sender, MouseEventArgs e)
    {
        _mouseStateBuilder.ScrollDelta = e.Delta;
    }

    private static void FormOnLostFocus(object? sender, EventArgs e)
    {
        XInputController.Enable(false);
    }

    private static void FormOnGotFocus(object? sender, EventArgs e)
    {
        XInputController.Enable(true);
    }

    #endregion
}