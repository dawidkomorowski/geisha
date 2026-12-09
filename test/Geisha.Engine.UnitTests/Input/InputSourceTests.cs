using System.Collections.Generic;
using Geisha.Engine.Input;
using NUnit.Framework;

namespace Geisha.Engine.UnitTests.Input;

[TestFixture]
public class InputSourceTests
{
    #region KeyboardKey

    [Test]
    public void Create_Key_ShouldSetInputKindToKeyboardKey()
    {
        // Arrange
        // Act
        var inputSource = InputSource.Create(Key.Space);

        // Assert
        Assert.That(inputSource.Kind, Is.EqualTo(InputSource.InputKind.KeyboardKey));
    }

    [Test]
    public void AsKeyboardKey_ShouldReturnKeyboardKey_WhenInputKindIsKeyboardKey()
    {
        // Arrange
        const Key key = Key.Space;
        var inputSource = InputSource.Create(key);

        // Act
        // Assert
        Assert.That(inputSource.AsKeyboardKey(), Is.EqualTo(key));
    }

    [Test]
    public void AsKeyboardKey_ShouldThrowException_WhenInputKindIsNotKeyboardKey()
    {
        // Arrange
        var inputSource = InputSource.Create(MouseButton.Left);

        // Act
        // Assert
        Assert.That(inputSource.AsKeyboardKey, Throws.InvalidOperationException);
    }

    #endregion

    #region MouseButton

    [Test]
    public void Create_MouseButton_ShouldSetInputKindToMouseButton()
    {
        // Arrange
        // Act
        var inputSource = InputSource.Create(MouseButton.Right);

        // Assert
        Assert.That(inputSource.Kind, Is.EqualTo(InputSource.InputKind.MouseButton));
    }

    [Test]
    public void AsMouseButton_ShouldReturnMouseButton_WhenInputKindIsMouseButton()
    {
        // Arrange
        const MouseButton mouseButton = MouseButton.Right;
        var inputSource = InputSource.Create(mouseButton);

        // Act
        // Assert
        Assert.That(inputSource.AsMouseButton(), Is.EqualTo(mouseButton));
    }

    [Test]
    public void AsMouseButton_ShouldThrowException_WhenInputKindIsNotMouseButton()
    {
        // Arrange
        var inputSource = InputSource.Create(Key.Space);

        // Act
        // Assert
        Assert.That(inputSource.AsMouseButton, Throws.InvalidOperationException);
    }

    #endregion

    #region MouseAxis

    [Test]
    public void Create_MouseAxis_ShouldSetInputKindToMouseAxis()
    {
        // Arrange
        // Act
        var inputSource = InputSource.Create(MouseAxis.Y);

        // Assert
        Assert.That(inputSource.Kind, Is.EqualTo(InputSource.InputKind.MouseAxis));
    }

    [Test]
    public void AsMouseAxis_ShouldReturnMouseAxis_WhenInputKindIsMouseAxis()
    {
        // Arrange
        const MouseAxis mouseAxis = MouseAxis.Y;
        var inputSource = InputSource.Create(mouseAxis);

        // Act
        // Assert
        Assert.That(inputSource.AsMouseAxis(), Is.EqualTo(mouseAxis));
    }

    [Test]
    public void AsMouseAxis_ShouldThrowException_WhenInputKindIsNotMouseAxis()
    {
        // Arrange
        var inputSource = InputSource.Create(Key.Space);

        // Act
        // Assert
        Assert.That(inputSource.AsMouseAxis, Throws.InvalidOperationException);
    }

    #endregion

    #region GamepadButton

    [Test]
    public void Create_GamepadButton_ShouldSetInputKindToGamepadButton()
    {
        // Arrange
        // Act
        var inputSource = InputSource.Create(GamepadIndex.Four, GamepadButton.Start);

        // Assert
        Assert.That(inputSource.Kind, Is.EqualTo(InputSource.InputKind.GamepadButton));
    }

    [Test]
    public void AsGamepadButton_ShouldReturnGamepadButton_WhenInputKindIsGamepadButton()
    {
        // Arrange
        const GamepadIndex index = GamepadIndex.Four;
        const GamepadButton button = GamepadButton.Back;
        var inputSource = InputSource.Create(index, button);

        // Act
        var gamepadButton = inputSource.AsGamepadButton();

        // Assert
        Assert.That(gamepadButton.Index, Is.EqualTo(index));
        Assert.That(gamepadButton.Button, Is.EqualTo(button));
    }

    [Test]
    public void AsGamepadButton_ShouldThrowException_WhenInputKindIsNotGamepadButton()
    {
        // Arrange
        var inputSource = InputSource.Create(Key.Space);

        // Act
        // Assert
        Assert.That(inputSource.AsGamepadButton, Throws.InvalidOperationException);
    }

    #endregion

    #region GamepadAxis

    [Test]
    public void Create_GamepadAxis_ShouldSetInputKindToGamepadAxis()
    {
        // Arrange
        // Act
        var inputSource = InputSource.Create(GamepadIndex.Four, GamepadAxis.RightTrigger);

        // Assert
        Assert.That(inputSource.Kind, Is.EqualTo(InputSource.InputKind.GamepadAxis));
    }

    [Test]
    public void AsGamepadAxis_ShouldReturnGamepadAxis_WhenInputKindIsGamepadAxis()
    {
        // Arrange
        const GamepadIndex index = GamepadIndex.Four;
        const GamepadAxis axis = GamepadAxis.RightTrigger;
        var inputSource = InputSource.Create(index, axis);

        // Act
        var gamepadAxis = inputSource.AsGamepadAxis();

        // Assert
        Assert.That(gamepadAxis.Index, Is.EqualTo(index));
        Assert.That(gamepadAxis.Axis, Is.EqualTo(axis));
    }

    [Test]
    public void AsGamepadAxis_ShouldThrowException_WhenInputKindIsNotGamepadAxis()
    {
        // Arrange
        var inputSource = InputSource.Create(Key.Space);

        // Act
        // Assert
        Assert.That(inputSource.AsGamepadAxis, Throws.InvalidOperationException);
    }

    #endregion

    #region Formatting members

    private static IEnumerable<TestCaseData> ToStringTestCases => new[]
    {
        new TestCaseData(InputSource.Create(Key.Space), "InputSource { Kind = KeyboardKey, Key = Space }")
            .SetName("KeyboardKey"),
        new TestCaseData(InputSource.Create(MouseButton.Left), "InputSource { Kind = MouseButton, Button = Left }")
            .SetName("MouseButton"),
        new TestCaseData(InputSource.Create(MouseAxis.X), "InputSource { Kind = MouseAxis, Axis = X }")
            .SetName("MouseAxis"),
        new TestCaseData(InputSource.Create(GamepadIndex.Four, GamepadButton.Back),
                "InputSource { Kind = GamepadButton, Index = Four, Button = Back }")
            .SetName("GamepadButton"),
        new TestCaseData(InputSource.Create(GamepadIndex.Four, GamepadAxis.RightTrigger),
                "InputSource { Kind = GamepadAxis, Index = Four, Axis = RightTrigger }")
            .SetName("GamepadAxis")
    };

    [TestCaseSource(nameof(ToStringTestCases))]
    public void ToString_Test(InputSource inputSource, string expected)
    {
        // Arrange
        // Act
        var actual = inputSource.ToString();

        // Assert
        Assert.That(actual, Is.EqualTo(expected));
    }

    #endregion
}