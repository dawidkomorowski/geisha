using System;
using System.Linq;
using Geisha.Engine.Core.Math;
using Geisha.Engine.Core.SceneModel;
using Geisha.Engine.Input;
using Geisha.Engine.Input.Backend;
using Geisha.TestUtils;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.Extensions;
using NUnit.Framework;

namespace Geisha.Engine.UnitTests.Input;

[TestFixture]
public class InputSystemTests
{
    private IInputBackend _inputBackend = null!;
    private InputSystem _inputSystem = null!;
    private InputScene _inputScene = null!;

    [SetUp]
    public void SetUp()
    {
        _inputBackend = Substitute.For<IInputBackend>();
        _inputBackend.GetKeyboardState().ThrowsForAnyArgs(
            new InvalidOperationException("GetKeyboardState() not configured. Use: _inputBackend.Configure().GetKeyboardState().Returns(keyboardState);")
        );
        _inputBackend.GetMouseState().ThrowsForAnyArgs(
            new InvalidOperationException("GetMouseState() not configured. Use: _inputBackend.Configure().GetMouseState().Returns(mouseState);")
        );
        _inputBackend.GetGamepadState(Arg.Any<GamepadIndex>()).ThrowsForAnyArgs(
            new InvalidOperationException(
                "GetGamepadState() not configured. Use: _inputBackend.Configure().GetGamepadState(gamepadIndex).Returns(gamepadState);")
        );

        _inputSystem = new InputSystem(_inputBackend);
        _inputScene = new InputScene(_inputSystem);
    }

    private void MockEmptyKeyboardStateOnly()
    {
        _inputBackend.Configure().GetKeyboardState().Returns(new KeyboardState());
    }

    private void MockEmptyMouseStateOnly()
    {
        _inputBackend.Configure().GetMouseState().Returns(new MouseState());
    }

    private void MockEmptyGamepadStateOnly()
    {
        _inputBackend.Configure().GetGamepadState(GamepadIndex.One)
            .Returns(new GamepadState { Index = GamepadIndex.One });
        _inputBackend.Configure().GetGamepadState(GamepadIndex.Two)
            .Returns(new GamepadState { Index = GamepadIndex.Two });
        _inputBackend.Configure().GetGamepadState(GamepadIndex.Three)
            .Returns(new GamepadState { Index = GamepadIndex.Three });
        _inputBackend.Configure().GetGamepadState(GamepadIndex.Four)
            .Returns(new GamepadState { Index = GamepadIndex.Four });
    }

    private void MockEmptyInputState()
    {
        MockEmptyKeyboardStateOnly();
        MockEmptyMouseStateOnly();
        MockEmptyGamepadStateOnly();
    }

    private void MockKeyboardState(KeyboardState keyboardState)
    {
        MockEmptyInputState();
        _inputBackend.Configure().GetKeyboardState().Returns(keyboardState);
    }

    private void MockMouseState(MouseState mouseState)
    {
        MockEmptyInputState();
        _inputBackend.Configure().GetMouseState().Returns(mouseState);
    }

    private void MockGamepadState(GamepadIndex gamepadIndex, GamepadState gamepadState)
    {
        MockEmptyInputState();
        _inputBackend.Configure().GetGamepadState(gamepadIndex).Returns(gamepadState);
    }

    private void MockInput(HardwareInput hardwareInput)
    {
        _inputBackend.Configure().GetKeyboardState().Returns(hardwareInput.KeyboardState);
        _inputBackend.Configure().GetMouseState().Returns(hardwareInput.MouseState);
        _inputBackend.Configure().GetGamepadState(GamepadIndex.One).Returns(hardwareInput.Gamepad1);
        _inputBackend.Configure().GetGamepadState(GamepadIndex.Two).Returns(hardwareInput.Gamepad2);
        _inputBackend.Configure().GetGamepadState(GamepadIndex.Three).Returns(hardwareInput.Gamepad3);
        _inputBackend.Configure().GetGamepadState(GamepadIndex.Four).Returns(hardwareInput.Gamepad4);
    }

    [Test]
    public void UseDefaultDeadZones_ShouldUpdateInputBackend()
    {
        // Arrange
        _inputBackend.UseDefaultDeadZones = true;

        // Act & Assert 1
        Assert.That(_inputSystem.UseDefaultDeadZones, Is.True);

        // Act 2
        _inputSystem.UseDefaultDeadZones = false;

        // Assert 2
        Assert.That(_inputBackend.UseDefaultDeadZones, Is.False);
    }

    [Test]
    public void GetHardwareInput_ShouldReturnInputSnapshot()
    {
        // Arrange
        var hardwareInput1 = new HardwareInput { KeyboardState = new KeyboardStateBuilder { Enter = true }.Build() };
        var hardwareInput2 = new HardwareInput { KeyboardState = new KeyboardStateBuilder { Space = true }.Build() };

        MockInput(hardwareInput1);

        // Act
        var actual1 = _inputSystem.GetHardwareInput();
        _inputSystem.ProcessInput();
        var actual2 = _inputSystem.GetHardwareInput();
        MockInput(hardwareInput2);
        var actual3 = _inputSystem.GetHardwareInput();

        // Assert
        Assert.That(actual1, Is.EqualTo(HardwareInput.Empty));
        Assert.That(actual2.KeyboardState.Enter, Is.True);
        Assert.That(actual2.KeyboardState.Space, Is.False);
        Assert.That(actual3.KeyboardState.Enter, Is.True);
        Assert.That(actual3.KeyboardState.Space, Is.False);
    }

    #region Common test cases

