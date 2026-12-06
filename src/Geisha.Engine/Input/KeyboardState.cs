using System;

namespace Geisha.Engine.Input
{
    /// <summary>
    ///     Represents state of the keyboard.
    /// </summary>
    /// <remarks>
    ///     Value <c>true</c> of key state means the key is in pressed state. Value <c>false</c> of key state means the
    ///     key is in released state.
    /// </remarks>
    public readonly struct KeyboardState
    {
        /// <summary>
        ///     Creates new instance of <see cref="KeyboardState" /> struct initialized as defined by
        ///     <see cref="KeyboardStateBuilder" /> instance.
        /// </summary>
        /// <param name="keyboardStateBuilder">
        ///     <see cref="KeyboardStateBuilder" /> instance that defines state of all keyboard keys.
        /// </param>
        public KeyboardState(KeyboardStateBuilder keyboardStateBuilder)
        {
            Backspace = keyboardStateBuilder.Backspace;
            Tab = keyboardStateBuilder.Tab;
            Enter = keyboardStateBuilder.Enter;
            LeftShift = keyboardStateBuilder.LeftShift;
            RightShift = keyboardStateBuilder.RightShift;
            LeftCtrl = keyboardStateBuilder.LeftCtrl;
            RightCtrl = keyboardStateBuilder.RightCtrl;
            LeftAlt = keyboardStateBuilder.LeftAlt;
            RightAlt = keyboardStateBuilder.RightAlt;
            Pause = keyboardStateBuilder.Pause;
            CapsLock = keyboardStateBuilder.CapsLock;
            Escape = keyboardStateBuilder.Escape;
            Space = keyboardStateBuilder.Space;
            PageUp = keyboardStateBuilder.PageUp;
            PageDown = keyboardStateBuilder.PageDown;
            End = keyboardStateBuilder.End;
            Home = keyboardStateBuilder.Home;
            Left = keyboardStateBuilder.Left;
            Up = keyboardStateBuilder.Up;
            Right = keyboardStateBuilder.Right;
            Down = keyboardStateBuilder.Down;
            Insert = keyboardStateBuilder.Insert;
            Delete = keyboardStateBuilder.Delete;
            D0 = keyboardStateBuilder.D0;
            D1 = keyboardStateBuilder.D1;
            D2 = keyboardStateBuilder.D2;
            D3 = keyboardStateBuilder.D3;
            D4 = keyboardStateBuilder.D4;
            D5 = keyboardStateBuilder.D5;
            D6 = keyboardStateBuilder.D6;
            D7 = keyboardStateBuilder.D7;
            D8 = keyboardStateBuilder.D8;
            D9 = keyboardStateBuilder.D9;
            A = keyboardStateBuilder.A;
            B = keyboardStateBuilder.B;
            C = keyboardStateBuilder.C;
            D = keyboardStateBuilder.D;
            E = keyboardStateBuilder.E;
            F = keyboardStateBuilder.F;
            G = keyboardStateBuilder.G;
            H = keyboardStateBuilder.H;
            I = keyboardStateBuilder.I;
            J = keyboardStateBuilder.J;
            K = keyboardStateBuilder.K;
            L = keyboardStateBuilder.L;
            M = keyboardStateBuilder.M;
            N = keyboardStateBuilder.N;
            O = keyboardStateBuilder.O;
            P = keyboardStateBuilder.P;
            Q = keyboardStateBuilder.Q;
            R = keyboardStateBuilder.R;
            S = keyboardStateBuilder.S;
            T = keyboardStateBuilder.T;
            U = keyboardStateBuilder.U;
            V = keyboardStateBuilder.V;
            W = keyboardStateBuilder.W;
            X = keyboardStateBuilder.X;
            Y = keyboardStateBuilder.Y;
            Z = keyboardStateBuilder.Z;
            NumPad0 = keyboardStateBuilder.NumPad0;
            NumPad1 = keyboardStateBuilder.NumPad1;
            NumPad2 = keyboardStateBuilder.NumPad2;
            NumPad3 = keyboardStateBuilder.NumPad3;
            NumPad4 = keyboardStateBuilder.NumPad4;
            NumPad5 = keyboardStateBuilder.NumPad5;
            NumPad6 = keyboardStateBuilder.NumPad6;
            NumPad7 = keyboardStateBuilder.NumPad7;
            NumPad8 = keyboardStateBuilder.NumPad8;
            NumPad9 = keyboardStateBuilder.NumPad9;
            Multiply = keyboardStateBuilder.Multiply;
            Add = keyboardStateBuilder.Add;
            Subtract = keyboardStateBuilder.Subtract;
            Decimal = keyboardStateBuilder.Decimal;
            Divide = keyboardStateBuilder.Divide;
            F1 = keyboardStateBuilder.F1;
            F2 = keyboardStateBuilder.F2;
            F3 = keyboardStateBuilder.F3;
            F4 = keyboardStateBuilder.F4;
            F5 = keyboardStateBuilder.F5;
            F6 = keyboardStateBuilder.F6;
            F7 = keyboardStateBuilder.F7;
            F8 = keyboardStateBuilder.F8;
            F9 = keyboardStateBuilder.F9;
            F10 = keyboardStateBuilder.F10;
            F11 = keyboardStateBuilder.F11;
            F12 = keyboardStateBuilder.F12;
            NumLock = keyboardStateBuilder.NumLock;
            ScrollLock = keyboardStateBuilder.ScrollLock;
            Semicolon = keyboardStateBuilder.Semicolon;
            EqualsSign = keyboardStateBuilder.EqualsSign;
            Comma = keyboardStateBuilder.Comma;
            Dash = keyboardStateBuilder.Dash;
            Period = keyboardStateBuilder.Period;
            Slash = keyboardStateBuilder.Slash;
            Tilde = keyboardStateBuilder.Tilde;
            OpenBrackets = keyboardStateBuilder.OpenBrackets;
            Backslash = keyboardStateBuilder.Backslash;
            CloseBrackets = keyboardStateBuilder.CloseBrackets;
            Quotes = keyboardStateBuilder.Quotes;
        }

        /// <summary>
        ///     Returns state of single keyboard key.
        /// </summary>
        /// <param name="key">Key whose state is requested.</param>
        /// <returns>True, if key is pressed; otherwise false.</returns>
        public bool this[Key key] => key switch
        {
            Key.Backspace => Backspace,
            Key.Tab => Tab,
            Key.Enter => Enter,
            Key.LeftShift => LeftShift,
            Key.RightShift => RightShift,
            Key.LeftCtrl => LeftCtrl,
            Key.RightCtrl => RightCtrl,
            Key.LeftAlt => LeftAlt,
            Key.RightAlt => RightAlt,
            Key.Pause => Pause,
            Key.CapsLock => CapsLock,
            Key.Escape => Escape,
            Key.Space => Space,
            Key.PageUp => PageUp,
            Key.PageDown => PageDown,
            Key.End => End,
            Key.Home => Home,
            Key.Left => Left,
            Key.Up => Up,
            Key.Right => Right,
            Key.Down => Down,
            Key.Insert => Insert,
            Key.Delete => Delete,
            Key.D0 => D0,
            Key.D1 => D1,
            Key.D2 => D2,
            Key.D3 => D3,
            Key.D4 => D4,
            Key.D5 => D5,
            Key.D6 => D6,
            Key.D7 => D7,
            Key.D8 => D8,
            Key.D9 => D9,
            Key.A => A,
            Key.B => B,
            Key.C => C,
            Key.D => D,
            Key.E => E,
            Key.F => F,
            Key.G => G,
            Key.H => H,
            Key.I => I,
            Key.J => J,
            Key.K => K,
            Key.L => L,
            Key.M => M,
            Key.N => N,
            Key.O => O,
            Key.P => P,
            Key.Q => Q,
            Key.R => R,
            Key.S => S,
            Key.T => T,
            Key.U => U,
            Key.V => V,
            Key.W => W,
            Key.X => X,
            Key.Y => Y,
            Key.Z => Z,
            Key.NumPad0 => NumPad0,
            Key.NumPad1 => NumPad1,
            Key.NumPad2 => NumPad2,
            Key.NumPad3 => NumPad3,
            Key.NumPad4 => NumPad4,
            Key.NumPad5 => NumPad5,
            Key.NumPad6 => NumPad6,
            Key.NumPad7 => NumPad7,
            Key.NumPad8 => NumPad8,
            Key.NumPad9 => NumPad9,
            Key.Multiply => Multiply,
            Key.Add => Add,
            Key.Subtract => Subtract,
            Key.Decimal => Decimal,
            Key.Divide => Divide,
            Key.F1 => F1,
            Key.F2 => F2,
            Key.F3 => F3,
            Key.F4 => F4,
            Key.F5 => F5,
            Key.F6 => F6,
            Key.F7 => F7,
            Key.F8 => F8,
            Key.F9 => F9,
            Key.F10 => F10,
            Key.F11 => F11,
            Key.F12 => F12,
            Key.NumLock => NumLock,
            Key.ScrollLock => ScrollLock,
            Key.Semicolon => Semicolon,
            Key.EqualsSign => EqualsSign,
            Key.Comma => Comma,
            Key.Dash => Dash,
            Key.Period => Period,
            Key.Slash => Slash,
            Key.Tilde => Tilde,
            Key.OpenBrackets => OpenBrackets,
            Key.Backslash => Backslash,
            Key.CloseBrackets => CloseBrackets,
            Key.Quotes => Quotes,
            _ => throw new ArgumentOutOfRangeException(nameof(key), key, null)
        };

        /// <summary>
        ///     State of the Backspace key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Backspace { get; }

        /// <summary>
        ///     State of the Tab key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Tab { get; }

        /// <summary>
        ///     State of the Enter key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Enter { get; }

        /// <summary>
        ///     State of the left Shift key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool LeftShift { get; }

        /// <summary>
        ///     State of the right Shift key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool RightShift { get; }

        /// <summary>
        ///     State of the left CTRL key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool LeftCtrl { get; }

        /// <summary>
        ///     State of the right CTRL key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool RightCtrl { get; }

        /// <summary>
        ///     State of the left ALT key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool LeftAlt { get; }

        /// <summary>
        ///     State of the right ALT key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool RightAlt { get; }

        /// <summary>
        ///     State of the Pause key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Pause { get; }

        /// <summary>
        ///     State of the Caps Lock key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool CapsLock { get; }

        /// <summary>
        ///     State of the ESC key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Escape { get; }

        /// <summary>
        ///     State of the Spacebar key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Space { get; }

        /// <summary>
        ///     State of the Page Up key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool PageUp { get; }

        /// <summary>
        ///     State of the Page Down key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool PageDown { get; }

        /// <summary>
        ///     State of the End key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool End { get; }

        /// <summary>
        ///     State of the Home key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Home { get; }

        /// <summary>
        ///     State of the Left Arrow key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Left { get; }

        /// <summary>
        ///     State of the Up Arrow key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Up { get; }

        /// <summary>
        ///     State of the Right Arrow key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Right { get; }

        /// <summary>
        ///     State of the Down Arrow key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Down { get; }

        /// <summary>
        ///     State of the Insert key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Insert { get; }

        /// <summary>
        ///     State of the Delete key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Delete { get; }

        /// <summary>
        ///     State of the 0 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D0 { get; }

        /// <summary>
        ///     State of the 1 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D1 { get; }

        /// <summary>
        ///     State of the 2 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D2 { get; }

        /// <summary>
        ///     State of the 3 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D3 { get; }

        /// <summary>
        ///     State of the 4 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D4 { get; }

        /// <summary>
        ///     State of the 5 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D5 { get; }

        /// <summary>
        ///     State of the 6 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D6 { get; }

        /// <summary>
        ///     State of the 7 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D7 { get; }

        /// <summary>
        ///     State of the 8 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D8 { get; }

        /// <summary>
        ///     State of the 9 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D9 { get; }

        /// <summary>
        ///     State of the A key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool A { get; }

        /// <summary>
        ///     State of the B key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool B { get; }

        /// <summary>
        ///     State of the C key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool C { get; }

        /// <summary>
        ///     State of the D key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool D { get; }

        /// <summary>
        ///     State of the E key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool E { get; }

        /// <summary>
        ///     State of the F key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F { get; }

        /// <summary>
        ///     State of the G key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool G { get; }

        /// <summary>
        ///     State of the H key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool H { get; }

        /// <summary>
        ///     State of the I key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool I { get; }

        /// <summary>
        ///     State of the J key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool J { get; }

        /// <summary>
        ///     State of the K key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool K { get; }

        /// <summary>
        ///     State of the L key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool L { get; }

        /// <summary>
        ///     State of the M key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool M { get; }

        /// <summary>
        ///     State of the N key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool N { get; }

        /// <summary>
        ///     State of the O key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool O { get; }

        /// <summary>
        ///     State of the P key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool P { get; }

        /// <summary>
        ///     State of the Q key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Q { get; }

        /// <summary>
        ///     State of the R key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool R { get; }

        /// <summary>
        ///     State of the S key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool S { get; }

        /// <summary>
        ///     State of the T key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool T { get; }

        /// <summary>
        ///     State of the U key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool U { get; }

        /// <summary>
        ///     State of the V key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool V { get; }

        /// <summary>
        ///     State of the W key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool W { get; }

        /// <summary>
        ///     State of the X key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool X { get; }

        /// <summary>
        ///     State of the Y key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Y { get; }

        /// <summary>
        ///     State of the Z key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Z { get; }

        /// <summary>
        ///     State of the 0 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad0 { get; }

        /// <summary>
        ///     State of the 1 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad1 { get; }

        /// <summary>
        ///     State of the 2 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad2 { get; }

        /// <summary>
        ///     State of the 3 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad3 { get; }

        /// <summary>
        ///     State of the 4 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad4 { get; }

        /// <summary>
        ///     State of the 5 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad5 { get; }

        /// <summary>
        ///     State of the 6 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad6 { get; }

        /// <summary>
        ///     State of the 7 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad7 { get; }

        /// <summary>
        ///     State of the 8 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad8 { get; }

        /// <summary>
        ///     State of the 9 key on the numeric keypad. <c>true</c> indicates pressed state, while <c>false</c> indicates
        ///     released state.
        /// </summary>
        public bool NumPad9 { get; }

        /// <summary>
        ///     State of the Multiply key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Multiply { get; }

        /// <summary>
        ///     State of the Add key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Add { get; }

        /// <summary>
        ///     State of the Subtract key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Subtract { get; }

        /// <summary>
        ///     State of the Decimal key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Decimal { get; }

        /// <summary>
        ///     State of the Divide key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Divide { get; }

        /// <summary>
        ///     State of the F1 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F1 { get; }

        /// <summary>
        ///     State of the F2 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F2 { get; }

        /// <summary>
        ///     State of the F3 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F3 { get; }

        /// <summary>
        ///     State of the F4 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F4 { get; }

        /// <summary>
        ///     State of the F5 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F5 { get; }

        /// <summary>
        ///     State of the F6 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F6 { get; }

        /// <summary>
        ///     State of the F7 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F7 { get; }

        /// <summary>
        ///     State of the F8 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F8 { get; }

        /// <summary>
        ///     State of the F9 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F9 { get; }

        /// <summary>
        ///     State of the F10 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F10 { get; }

        /// <summary>
        ///     State of the F11 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F11 { get; }

        /// <summary>
        ///     State of the F12 key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool F12 { get; }

        /// <summary>
        ///     State of the Num Lock key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool NumLock { get; }

        /// <summary>
        ///     State of the Scroll Lock key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool ScrollLock { get; }

        /// <summary>
        ///     State of the Semicolon key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Semicolon { get; }

        /// <summary>
        ///     State of the Equals Sign key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool EqualsSign { get; }

        /// <summary>
        ///     State of the Comma key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Comma { get; }

        /// <summary>
        ///     State of the Dash key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Dash { get; }

        /// <summary>
        ///     State of the Period key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Period { get; }

        /// <summary>
        ///     State of the Slash key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Slash { get; }

        /// <summary>
        ///     State of the Tilde key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Tilde { get; }

        /// <summary>
        ///     State of the Open Brackets key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool OpenBrackets { get; }

        /// <summary>
        ///     State of the Backslash key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Backslash { get; }

        /// <summary>
        ///     State of the Close Brackets key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool CloseBrackets { get; }

        /// <summary>
        ///     State of the Quotes key. <c>true</c> indicates pressed state, while <c>false</c> indicates released state.
        /// </summary>
        public bool Quotes { get; }
    }
}