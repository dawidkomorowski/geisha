using Geisha.Engine.Core.Math;
using Geisha.Engine.Input;
using NUnit.Framework;

namespace Geisha.Engine.UnitTests.Input;

[TestFixture]
public class MouseStateBuilderTests
{
    [TestCase(true, false, true, false, true)]
    [TestCase(false, true, false, true, false)]
    public void Build_CreatesMouseStateWithStateSetAsSpecified(bool leftButton, bool middleButton, bool rightButton, bool xButton1, bool xButton2)
    {
        // Arrange
        var builder = new MouseStateBuilder
        {
            Position = new Vector2(12, 34),
            PositionDelta = new Vector2(5, 6),
            LeftButton = leftButton,
            MiddleButton = middleButton,
            RightButton = rightButton,
            XButton1 = xButton1,
            XButton2 = xButton2,
            ScrollDelta = 120
        };

        // Act
        var mouseState = builder.Build();

        // Assert
        Assert.That(mouseState.Position, Is.EqualTo(builder.Position));
        Assert.That(mouseState.PositionDelta, Is.EqualTo(builder.PositionDelta));
        Assert.That(mouseState.LeftButton, Is.EqualTo(builder.LeftButton));
        Assert.That(mouseState.MiddleButton, Is.EqualTo(builder.MiddleButton));
        Assert.That(mouseState.RightButton, Is.EqualTo(builder.RightButton));
        Assert.That(mouseState.XButton1, Is.EqualTo(builder.XButton1));
        Assert.That(mouseState.XButton2, Is.EqualTo(builder.XButton2));
        Assert.That(mouseState.ScrollDelta, Is.EqualTo(builder.ScrollDelta));
    }
}