    [TestCase(false, false, 0)]
    [TestCase(false, true, 1)]
    [TestCase(true, true, 0)]
    [TestCase(true, false, 0)]
    public void ProcessInput_ShouldCallActionBindingsCorrectNumberOfTimes_WhenExecutedTwice(bool first, bool second,
        int expectedCount)
    {
        // Arrange
        _inputScene.AddInputWithKeyboardActionMapping(out var inputComponent, out var moveRight, out _, out _);

        var keyboardState1 = new KeyboardStateBuilder
        {
            Up = false,
            Down = false,
            Right = first,
            Left = false,
            Space = false
        }.Build();

        var keyboardState2 = new KeyboardStateBuilder
        {
            Up = false,
            Down = false,
            Right = second,
            Left = false,
            Space = false
        }.Build();

        var callCounter = 0;
        inputComponent.BindAction(moveRight.ActionName, () => { callCounter++; });

        // Act
        // Initialize action states based on hardware input
        MockKeyboardState(keyboardState1);
        _inputSystem.ProcessInput();

        MockKeyboardState(keyboardState2);
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(callCounter, Is.EqualTo(expectedCount));
    }


    [Test]
    public void ProcessInput_ShouldCallAxisBindingsEachTimeRegardlessHardwareInput()
    {
        // Arrange
        _inputScene.AddInputWithKeyboardAxisMapping(out var inputComponent, out var moveUp, out _);

        var callCounter = 0;
        inputComponent.BindAxis(moveUp.AxisName, _ => { callCounter++; });

        var allFalseKeyboardState = new KeyboardStateBuilder
        {
            Up = false,
            Down = false,
            Right = false,
            Left = false,
            Space = false
        }.Build();

        var allTrueKeyboardState = new KeyboardStateBuilder
        {
            Up = true,
            Down = true,
            Right = true,
            Left = true,
            Space = true
        }.Build();

        // Act
        for (var i = 0; i < 10; i++)
        {
            MockKeyboardState(allFalseKeyboardState);
            _inputSystem.ProcessInput();

            MockKeyboardState(allTrueKeyboardState);
            _inputSystem.ProcessInput();

            MockKeyboardState(allTrueKeyboardState);
            _inputSystem.ProcessInput();

            MockKeyboardState(allFalseKeyboardState);
            _inputSystem.ProcessInput();
        }

        // Assert
        Assert.That(callCounter, Is.EqualTo(40));
    }

    [Test]
    public void ProcessInput_ShouldReadInputDeviceStatesIntoHardwareInputSnapshot()
    {
        // Arrange
        var inputComponent = _inputScene.AddInput();

        MockInput(new HardwareInput
        {
            KeyboardState = new KeyboardStateBuilder { Up = true }.Build(),
            MouseState = new MouseStateBuilder { Position = new Vector2(12, 34) }.Build(),
            Gamepad1 = new GamepadState { Index = GamepadIndex.One, LeftStick = new Vector2(1, 2) },
            Gamepad2 = new GamepadState { Index = GamepadIndex.Two, LeftStick = new Vector2(3, 4) },
            Gamepad3 = new GamepadState { Index = GamepadIndex.Three, LeftStick = new Vector2(5, 6) },
            Gamepad4 = new GamepadState { Index = GamepadIndex.Four, LeftStick = new Vector2(7, 8) }
        });

        // Act
        _inputSystem.ProcessInput();

        // Assert
        var hardwareInput = inputComponent.HardwareInput;
        Assert.That(hardwareInput.KeyboardState.Up, Is.True);
        Assert.That(hardwareInput.MouseState.Position, Is.EqualTo(new Vector2(12, 34)));
        Assert.That(hardwareInput.Gamepad1.Index, Is.EqualTo(GamepadIndex.One));
        Assert.That(hardwareInput.Gamepad1.LeftStick, Is.EqualTo(new Vector2(1, 2)));
        Assert.That(hardwareInput.Gamepad2.Index, Is.EqualTo(GamepadIndex.Two));
        Assert.That(hardwareInput.Gamepad2.LeftStick, Is.EqualTo(new Vector2(3, 4)));
        Assert.That(hardwareInput.Gamepad3.Index, Is.EqualTo(GamepadIndex.Three));
        Assert.That(hardwareInput.Gamepad3.LeftStick, Is.EqualTo(new Vector2(5, 6)));
        Assert.That(hardwareInput.Gamepad4.Index, Is.EqualTo(GamepadIndex.Four));
        Assert.That(hardwareInput.Gamepad4.LeftStick, Is.EqualTo(new Vector2(7, 8)));
    }

    [Test]
    public void ProcessInput_ShouldSetHardwareInputOnAllInputComponents()
    {
        // Arrange
        var inputComponentOfEntity1 = _inputScene.AddInput();
        var inputComponentOfEntity2 = _inputScene.AddInput();
        var inputComponentOfEntity3 = _inputScene.AddInput();

        var keyboardState = new KeyboardStateBuilder { Up = true }.Build();
        MockKeyboardState(keyboardState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponentOfEntity1.HardwareInput.KeyboardState.Up, Is.True);
        Assert.That(inputComponentOfEntity2.HardwareInput.KeyboardState.Up, Is.True);
        Assert.That(inputComponentOfEntity3.HardwareInput.KeyboardState.Up, Is.True);
    }

