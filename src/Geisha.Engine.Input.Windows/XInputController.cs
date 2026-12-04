using System;
using System.Diagnostics;
using Geisha.Engine.Core.Math;
using SharpDX;
using SharpDX.XInput;

namespace Geisha.Engine.Input.Windows;

internal static class XInputController
{
    public static void Enable(bool value) => Controller.SetReporting(value);

    private sealed class ControllerContext
    {
        private static readonly TimeSpan ReconnectInterval = TimeSpan.FromSeconds(2);
        private readonly Stopwatch _reconnectTimer;
        private bool _isConnected;

        public ControllerContext(UserIndex userIndex)
        {
            Controller = new Controller(userIndex);
            _isConnected = true; // Initially true to poll the very first state before waiting for reconnect.
            _reconnectTimer = Stopwatch.StartNew();
        }

        public Controller Controller { get; }
        public bool WaitingForReconnect => !_isConnected && _reconnectTimer.Elapsed < ReconnectInterval;

        public void UpdateConnectionStatus(bool isConnected)
        {
            _isConnected = isConnected;
            if (!_isConnected)
            {
                _reconnectTimer.Restart();
            }
        }
    }

    private static readonly ControllerContext Controller1 = new(UserIndex.One);
    private static readonly ControllerContext Controller2 = new(UserIndex.Two);
    private static readonly ControllerContext Controller3 = new(UserIndex.Three);
    private static readonly ControllerContext Controller4 = new(UserIndex.Four);

    private static ControllerContext GetControllerContext(ControllerIndex controllerIndex) => controllerIndex switch
    {
        ControllerIndex.One => Controller1,
        ControllerIndex.Two => Controller2,
        ControllerIndex.Three => Controller3,
        ControllerIndex.Four => Controller4,
        _ => throw new ArgumentOutOfRangeException(nameof(controllerIndex), controllerIndex, null)
    };

    public static ControllerState GetState(ControllerIndex controllerIndex, bool useDefaultDeadZones)
    {
        var controllerContext = GetControllerContext(controllerIndex);

        if (controllerContext.WaitingForReconnect)
        {
            return new ControllerState
            {
                Index = controllerIndex,
                IsConnected = false
            };
        }

        var isConnected = controllerContext.Controller.GetState(out var xInputState);
        controllerContext.UpdateConnectionStatus(isConnected);

        byte triggerThreshold = 0;
        short leftStickDeadZone = 0;
        short rightStickDeadZone = 0;

        if (useDefaultDeadZones)
        {
            triggerThreshold = Gamepad.TriggerThreshold;
            leftStickDeadZone = Gamepad.LeftThumbDeadZone;
            rightStickDeadZone = Gamepad.RightThumbDeadZone;
        }

        var leftTriggerNormalized = NormalizeXInputTrigger(xInputState.Gamepad.LeftTrigger, triggerThreshold);
        var rightTriggerNormalized = NormalizeXInputTrigger(xInputState.Gamepad.RightTrigger, triggerThreshold);
        var leftStickNormalized = NormalizeXInputStick(xInputState.Gamepad.LeftThumbX, xInputState.Gamepad.LeftThumbY, leftStickDeadZone);
        var rightStickNormalized = NormalizeXInputStick(xInputState.Gamepad.RightThumbX, xInputState.Gamepad.RightThumbY, rightStickDeadZone);

        return new ControllerState
        {
            Index = controllerIndex,
            IsConnected = isConnected,
            PacketNumber = xInputState.PacketNumber,
            Buttons = MapXInputButtons(xInputState.Gamepad.Buttons),
            LeftTrigger = leftTriggerNormalized,
            RightTrigger = rightTriggerNormalized,
            LeftStick = leftStickNormalized,
            RightStick = rightStickNormalized
        };
    }

