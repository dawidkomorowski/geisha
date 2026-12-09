using System;
using System.Drawing;
using System.Windows.Forms;
using Geisha.Engine.Windowing.Backend;
using SharpDX.Windows;
using Size = Geisha.Engine.Core.Math.Size;

namespace Geisha.Engine.Windowing.Windows;

/// <summary>
///     Windowing backend implementation for Windows using WinForms.
/// </summary>
public sealed class WindowsWindowingBackend : IWindowingBackend, IDisposable
{
    private readonly RenderForm _renderForm;
    private DisplayMode _displayMode = DisplayMode.Windowed;
    private bool _cursorVisible = true;
    private CursorLockMode _cursorLockMode = CursorLockMode.None;
    private bool _cursorLockedHandledExternally;
    private WindowState _windowState;

    /// <summary>
    ///     Initializes a new instance of the <see cref="WindowsWindowingBackend" /> class.
    /// </summary>
    public WindowsWindowingBackend()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);

        _renderForm = new RenderForm();
        _renderForm.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        _renderForm.ClientSizeChanged += RenderForm_ClientSizeChanged;
        _renderForm.LocationChanged += RenderForm_LocationChanged;
        _renderForm.GotFocus += RenderForm_GotFocus;
        _renderForm.LostFocus += RenderForm_LostFocus;

        SaveWindowState();
    }

    /// <summary>
    ///     Gets the WinForms window managed by this backend.
    /// </summary>
    public Form Window => _renderForm;

    /// <summary>
    ///     Gets or sets a callback that can handle locked-cursor positioning.
    /// </summary>
    /// <remarks>
    ///     The callback is invoked when <see cref="CursorLockMode" /> changes. Its argument is <see langword="true" />
    ///     when the new mode is <see cref="CursorLockMode.Locked" />, and <see langword="false" /> otherwise. Return
    ///     <see langword="true" /> when the callback handles cursor positioning in locked mode; the backend then skips
    ///     its own cursor-centering behavior. This allows input handling to calculate mouse movement deltas while the
    ///     cursor is locked.
    /// </remarks>
    public Func<bool, bool>? CursorLockedCallback;

    /// <inheritdoc />
    public string WindowTitle
    {
        get => _renderForm.Text;
        set => _renderForm.Text = value;
    }

    /// <inheritdoc />
    public Size WindowClientSize
    {
        get
        {
            var clientSize = _renderForm.ClientSize;
            return new Size(clientSize.Width, clientSize.Height);
        }
        set => _renderForm.ClientSize = new System.Drawing.Size(value.Width, value.Height);
    }

    /// <inheritdoc />
    public DisplayMode DisplayMode
    {
        get => _displayMode;
        set
        {
            if (_displayMode == value)
            {
                return;
            }

            _displayMode = value;

            switch (value)
            {
                case DisplayMode.Windowed:
                    _renderForm.IsFullscreen = false;

                    // Force RenderForm to update window style.
                    _renderForm.AllowUserResizing = !_renderForm.AllowUserResizing;

                    RestoreWindowState();
                    break;
                case DisplayMode.Fullscreen:
                    SaveWindowState();
                    _renderForm.IsFullscreen = true;

                    // Force RenderForm to update window style.
                    _renderForm.AllowUserResizing = !_renderForm.AllowUserResizing;

                    _renderForm.AllowUserResizing = false;
                    _renderForm.WindowState = FormWindowState.Normal;
                    _renderForm.ClientSize = Screen.PrimaryScreen.Bounds.Size;
                    _renderForm.Location = new Point(0, 0);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported display mode.");
            }
        }
    }

    /// <inheritdoc />
    public bool AllowWindowResizing
    {
        get => _renderForm.AllowUserResizing;
        set => _renderForm.AllowUserResizing = value;
    }

    /// <inheritdoc />
    public bool CursorVisible
    {
        get => _cursorVisible;
        set
        {
            if (_cursorVisible == value)
            {
                return;
            }

            _cursorVisible = value;

            if (_cursorVisible)
            {
                Cursor.Show();
            }
            else
            {
                Cursor.Hide();
            }
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     In <see cref="CursorLockMode.Locked" /> mode, while the window is focused, the backend moves the cursor to
    ///     the center of the window on each update-loop iteration unless <see cref="CursorLockedCallback" /> handles
    ///     locked-cursor positioning. In <see cref="CursorLockMode.Confined" /> mode, the cursor is confined to the
    ///     window's client area while the window is focused. The confinement is released when the window loses focus
    ///     or the mode changes.
    /// </remarks>
    public CursorLockMode CursorLockMode
    {
        get => _cursorLockMode;
        set
        {
            if (_cursorLockMode == value)
            {
                return;
            }

            _cursorLockMode = value;

            var cursorLocked = _cursorLockMode is CursorLockMode.Locked;
            _cursorLockedHandledExternally = CursorLockedCallback?.Invoke(cursorLocked) ?? false;

            HandleCursorConfinedMode();
        }
    }

    /// <inheritdoc />
    public void RunUpdateLoop(Func<bool> updateCallback)
    {
        RenderLoop.Run(_renderForm, () =>
        {
            HandleCursorLockedMode();

            var shouldContinue = updateCallback();
            if (!shouldContinue) _renderForm.Close();
        });
    }

    /// <summary>
    ///     Releases the window resources.
    /// </summary>
    public void Dispose()
    {
        ReleaseCursorClip();

        _renderForm.ClientSizeChanged -= RenderForm_ClientSizeChanged;
        _renderForm.LocationChanged -= RenderForm_LocationChanged;
        _renderForm.GotFocus -= RenderForm_GotFocus;
        _renderForm.LostFocus -= RenderForm_LostFocus;

        _renderForm.Dispose();
    }

    private void SaveWindowState()
    {
        _windowState = new WindowState
        {
            AllowWindowResizing = _renderForm.AllowUserResizing,
            State = _renderForm.WindowState,
            ClientSize = _renderForm.ClientSize,
            Location = _renderForm.Location
        };
    }

    private void RestoreWindowState()
    {
        _renderForm.AllowUserResizing = _windowState.AllowWindowResizing;
        _renderForm.WindowState = _windowState.State;
        _renderForm.ClientSize = _windowState.ClientSize;
        _renderForm.Location = _windowState.Location;
    }

    private readonly record struct WindowState
    {
        public bool AllowWindowResizing { get; init; }
        public FormWindowState State { get; init; }
        public System.Drawing.Size ClientSize { get; init; }
        public Point Location { get; init; }
    }

    private void HandleCursorLockedMode()
    {
        if (!_renderForm.Focused) return;

        if (CursorLockMode is CursorLockMode.Locked && !_cursorLockedHandledExternally)
        {
            var clientSize = _renderForm.ClientSize;
            var windowCenter = new Point(clientSize.Width / 2, clientSize.Height / 2);
            var screeMouseTarget = _renderForm.PointToScreen(windowCenter);
            Cursor.Position = screeMouseTarget;
        }
    }

    private void HandleCursorConfinedMode()
    {
        if (_cursorLockMode is CursorLockMode.Confined && _renderForm.Focused)
        {
            ClipCursorToWindow(_renderForm);
        }
        else
        {
            ReleaseCursorClip();
        }
    }

    private void RenderForm_ClientSizeChanged(object? sender, EventArgs e)
    {
        HandleCursorConfinedMode();
    }

    private void RenderForm_LocationChanged(object? sender, EventArgs e)
    {
        HandleCursorConfinedMode();
    }

    private void RenderForm_GotFocus(object? sender, EventArgs e)
    {
        HandleCursorConfinedMode();
    }

    private void RenderForm_LostFocus(object? sender, EventArgs e)
    {
        HandleCursorConfinedMode();
    }

    private static void ClipCursorToWindow(Form window)
    {
        Cursor.Clip = window.RectangleToScreen(window.ClientRectangle);
    }

    private static void ReleaseCursorClip()
    {
        Cursor.Clip = Rectangle.Empty;
    }
}