    [Test]
    public void ProcessInput_ShouldNotSetHardwareInputOnRemovedInputComponents()
    {
        // Arrange
        var inputComponentOfEntity1 = _inputScene.AddInput();
        var inputComponentOfEntity2 = _inputScene.AddInput();
        var inputComponentOfEntity3 = _inputScene.AddInput();

        var keyboardState = new KeyboardStateBuilder { Up = true }.Build();
        MockKeyboardState(keyboardState);

        inputComponentOfEntity1.Entity.RemoveComponent(inputComponentOfEntity1);
        inputComponentOfEntity3.Entity.RemoveComponent(inputComponentOfEntity3);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponentOfEntity1.HardwareInput, Is.EqualTo(HardwareInput.Empty));
        Assert.That(inputComponentOfEntity2.HardwareInput.KeyboardState.Up, Is.True);
        Assert.That(inputComponentOfEntity3.HardwareInput, Is.EqualTo(HardwareInput.Empty));
    }

    [Test]
    public void ProcessInput_ShouldNotSetHardwareInputOnDisabledInputComponents()
    {
        // Arrange
        var inputComponentOfEntity1 = _inputScene.AddInput();
        var inputComponentOfEntity2 = _inputScene.AddInput();
        var inputComponentOfEntity3 = _inputScene.AddInput();

        var keyboardState = new KeyboardStateBuilder { Up = true }.Build();
        MockKeyboardState(keyboardState);

        inputComponentOfEntity1.Enabled = false;
        inputComponentOfEntity3.Enabled = false;

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponentOfEntity1.HardwareInput, Is.EqualTo(HardwareInput.Empty));
        Assert.That(inputComponentOfEntity2.HardwareInput.KeyboardState.Up, Is.True);
        Assert.That(inputComponentOfEntity3.HardwareInput, Is.EqualTo(HardwareInput.Empty));
    }

    [Test]
    public void ProcessInput_ShouldNotCallActionBindings_WhenInputComponentIsDisabled()
    {
        // Arrange
        _inputScene.AddInputWithKeyboardActionMapping(out var inputComponent, out var moveRight, out _, out _);

        var keyboardState1 = new KeyboardStateBuilder
        {
            Up = false,
            Down = false,
            Right = false,
            Left = false,
            Space = false
        }.Build();

        var keyboardState2 = new KeyboardStateBuilder
        {
            Up = false,
            Down = false,
            Right = true,
            Left = false,
            Space = false
        }.Build();

        var callCounter = 0;
        inputComponent.BindAction(moveRight.ActionName, () => { callCounter++; });
        inputComponent.Enabled = false;

        // Act
        // Initialize action states based on hardware input
        MockKeyboardState(keyboardState1);
        _inputSystem.ProcessInput();

        MockKeyboardState(keyboardState2);
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(callCounter, Is.EqualTo(0));
    }

    [Test]
    public void ProcessInput_ShouldNotCallAxisBindings_WhenInputComponentIsDisabled()
    {
        // Arrange
        _inputScene.AddInputWithKeyboardAxisMapping(out var inputComponent, out var moveUp, out _);

        var callCounter = 0;
        inputComponent.BindAxis(moveUp.AxisName, _ => { callCounter++; });
        inputComponent.Enabled = false;

        var allFalseKeyboardState = new KeyboardStateBuilder
        {
            Up = false,
            Down = false,
            Right = false,
            Left = false,
            Space = false
        }.Build();

        var allTrueKeyboardState = new KeyboardStateBuilder
        {
            Up = true,
            Down = true,
            Right = true,
            Left = true,
            Space = true
        }.Build();

        // Act
        MockKeyboardState(allFalseKeyboardState);
        _inputSystem.ProcessInput();

        MockKeyboardState(allTrueKeyboardState);
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(callCounter, Is.EqualTo(0));
    }

    #endregion

    #region Keyboard test cases

    [TestCase(false, false, false, false, false, false, false)]
    [TestCase(true, true, true, true, true, true, true)]
    [TestCase(true, false, true, false, true, false, true)]
    [TestCase(false, true, false, true, false, true, true)]
    public void ProcessInput_Keyboard_ShouldSetActionStatesAccordingToKeyboardStateAndInputMapping(bool right, bool left, bool up,
        bool space, bool expectedRight, bool expectedLeft, bool expectedJump)
    {
        // Arrange
        _inputScene.AddInputWithKeyboardActionMapping(out var inputComponent, out var moveRight, out var moveLeft, out var jump);

        var keyboardState = new KeyboardStateBuilder
        {
            Right = right,
            Left = left,
            Up = up,
            Space = space
        }.Build();
        MockKeyboardState(keyboardState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponent.GetActionState(moveRight.ActionName), Is.EqualTo(expectedRight));
        Assert.That(inputComponent.GetActionState(moveLeft.ActionName), Is.EqualTo(expectedLeft));
        Assert.That(inputComponent.GetActionState(jump.ActionName), Is.EqualTo(expectedJump));
    }

    [TestCase(false, false, false, false, false, 0, 0)]
    [TestCase(true, true, true, true, false, 0, 0)]
    [TestCase(true, false, true, false, false, 1, 1)]
    [TestCase(false, true, false, true, false, -1, -1)]
    [TestCase(false, false, false, false, true, 5, 0)]
    [TestCase(true, false, false, false, true, 6, 0)]
    public void ProcessInput_Keyboard_ShouldSetAxisStatesAccordingToKeyboardStateAndInputMapping(bool up, bool down, bool right,
        bool left, bool space, double expectedUp, double expectedRight)
    {
        // Arrange
        _inputScene.AddInputWithKeyboardAxisMapping(out var inputComponent, out var moveUp, out var moveRight);

        var keyboardState = new KeyboardStateBuilder
        {
            Up = up,
            Down = down,
            Right = right,
            Left = left,
            Space = space
        }.Build();
        MockKeyboardState(keyboardState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponent.GetAxisState(moveUp.AxisName), Is.EqualTo(expectedUp));
        Assert.That(inputComponent.GetAxisState(moveRight.AxisName), Is.EqualTo(expectedRight));
    }

    [TestCase(false, false, false, false, 0, 0, 0)]
    [TestCase(true, true, true, true, 1, 1, 1)]
    [TestCase(true, false, true, false, 1, 0, 1)]
    [TestCase(false, true, false, true, 0, 1, 1)]
    public void ProcessInput_Keyboard_ShouldCallActionBindingsAccordingToKeyboardStateAndInputMapping(bool right, bool left,
        bool up, bool space, int expectedRightCount, int expectedLeftCount, int expectedJumpCount)
    {
        // Arrange
        _inputScene.AddInputWithKeyboardActionMapping(out var inputComponent, out var moveRight, out var moveLeft, out var jump);

        var moveRightCallCounter = 0;
        var moveLeftCallCounter = 0;
        var jumpCallCounter = 0;

        inputComponent.BindAction(moveRight.ActionName, () => { moveRightCallCounter++; });
        inputComponent.BindAction(moveLeft.ActionName, () => { moveLeftCallCounter++; });
        inputComponent.BindAction(jump.ActionName, () => { jumpCallCounter++; });

        // Initialize action states based on keyboard input
        var initialKeyboardState = new KeyboardStateBuilder
        {
            Right = false,
            Left = false,
            Up = false,
            Space = false
        }.Build();
        MockKeyboardState(initialKeyboardState);
        _inputSystem.ProcessInput();

        var keyboardState = new KeyboardStateBuilder
        {
            Right = right,
            Left = left,
            Up = up,
            Space = space
        }.Build();
        MockKeyboardState(keyboardState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(moveRightCallCounter, Is.EqualTo(expectedRightCount));
        Assert.That(moveLeftCallCounter, Is.EqualTo(expectedLeftCount));
        Assert.That(jumpCallCounter, Is.EqualTo(expectedJumpCount));
    }

    [TestCase(false, false, false, false, false, 0, 0)]
    [TestCase(true, true, true, true, false, 0, 0)]
    [TestCase(true, false, true, false, false, 1, 1)]
    [TestCase(false, true, false, true, false, -1, -1)]
    [TestCase(false, false, false, false, true, 5, 0)]
    [TestCase(true, false, false, false, true, 6, 0)]
    public void ProcessInput_Keyboard_ShouldCallAxisBindingsAccordingToKeyboardStateAndInputMapping(bool up, bool down, bool right,
        bool left, bool space, double expectedUp, double expectedRight)
    {
        // Arrange
        _inputScene.AddInputWithKeyboardAxisMapping(out var inputComponent, out var moveUp, out var moveRight);

        var moveUpCallCounter = 0;
        var moveRightCallCounter = 0;

        var moveUpState = 0.0;
        var moveRightState = 0.0;

        inputComponent.BindAxis(moveUp.AxisName, value =>
        {
            moveUpCallCounter++;
            moveUpState = value;
        });
        inputComponent.BindAxis(moveRight.AxisName, value =>
        {
            moveRightCallCounter++;
            moveRightState = value;
        });

        var keyboardState = new KeyboardStateBuilder
        {
            Up = up,
            Down = down,
            Right = right,
            Left = left,
            Space = space
        }.Build();
        MockKeyboardState(keyboardState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(moveUpCallCounter, Is.EqualTo(1));
        Assert.That(moveRightCallCounter, Is.EqualTo(1));

        Assert.That(moveUpState, Is.EqualTo(expectedUp));
        Assert.That(moveRightState, Is.EqualTo(expectedRight));
    }

    #endregion

    #region Mouse test cases

    [TestCase(false, false, false, false, false,
        false, false, false, false)]
    [TestCase(true, true, true, true, true,
        true, true, true, true)]
    [TestCase(true, false, true, false, true,
        true, false, true, true)]
    [TestCase(false, true, false, true, false,
        false, true, false, true)]
    public void ProcessInput_Mouse_ShouldSetActionStatesAccordingToMouseStateAndInputMapping(bool left, bool middle, bool right,
        bool x1, bool x2, bool expectedFire, bool expectedZoom, bool expectedAltFire, bool expectedMelee)
    {
        // Arrange
        _inputScene.AddInputWithMouseActionMapping(out var inputComponent, out var fire, out var zoom, out var altFire, out var melee);

        var mouseState = new MouseStateBuilder
        {
            LeftButton = left,
            MiddleButton = middle,
            RightButton = right,
            XButton1 = x1,
            XButton2 = x2
        }.Build();
        MockMouseState(mouseState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponent.GetActionState(fire.ActionName), Is.EqualTo(expectedFire));
        Assert.That(inputComponent.GetActionState(zoom.ActionName), Is.EqualTo(expectedZoom));
        Assert.That(inputComponent.GetActionState(altFire.ActionName), Is.EqualTo(expectedAltFire));
        Assert.That(inputComponent.GetActionState(melee.ActionName), Is.EqualTo(expectedMelee));
    }

    [TestCase(0, 0, 0, 0)]
    [TestCase(5, 7, 5, -7)]
    [TestCase(-5, -7, -5, 7)]
    public void ProcessInput_Mouse_ShouldSetAxisStatesAccordingToMouseStateAndInputMapping(int xPos, int yPos, double expectedLookRight,
        double expectedLookUp)
    {
        // Arrange
        _inputScene.AddInputWithMouseAxisMapping(out var inputComponent, out var lookRight, out var lookUp);

        var mouseState = new MouseStateBuilder { PositionDelta = new Vector2(xPos, yPos) }.Build();
        MockMouseState(mouseState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponent.GetAxisState(lookRight.AxisName), Is.EqualTo(expectedLookRight));
        Assert.That(inputComponent.GetAxisState(lookUp.AxisName), Is.EqualTo(expectedLookUp));
    }

    [TestCase(false, false, false, false, false,
        0, 0, 0, 0)]
    [TestCase(true, true, true, true, true,
        1, 1, 1, 1)]
    [TestCase(true, false, true, false, true,
        1, 0, 1, 1)]
    [TestCase(false, true, false, true, false,
        0, 1, 0, 1)]
    public void ProcessInput_Mouse_ShouldCallActionBindingsAccordingToMouseStateAndInputMapping(bool left, bool middle, bool right,
        bool x1, bool x2, int expectedFireCount, int expectedZoomCount, int expectedAltFireCount, int expectedMeleeCount)
    {
        // Arrange
        _inputScene.AddInputWithMouseActionMapping(out var inputComponent, out var fire, out var zoom, out var altFire, out var melee);

        var fireCallCounter = 0;
        var zoomCallCounter = 0;
        var altFireCallCounter = 0;
        var meleeCallCounter = 0;

        inputComponent.BindAction(fire.ActionName, () => { fireCallCounter++; });
        inputComponent.BindAction(zoom.ActionName, () => { zoomCallCounter++; });
        inputComponent.BindAction(altFire.ActionName, () => { altFireCallCounter++; });
        inputComponent.BindAction(melee.ActionName, () => { meleeCallCounter++; });

        // Initialize action states based on mouse input
        var initialMouseState = new MouseStateBuilder
        {
            LeftButton = false,
            MiddleButton = false,
            RightButton = false,
            XButton1 = false,
            XButton2 = false
        }.Build();
        MockMouseState(initialMouseState);
        _inputSystem.ProcessInput();

        var mouseState = new MouseStateBuilder
        {
            LeftButton = left,
            MiddleButton = middle,
            RightButton = right,
            XButton1 = x1,
            XButton2 = x2
        }.Build();
        MockMouseState(mouseState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(fireCallCounter, Is.EqualTo(expectedFireCount));
        Assert.That(zoomCallCounter, Is.EqualTo(expectedZoomCount));
        Assert.That(altFireCallCounter, Is.EqualTo(expectedAltFireCount));
        Assert.That(meleeCallCounter, Is.EqualTo(expectedMeleeCount));
    }

    [TestCase(0, 0, 0, 0)]
    [TestCase(5, 7, 5, -7)]
    [TestCase(-5, -7, -5, 7)]
    public void ProcessInput_Mouse_ShouldCallAxisBindingsAccordingToMouseStateAndInputMapping(int xPos, int yPos, double expectedLookRight,
        double expectedLookUp)
    {
        // Arrange
        _inputScene.AddInputWithMouseAxisMapping(out var inputComponent, out var lookRight, out var lookUp);

        var lookRightCallCounter = 0;
        var lookUpCallCounter = 0;

        var lookRightState = 0.0;
        var lookUpState = 0.0;

        inputComponent.BindAxis(lookRight.AxisName, value =>
        {
            lookRightCallCounter++;
            lookRightState = value;
        });
        inputComponent.BindAxis(lookUp.AxisName, value =>
        {
            lookUpCallCounter++;
            lookUpState = value;
        });

        var mouseState = new MouseStateBuilder { PositionDelta = new Vector2(xPos, yPos) }.Build();
        MockMouseState(mouseState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(lookRightCallCounter, Is.EqualTo(1));
        Assert.That(lookUpCallCounter, Is.EqualTo(1));

        Assert.That(lookRightState, Is.EqualTo(expectedLookRight));
        Assert.That(lookUpState, Is.EqualTo(expectedLookUp));
    }

    #endregion

    #region Gamepad test cases

    [TestCase(GamepadIndex.One)]
    [TestCase(GamepadIndex.Two)]
    [TestCase(GamepadIndex.Three)]
    [TestCase(GamepadIndex.Four)]
    public void GetGamepadState_ShouldReturnSnapshotOfGamepadState(GamepadIndex gamepadIndex)
    {
        // Arrange
        var gamepadState1 = new GamepadState { PacketNumber = 123 };
        var gamepadState2 = new GamepadState { PacketNumber = 456 };

        MockGamepadState(gamepadIndex, gamepadState1);

        // Act
        _inputSystem.ProcessInput();
        var actual1 = _inputSystem.GetGamepadState(gamepadIndex);
        MockGamepadState(gamepadIndex, gamepadState2);
        var actual2 = _inputSystem.GetGamepadState(gamepadIndex);

        // Assert
        Assert.That(actual1, Is.EqualTo(gamepadState1));
        Assert.That(actual2, Is.EqualTo(gamepadState1));
    }

    [Test]
    public void SetGamepadVibration_ShouldSetGamepadVibrationOnInputBackend()
    {
        // Arrange
        var vibration = new GamepadVibration
        {
            LeftMotorSpeed = 12.34,
            RightMotorSpeed = 56.78
        };

        // Act
        _inputSystem.SetGamepadVibration(GamepadIndex.One, vibration);

        // Assert
        _inputBackend.Received(1).SetGamepadVibration(GamepadIndex.One, vibration);
    }

    [TestCase(false, false, false, false, false, false, false)]
    [TestCase(true, true, true, true, true, true, true)]
    [TestCase(true, false, true, false, true, false, true)]
    [TestCase(false, true, false, true, false, true, true)]
    public void ProcessInput_Gamepad_ShouldSetActionStatesAccordingToGamepadButtonStateAndInputMapping(bool dPadRight, bool dPadLeft, bool dPadUp,
        bool buttonFaceBottom, bool expectedRight, bool expectedLeft, bool expectedJump)
    {
        // Arrange
        _inputScene.AddInputWithGamepadButtonActionMapping(out var inputComponent, out var moveRight, out var moveLeft, out var jump);

        var buttons = GamepadButtons.None;
        buttons |= dPadRight ? GamepadButtons.DPadRight : GamepadButtons.None;
        buttons |= dPadLeft ? GamepadButtons.DPadLeft : GamepadButtons.None;
        buttons |= dPadUp ? GamepadButtons.DPadUp : GamepadButtons.None;
        buttons |= buttonFaceBottom ? GamepadButtons.FaceBottom : GamepadButtons.None;

        var gamepadState = new GamepadState
        {
            Index = GamepadIndex.One,
            Buttons = buttons
        };

        MockGamepadState(GamepadIndex.One, gamepadState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponent.GetActionState(moveRight.ActionName), Is.EqualTo(expectedRight));
        Assert.That(inputComponent.GetActionState(moveLeft.ActionName), Is.EqualTo(expectedLeft));
        Assert.That(inputComponent.GetActionState(jump.ActionName), Is.EqualTo(expectedJump));
    }

    [TestCase(0, 0, 0, false, false, false)]
    [TestCase(0.49, 0.49, 0.49, false, false, false)]
    [TestCase(-0.49, -0.49, 0, false, false, false)]
    [TestCase(0.5, 0, 0, true, false, false)]
    [TestCase(1, 0, 0, true, false, false)]
    [TestCase(-0.5, 0, 0, false, true, false)]
    [TestCase(-1, 0, 0, false, true, false)]
    [TestCase(0, 0.5, 0, false, false, true)]
    [TestCase(0, 1, 0, false, false, true)]
    [TestCase(0, 0, 0.5, false, false, true)]
    [TestCase(0, 0, 1, false, false, true)]
    [TestCase(1, 0, 1, true, false, true)]
    [TestCase(0.5, 0.5, 0, true, false, true)]
    public void ProcessInput_Gamepad_ShouldSetActionStatesAccordingToGamepadAxisStateAndInputMapping(double xPos, double yPos, double trigger,
        bool expectedRight, bool expectedLeft, bool expectedJump)
    {
        // Arrange
        _inputScene.AddInputWithGamepadAxisActionMapping(out var inputComponent, out var moveRight, out var moveLeft, out var jump);

        var gamepadState = new GamepadState
        {
            Index = GamepadIndex.One,
            LeftStick = new Vector2(xPos, yPos),
            RightTrigger = trigger
        };

        MockGamepadState(GamepadIndex.One, gamepadState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponent.GetActionState(moveRight.ActionName), Is.EqualTo(expectedRight));
        Assert.That(inputComponent.GetActionState(moveLeft.ActionName), Is.EqualTo(expectedLeft));
        Assert.That(inputComponent.GetActionState(jump.ActionName), Is.EqualTo(expectedJump));
    }


    [TestCase(0, 0, 0, 0)]
    [TestCase(0.5, 0.7, 0.5, 0.7)]
    [TestCase(-0.5, -0.7, -0.5, -0.7)]
    public void ProcessInput_Gamepad_ShouldSetAxisStatesAccordingToGamepadAxisStateAndInputMapping(double xPos, double yPos, double expectedLookRight,
        double expectedLookUp)
    {
        // Arrange
        _inputScene.AddInputWithGamepadAxisAxisMapping(out var inputComponent, out var lookRight, out var lookUp);

        var gamepadState = new GamepadState
        {
            Index = GamepadIndex.One,
            RightStick = new Vector2(xPos, yPos)
        };

        MockGamepadState(GamepadIndex.One, gamepadState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(inputComponent.GetAxisState(lookRight.AxisName), Is.EqualTo(expectedLookRight));
        Assert.That(inputComponent.GetAxisState(lookUp.AxisName), Is.EqualTo(expectedLookUp));
    }

    [TestCase(false, false, false, false, 0, 0, 0)]
    [TestCase(true, true, true, true, 1, 1, 1)]
    [TestCase(true, false, true, false, 1, 0, 1)]
    [TestCase(false, true, false, true, 0, 1, 1)]
    public void ProcessInput_Gamepad_ShouldCallActionBindingsAccordingToGamepadStateAndInputMapping(bool dPadRight, bool dPadLeft,
        bool dPadUp, bool buttonFaceBottom, int expectedRightCount, int expectedLeftCount, int expectedJumpCount)
    {
        // Arrange
        _inputScene.AddInputWithGamepadButtonActionMapping(out var inputComponent, out var moveRight, out var moveLeft, out var jump);

        var moveRightCallCounter = 0;
        var moveLeftCallCounter = 0;
        var jumpCallCounter = 0;

        inputComponent.BindAction(moveRight.ActionName, () => { moveRightCallCounter++; });
        inputComponent.BindAction(moveLeft.ActionName, () => { moveLeftCallCounter++; });
        inputComponent.BindAction(jump.ActionName, () => { jumpCallCounter++; });

        // Initialize action states based on gamepad state
        MockGamepadState(GamepadIndex.One, new GamepadState());
        _inputSystem.ProcessInput();

        var buttons = GamepadButtons.None;
        buttons |= dPadRight ? GamepadButtons.DPadRight : GamepadButtons.None;
        buttons |= dPadLeft ? GamepadButtons.DPadLeft : GamepadButtons.None;
        buttons |= dPadUp ? GamepadButtons.DPadUp : GamepadButtons.None;
        buttons |= buttonFaceBottom ? GamepadButtons.FaceBottom : GamepadButtons.None;

        var gamepadState = new GamepadState
        {
            Index = GamepadIndex.One,
            Buttons = buttons
        };

        MockGamepadState(GamepadIndex.One, gamepadState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(moveRightCallCounter, Is.EqualTo(expectedRightCount));
        Assert.That(moveLeftCallCounter, Is.EqualTo(expectedLeftCount));
        Assert.That(jumpCallCounter, Is.EqualTo(expectedJumpCount));
    }

    [TestCase(0, 0, 0, 0)]
    [TestCase(0.5, 0.7, 0.5, 0.7)]
    [TestCase(-0.5, -0.7, -0.5, -0.7)]
    public void ProcessInput_Gamepad_ShouldCallAxisBindingsAccordingToGamepadStateAndInputMapping(double xPos, double yPos, double expectedLookRight,
        double expectedLookUp)
    {
        // Arrange
        _inputScene.AddInputWithGamepadAxisAxisMapping(out var inputComponent, out var lookRight, out var lookUp);

        var lookRightCallCounter = 0;
        var lookUpCallCounter = 0;

        var lookRightState = 0.0;
        var lookUpState = 0.0;

        inputComponent.BindAxis(lookRight.AxisName, value =>
        {
            lookRightCallCounter++;
            lookRightState = value;
        });
        inputComponent.BindAxis(lookUp.AxisName, value =>
        {
            lookUpCallCounter++;
            lookUpState = value;
        });

        var gamepadState = new GamepadState
        {
            Index = GamepadIndex.One,
            RightStick = new Vector2(xPos, yPos)
        };

        MockGamepadState(GamepadIndex.One, gamepadState);

        // Act
        _inputSystem.ProcessInput();

        // Assert
        Assert.That(lookRightCallCounter, Is.EqualTo(1));
        Assert.That(lookUpCallCounter, Is.EqualTo(1));

        Assert.That(lookRightState, Is.EqualTo(expectedLookRight));
        Assert.That(lookUpState, Is.EqualTo(expectedLookUp));
    }

    [Test]
    public void ProcessInput_Gamepad_ShouldRespectMappingForMultipleGamepads()
    {
        // Arrange
        var inputMapping = InputMapping
            .CreateBuilder()
            .MapAction("Gamepad1", GamepadIndex.One, GamepadButton.FaceBottom)
            .MapAction("Gamepad2", GamepadIndex.Two, GamepadButton.FaceBottom)
            .Build();

        var inputComponent = _inputScene.AddInput();
        inputComponent.InputMapping = inputMapping;

        MockInput(new HardwareInput
        {
            Gamepad1 = new GamepadState { Index = GamepadIndex.One, Buttons = GamepadButtons.FaceBottom },
            Gamepad2 = new GamepadState { Index = GamepadIndex.Two, Buttons = GamepadButtons.None }
        });

        // Act 1
        _inputSystem.ProcessInput();

        // Assert 1
        Assert.That(inputComponent.GetActionState("Gamepad1"), Is.True);
        Assert.That(inputComponent.GetActionState("Gamepad2"), Is.False);

        // Act 2
        MockInput(new HardwareInput
        {
            Gamepad1 = new GamepadState { Index = GamepadIndex.One, Buttons = GamepadButtons.None },
            Gamepad2 = new GamepadState { Index = GamepadIndex.Two, Buttons = GamepadButtons.FaceBottom }
        });

        _inputSystem.ProcessInput();

        // Assert 2
        Assert.That(inputComponent.GetActionState("Gamepad1"), Is.False);
        Assert.That(inputComponent.GetActionState("Gamepad2"), Is.True);
    }

    #endregion

    #region Regression test cases

    [Test]
    public void ProcessInput_ShouldNotThrowException_WhenEntityIsAddedInInputBindingFunction()
    {
        // Arrange
        _inputScene.AddInputWithKeyboardActionMapping(out var inputComponent, out _, out _, out var jump);

        inputComponent.BindAction(jump.ActionName, () => { _inputScene.Scene.CreateEntity(); });

        var keyboardState = new KeyboardStateBuilder { Space = true }.Build();
        MockKeyboardState(keyboardState);

        // Act
        // Assert
        Assert.That(() => _inputSystem.ProcessInput(), Throws.Nothing);
    }

    #endregion

    #region Helpers

    private class InputScene
    {
        public InputScene(ISceneObserver observer)
        {
            Scene.AddObserver(observer);
        }

        public Scene Scene { get; } = TestSceneFactory.Create();

        public InputComponent AddInput()
        {
            var entity = Scene.CreateEntity();
            return entity.CreateComponent<InputComponent>();
        }

        public void AddInputWithKeyboardActionMapping(out InputComponent inputComponent, out ActionMapping moveRight, out ActionMapping moveLeft,
            out ActionMapping jump)
        {
            var inputMapping = InputMapping
                .CreateBuilder()
                .MapAction(nameof(moveRight), Key.Right)
                .MapAction(nameof(moveLeft), Key.Left)
                .MapAction(nameof(jump), Key.Up)
                .MapAction(nameof(jump), Key.Space)
                .Build();

            moveRight = GetActionMapping(inputMapping, nameof(moveRight));
            moveLeft = GetActionMapping(inputMapping, nameof(moveLeft));
            jump = GetActionMapping(inputMapping, nameof(jump));

            var entity = Scene.CreateEntity();
            inputComponent = entity.CreateComponent<InputComponent>();
            inputComponent.InputMapping = inputMapping;
        }

        public void AddInputWithKeyboardAxisMapping(out InputComponent inputComponent, out AxisMapping moveUp, out AxisMapping moveRight)
        {
            var inputMapping = InputMapping
                .CreateBuilder()
                .MapAxis(nameof(moveUp), Key.Up, 1.0)
                .MapAxis(nameof(moveUp), Key.Down, -1.0)
                .MapAxis(nameof(moveUp), Key.Space, 5.0)
                .MapAxis(nameof(moveRight), Key.Right, 1.0)
                .MapAxis(nameof(moveRight), Key.Left, -1.0)
                .Build();

            moveUp = GetAxisMapping(inputMapping, nameof(moveUp));
            moveRight = GetAxisMapping(inputMapping, nameof(moveRight));

            var entity = Scene.CreateEntity();
            inputComponent = entity.CreateComponent<InputComponent>();
            inputComponent.InputMapping = inputMapping;
        }

        public void AddInputWithMouseActionMapping(out InputComponent inputComponent, out ActionMapping fire, out ActionMapping zoom,
            out ActionMapping altFire, out ActionMapping melee)
        {
            var inputMapping = InputMapping
                .CreateBuilder()
                .MapAction(nameof(fire), MouseButton.Left)
                .MapAction(nameof(zoom), MouseButton.Middle)
                .MapAction(nameof(altFire), MouseButton.Right)
                .MapAction(nameof(melee), MouseButton.XButton1)
                .MapAction(nameof(melee), MouseButton.XButton2)
                .Build();

            fire = GetActionMapping(inputMapping, nameof(fire));
            zoom = GetActionMapping(inputMapping, nameof(zoom));
            altFire = GetActionMapping(inputMapping, nameof(altFire));
            melee = GetActionMapping(inputMapping, nameof(melee));

            var entity = Scene.CreateEntity();
            inputComponent = entity.CreateComponent<InputComponent>();
            inputComponent.InputMapping = inputMapping;
        }

        public void AddInputWithMouseAxisMapping(out InputComponent inputComponent, out AxisMapping lookRight, out AxisMapping lookUp)
        {
            var inputMapping = InputMapping
                .CreateBuilder()
                .MapAxis(nameof(lookRight), MouseAxis.X, 1.0)
                .MapAxis(nameof(lookUp), MouseAxis.Y, 1.0)
                .Build();

            lookRight = GetAxisMapping(inputMapping, nameof(lookRight));
            lookUp = GetAxisMapping(inputMapping, nameof(lookUp));

            var entity = Scene.CreateEntity();
            inputComponent = entity.CreateComponent<InputComponent>();
            inputComponent.InputMapping = inputMapping;
        }

        public void AddInputWithGamepadButtonActionMapping(out InputComponent inputComponent, out ActionMapping moveRight, out ActionMapping moveLeft,
            out ActionMapping jump)
        {
            var inputMapping = InputMapping
                .CreateBuilder()
                .MapAction(nameof(moveRight), GamepadIndex.One, GamepadButton.DPadRight)
                .MapAction(nameof(moveLeft), GamepadIndex.One, GamepadButton.DPadLeft)
                .MapAction(nameof(jump), GamepadIndex.One, GamepadButton.DPadUp)
                .MapAction(nameof(jump), GamepadIndex.One, GamepadButton.FaceBottom)
                .Build();

            moveRight = GetActionMapping(inputMapping, nameof(moveRight));
            moveLeft = GetActionMapping(inputMapping, nameof(moveLeft));
            jump = GetActionMapping(inputMapping, nameof(jump));

            var entity = Scene.CreateEntity();
            inputComponent = entity.CreateComponent<InputComponent>();
            inputComponent.InputMapping = inputMapping;
        }

        public void AddInputWithGamepadAxisActionMapping(out InputComponent inputComponent, out ActionMapping moveRight, out ActionMapping moveLeft,
            out ActionMapping jump)
        {
            var inputMapping = InputMapping
                .CreateBuilder()
                .MapAction(nameof(moveRight), GamepadIndex.One, GamepadAxis.LeftStickX, 0.5)
                .MapAction(nameof(moveLeft), GamepadIndex.One, GamepadAxis.LeftStickX, -0.5)
                .MapAction(nameof(jump), GamepadIndex.One, GamepadAxis.LeftStickY, 0.5)
                .MapAction(nameof(jump), GamepadIndex.One, GamepadAxis.RightTrigger, 0.5)
                .Build();

            moveRight = GetActionMapping(inputMapping, nameof(moveRight));
            moveLeft = GetActionMapping(inputMapping, nameof(moveLeft));
            jump = GetActionMapping(inputMapping, nameof(jump));

            var entity = Scene.CreateEntity();
            inputComponent = entity.CreateComponent<InputComponent>();
            inputComponent.InputMapping = inputMapping;
        }

        public void AddInputWithGamepadAxisAxisMapping(out InputComponent inputComponent, out AxisMapping lookRight, out AxisMapping lookUp)
        {
            var inputMapping = InputMapping
                .CreateBuilder()
                .MapAxis(nameof(lookRight), GamepadIndex.One, GamepadAxis.RightStickX, 1.0)
                .MapAxis(nameof(lookUp), GamepadIndex.One, GamepadAxis.RightStickY, 1.0)
                .Build();

            lookRight = GetAxisMapping(inputMapping, nameof(lookRight));
            lookUp = GetAxisMapping(inputMapping, nameof(lookUp));

            var entity = Scene.CreateEntity();
            inputComponent = entity.CreateComponent<InputComponent>();
            inputComponent.InputMapping = inputMapping;
        }

        private static ActionMapping GetActionMapping(InputMapping inputMapping, string actionName)
            => inputMapping.ActionMappings.Single(am => am.ActionName == actionName);

        private static AxisMapping GetAxisMapping(InputMapping inputMapping, string axisName)
            => inputMapping.AxisMappings.Single(am => am.AxisName == axisName);
    }

    #endregion
}