    public static void SetVibration(ControllerIndex controllerIndex, Vibration vibration)
    {
        var controllerContext = GetControllerContext(controllerIndex);

        if (controllerContext.WaitingForReconnect)
        {
            return;
        }

        try
        {
            controllerContext.Controller.SetVibration(new SharpDX.XInput.Vibration
            {
                LeftMotorSpeed = ToXInputMotorSpeed(vibration.LeftMotorSpeed),
                RightMotorSpeed = ToXInputMotorSpeed(vibration.RightMotorSpeed)
            });
            controllerContext.UpdateConnectionStatus(true);
        }
        catch (SharpDXException e)
        {
            // Workaround for SharpDX: ignore exception thrown when device is disconnected.
            // When migrated to Silk.NET the return value will indicate failure without exception.
            const int deviceDisconnected = unchecked((int)0x8007048F);
            if (e.ResultCode.Code == deviceDisconnected)
            {
                controllerContext.UpdateConnectionStatus(false);
            }
            else
            {
                throw;
            }
        }
    }

    private static double NormalizeXInputTrigger(byte value, byte threshold) =>
        value <= threshold ? 0 : (double)(value - threshold) / (byte.MaxValue - threshold);

    private static Vector2 NormalizeXInputStick(short x, short y, short deadZone)
    {
        var normalizedX = NormalizeShort(x);
        var normalizedY = NormalizeShort(y);
        var normalizedDeadZone = NormalizeShort(deadZone);

        var stickVector = new Vector2(normalizedX, normalizedY);
        var length = stickVector.Length;
        if (length <= normalizedDeadZone)
        {
            return Vector2.Zero;
        }

        var rescaledLength = (Math.Clamp(length, 0, 1) - normalizedDeadZone) / (1d - normalizedDeadZone);
        return stickVector.OfLength(rescaledLength);
    }

    private static double NormalizeShort(short value) => value >= 0 ? (double)value / short.MaxValue : (double)value / -short.MinValue;

    private static ControllerButtons MapXInputButtons(GamepadButtonFlags xInputButtons)
    {
        var buttons = ControllerButtons.None;

        if ((xInputButtons & GamepadButtonFlags.DPadUp) == GamepadButtonFlags.DPadUp)
            buttons |= ControllerButtons.DPadUp;
        if ((xInputButtons & GamepadButtonFlags.DPadDown) == GamepadButtonFlags.DPadDown)
            buttons |= ControllerButtons.DPadDown;
        if ((xInputButtons & GamepadButtonFlags.DPadLeft) == GamepadButtonFlags.DPadLeft)
            buttons |= ControllerButtons.DPadLeft;
        if ((xInputButtons & GamepadButtonFlags.DPadRight) == GamepadButtonFlags.DPadRight)
            buttons |= ControllerButtons.DPadRight;
        if ((xInputButtons & GamepadButtonFlags.Start) == GamepadButtonFlags.Start)
            buttons |= ControllerButtons.Start;
        if ((xInputButtons & GamepadButtonFlags.Back) == GamepadButtonFlags.Back)
            buttons |= ControllerButtons.Back;
        if ((xInputButtons & GamepadButtonFlags.LeftThumb) == GamepadButtonFlags.LeftThumb)
            buttons |= ControllerButtons.LeftStick;
        if ((xInputButtons & GamepadButtonFlags.RightThumb) == GamepadButtonFlags.RightThumb)
            buttons |= ControllerButtons.RightStick;
        if ((xInputButtons & GamepadButtonFlags.LeftShoulder) == GamepadButtonFlags.LeftShoulder)
            buttons |= ControllerButtons.LeftShoulder;
        if ((xInputButtons & GamepadButtonFlags.RightShoulder) == GamepadButtonFlags.RightShoulder)
            buttons |= ControllerButtons.RightShoulder;
        if ((xInputButtons & GamepadButtonFlags.A) == GamepadButtonFlags.A)
            buttons |= ControllerButtons.FaceBottom;
        if ((xInputButtons & GamepadButtonFlags.B) == GamepadButtonFlags.B)
            buttons |= ControllerButtons.FaceRight;
        if ((xInputButtons & GamepadButtonFlags.X) == GamepadButtonFlags.X)
            buttons |= ControllerButtons.FaceLeft;
        if ((xInputButtons & GamepadButtonFlags.Y) == GamepadButtonFlags.Y)
            buttons |= ControllerButtons.FaceTop;

        return buttons;
    }

    private static ushort ToXInputMotorSpeed(double value) => (ushort)(Math.Clamp(value, 0d, 1d) * ushort.MaxValue);
}