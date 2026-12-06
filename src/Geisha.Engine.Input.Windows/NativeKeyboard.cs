using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Geisha.Engine.Input.Windows;

internal static class NativeKeyboard
{
    public static void SetBuilderToCurrentState(KeyboardStateBuilder keyboardStateBuilder)
    {
        unsafe
        {
            var keyboardStateBuffer = stackalloc byte[256];
            if (!GetKeyboardState(keyboardStateBuffer))
            {
                var error = Marshal.GetLastWin32Error();
                throw new Win32Exception(error);
            }

            keyboardStateBuilder.Backspace = GetKeyState(keyboardStateBuffer, Keys.Back);
            keyboardStateBuilder.Tab = GetKeyState(keyboardStateBuffer, Keys.Tab);
            keyboardStateBuilder.Enter = GetKeyState(keyboardStateBuffer, Keys.Enter);
            keyboardStateBuilder.LeftShift = GetKeyState(keyboardStateBuffer, Keys.LShiftKey);
            keyboardStateBuilder.RightShift = GetKeyState(keyboardStateBuffer, Keys.RShiftKey);
            keyboardStateBuilder.LeftCtrl = GetKeyState(keyboardStateBuffer, Keys.LControlKey);
            keyboardStateBuilder.RightCtrl = GetKeyState(keyboardStateBuffer, Keys.RControlKey);
            keyboardStateBuilder.LeftAlt = GetKeyState(keyboardStateBuffer, Keys.LMenu);
            keyboardStateBuilder.RightAlt = GetKeyState(keyboardStateBuffer, Keys.RMenu);
            keyboardStateBuilder.Pause = GetKeyState(keyboardStateBuffer, Keys.Pause);
            keyboardStateBuilder.CapsLock = GetKeyState(keyboardStateBuffer, Keys.CapsLock);
            keyboardStateBuilder.Escape = GetKeyState(keyboardStateBuffer, Keys.Escape);
            keyboardStateBuilder.Space = GetKeyState(keyboardStateBuffer, Keys.Space);
            keyboardStateBuilder.PageUp = GetKeyState(keyboardStateBuffer, Keys.PageUp);
            keyboardStateBuilder.PageDown = GetKeyState(keyboardStateBuffer, Keys.PageDown);
            keyboardStateBuilder.End = GetKeyState(keyboardStateBuffer, Keys.End);
            keyboardStateBuilder.Home = GetKeyState(keyboardStateBuffer, Keys.Home);
            keyboardStateBuilder.Left = GetKeyState(keyboardStateBuffer, Keys.Left);
            keyboardStateBuilder.Up = GetKeyState(keyboardStateBuffer, Keys.Up);
            keyboardStateBuilder.Right = GetKeyState(keyboardStateBuffer, Keys.Right);
            keyboardStateBuilder.Down = GetKeyState(keyboardStateBuffer, Keys.Down);
            keyboardStateBuilder.Insert = GetKeyState(keyboardStateBuffer, Keys.Insert);
            keyboardStateBuilder.Delete = GetKeyState(keyboardStateBuffer, Keys.Delete);
            keyboardStateBuilder.D0 = GetKeyState(keyboardStateBuffer, Keys.D0);
            keyboardStateBuilder.D1 = GetKeyState(keyboardStateBuffer, Keys.D1);
            keyboardStateBuilder.D2 = GetKeyState(keyboardStateBuffer, Keys.D2);
            keyboardStateBuilder.D3 = GetKeyState(keyboardStateBuffer, Keys.D3);
            keyboardStateBuilder.D4 = GetKeyState(keyboardStateBuffer, Keys.D4);
            keyboardStateBuilder.D5 = GetKeyState(keyboardStateBuffer, Keys.D5);
            keyboardStateBuilder.D6 = GetKeyState(keyboardStateBuffer, Keys.D6);
            keyboardStateBuilder.D7 = GetKeyState(keyboardStateBuffer, Keys.D7);
            keyboardStateBuilder.D8 = GetKeyState(keyboardStateBuffer, Keys.D8);
            keyboardStateBuilder.D9 = GetKeyState(keyboardStateBuffer, Keys.D9);
            keyboardStateBuilder.A = GetKeyState(keyboardStateBuffer, Keys.A);
            keyboardStateBuilder.B = GetKeyState(keyboardStateBuffer, Keys.B);
            keyboardStateBuilder.C = GetKeyState(keyboardStateBuffer, Keys.C);
            keyboardStateBuilder.D = GetKeyState(keyboardStateBuffer, Keys.D);
            keyboardStateBuilder.E = GetKeyState(keyboardStateBuffer, Keys.E);
            keyboardStateBuilder.F = GetKeyState(keyboardStateBuffer, Keys.F);
            keyboardStateBuilder.G = GetKeyState(keyboardStateBuffer, Keys.G);
            keyboardStateBuilder.H = GetKeyState(keyboardStateBuffer, Keys.H);
            keyboardStateBuilder.I = GetKeyState(keyboardStateBuffer, Keys.I);
            keyboardStateBuilder.J = GetKeyState(keyboardStateBuffer, Keys.J);
            keyboardStateBuilder.K = GetKeyState(keyboardStateBuffer, Keys.K);
            keyboardStateBuilder.L = GetKeyState(keyboardStateBuffer, Keys.L);
            keyboardStateBuilder.M = GetKeyState(keyboardStateBuffer, Keys.M);
            keyboardStateBuilder.N = GetKeyState(keyboardStateBuffer, Keys.N);
            keyboardStateBuilder.O = GetKeyState(keyboardStateBuffer, Keys.O);
            keyboardStateBuilder.P = GetKeyState(keyboardStateBuffer, Keys.P);
            keyboardStateBuilder.Q = GetKeyState(keyboardStateBuffer, Keys.Q);
            keyboardStateBuilder.R = GetKeyState(keyboardStateBuffer, Keys.R);
            keyboardStateBuilder.S = GetKeyState(keyboardStateBuffer, Keys.S);
            keyboardStateBuilder.T = GetKeyState(keyboardStateBuffer, Keys.T);
            keyboardStateBuilder.U = GetKeyState(keyboardStateBuffer, Keys.U);
            keyboardStateBuilder.V = GetKeyState(keyboardStateBuffer, Keys.V);
            keyboardStateBuilder.W = GetKeyState(keyboardStateBuffer, Keys.W);
            keyboardStateBuilder.X = GetKeyState(keyboardStateBuffer, Keys.X);
            keyboardStateBuilder.Y = GetKeyState(keyboardStateBuffer, Keys.Y);
            keyboardStateBuilder.Z = GetKeyState(keyboardStateBuffer, Keys.Z);
            keyboardStateBuilder.NumPad0 = GetKeyState(keyboardStateBuffer, Keys.NumPad0);
            keyboardStateBuilder.NumPad1 = GetKeyState(keyboardStateBuffer, Keys.NumPad1);
            keyboardStateBuilder.NumPad2 = GetKeyState(keyboardStateBuffer, Keys.NumPad2);
            keyboardStateBuilder.NumPad3 = GetKeyState(keyboardStateBuffer, Keys.NumPad3);
            keyboardStateBuilder.NumPad4 = GetKeyState(keyboardStateBuffer, Keys.NumPad4);
            keyboardStateBuilder.NumPad5 = GetKeyState(keyboardStateBuffer, Keys.NumPad5);
            keyboardStateBuilder.NumPad6 = GetKeyState(keyboardStateBuffer, Keys.NumPad6);
            keyboardStateBuilder.NumPad7 = GetKeyState(keyboardStateBuffer, Keys.NumPad7);
            keyboardStateBuilder.NumPad8 = GetKeyState(keyboardStateBuffer, Keys.NumPad8);
            keyboardStateBuilder.NumPad9 = GetKeyState(keyboardStateBuffer, Keys.NumPad9);
            keyboardStateBuilder.Multiply = GetKeyState(keyboardStateBuffer, Keys.Multiply);
            keyboardStateBuilder.Add = GetKeyState(keyboardStateBuffer, Keys.Add);
            keyboardStateBuilder.Subtract = GetKeyState(keyboardStateBuffer, Keys.Subtract);
            keyboardStateBuilder.Decimal = GetKeyState(keyboardStateBuffer, Keys.Decimal);
            keyboardStateBuilder.Divide = GetKeyState(keyboardStateBuffer, Keys.Divide);
            keyboardStateBuilder.F1 = GetKeyState(keyboardStateBuffer, Keys.F1);
            keyboardStateBuilder.F2 = GetKeyState(keyboardStateBuffer, Keys.F2);
            keyboardStateBuilder.F3 = GetKeyState(keyboardStateBuffer, Keys.F3);
            keyboardStateBuilder.F4 = GetKeyState(keyboardStateBuffer, Keys.F4);
            keyboardStateBuilder.F5 = GetKeyState(keyboardStateBuffer, Keys.F5);
            keyboardStateBuilder.F6 = GetKeyState(keyboardStateBuffer, Keys.F6);
            keyboardStateBuilder.F7 = GetKeyState(keyboardStateBuffer, Keys.F7);
            keyboardStateBuilder.F8 = GetKeyState(keyboardStateBuffer, Keys.F8);
            keyboardStateBuilder.F9 = GetKeyState(keyboardStateBuffer, Keys.F9);
            keyboardStateBuilder.F10 = GetKeyState(keyboardStateBuffer, Keys.F10);
            keyboardStateBuilder.F11 = GetKeyState(keyboardStateBuffer, Keys.F11);
            keyboardStateBuilder.F12 = GetKeyState(keyboardStateBuffer, Keys.F12);
            keyboardStateBuilder.NumLock = GetKeyState(keyboardStateBuffer, Keys.NumLock);
            keyboardStateBuilder.ScrollLock = GetKeyState(keyboardStateBuffer, Keys.Scroll);
            keyboardStateBuilder.Semicolon = GetKeyState(keyboardStateBuffer, Keys.OemSemicolon);
            keyboardStateBuilder.EqualsSign = GetKeyState(keyboardStateBuffer, Keys.Oemplus);
            keyboardStateBuilder.Comma = GetKeyState(keyboardStateBuffer, Keys.Oemcomma);
            keyboardStateBuilder.Dash = GetKeyState(keyboardStateBuffer, Keys.OemMinus);
            keyboardStateBuilder.Period = GetKeyState(keyboardStateBuffer, Keys.OemPeriod);
            keyboardStateBuilder.Slash = GetKeyState(keyboardStateBuffer, Keys.OemQuestion);
            keyboardStateBuilder.Tilde = GetKeyState(keyboardStateBuffer, Keys.Oemtilde);
            keyboardStateBuilder.OpenBrackets = GetKeyState(keyboardStateBuffer, Keys.OemOpenBrackets);
            keyboardStateBuilder.Backslash = GetKeyState(keyboardStateBuffer, Keys.OemPipe);
            keyboardStateBuilder.CloseBrackets = GetKeyState(keyboardStateBuffer, Keys.OemCloseBrackets);
            keyboardStateBuilder.Quotes = GetKeyState(keyboardStateBuffer, Keys.OemQuotes);
        }
    }

    private static unsafe bool GetKeyState(byte* keyboardStateBuffer, Keys key)
    {
        // Bitwise AND clears lower bits to ignore toggle state for NumLock, CapsLock, ScrollLock and only use upper bits for pressed state.
        return (keyboardStateBuffer[(int)key] & 0b11110000) != 0;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static unsafe extern bool GetKeyboardState(byte* lpKeyState);
}