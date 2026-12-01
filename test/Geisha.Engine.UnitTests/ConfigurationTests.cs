using Geisha.Engine.Core.Logging;
using Geisha.Engine.Core.Math;
using Geisha.Engine.Rendering;
using Geisha.Engine.Windowing;
using NUnit.Framework;

namespace Geisha.Engine.UnitTests;

[TestFixture]
public class ConfigurationTests
{
    [Test]
    public void Overwrite_ShouldCreateNewConfigurationOverwrittenByGame()
    {
        // Arrange
        var configuration = Configuration.CreateDefault();
        var game = new ConfigurationTestGame();

        // Act
        var actual = configuration.Overwrite(game);

        // Assert
        Assert.That(actual.Audio.EnableSound, Is.False);
        Assert.That(actual.Audio.Volume, Is.EqualTo(0.5));

        Assert.That(actual.Core.AssetsRootDirectoryPath, Is.EqualTo("Path to directory with assets"));
        Assert.That(actual.Core.CustomGameLoopSteps, Is.EqualTo(new[] { "CustomStep1", "CustomStep2", "CustomStep3" }));
        Assert.That(actual.Core.EnableGCLogging, Is.True);
        Assert.That(actual.Core.FixedUpdatesPerFrameLimit, Is.EqualTo(123));
        Assert.That(actual.Core.FixedUpdatesPerSecond, Is.EqualTo(456));
        Assert.That(actual.Core.LogLevel, Is.EqualTo(LogLevel.Trace));
        Assert.That(actual.Core.ShowAllEntitiesCount, Is.True);
        Assert.That(actual.Core.ShowRootEntitiesCount, Is.True);
        Assert.That(actual.Core.ShowFps, Is.True);
        Assert.That(actual.Core.ShowFrameTime, Is.True);
        Assert.That(actual.Core.ShowTotalFrames, Is.True);
        Assert.That(actual.Core.ShowTotalTime, Is.True);
        Assert.That(actual.Core.ShowGameLoopStatistics, Is.True);
        Assert.That(actual.Core.StartUpScene, Is.EqualTo("Path to start up scene file"));
        Assert.That(actual.Core.StartUpSceneBehavior, Is.EqualTo("Name of scene behavior for empty start up scene"));

        Assert.That(actual.Input.UseDefaultDeadZones, Is.False);

        Assert.That(actual.Physics.Substeps, Is.EqualTo(12));
        Assert.That(actual.Physics.VelocityIterations, Is.EqualTo(34));
        Assert.That(actual.Physics.PositionIterations, Is.EqualTo(56));
        Assert.That(actual.Physics.PenetrationTolerance, Is.EqualTo(1.23));
        Assert.That(actual.Physics.TileSize, Is.EqualTo(new SizeD(1.2, 3.4)));
        Assert.That(actual.Physics.BroadPhaseGridCellSize, Is.EqualTo(new SizeD(12, 34)));
        Assert.That(actual.Physics.EnableDebugRendering, Is.True);

        Assert.That(actual.Rendering.EnableVSync, Is.True);
        Assert.That(actual.Rendering.BufferingMode, Is.EqualTo(BufferingMode.TripleBuffering));
        Assert.That(actual.Rendering.ShowRenderingStatistics, Is.True);
        Assert.That(actual.Rendering.SortingLayersOrder, Is.EqualTo(new[] { "Layer1", "Layer2", "Layer3" }));

        Assert.That(actual.Windowing.AllowWindowResizing, Is.True);
        Assert.That(actual.Windowing.CursorVisible, Is.False);
        Assert.That(actual.Windowing.DisplayMode, Is.EqualTo(DisplayMode.Fullscreen));
        Assert.That(actual.Windowing.WindowClientSize, Is.EqualTo(new Size(3840, 2160)));
    }

    private sealed class ConfigurationTestGame : Game
    {
        public override Configuration Configure(Configuration configuration) => configuration with
        {
            Audio = configuration.Audio with
            {
                EnableSound = false,
                Volume = 0.5
            },
            Core = configuration.Core with
            {
                AssetsRootDirectoryPath = "Path to directory with assets",
                CustomGameLoopSteps = new[] { "CustomStep1", "CustomStep2", "CustomStep3" },
                EnableGCLogging = true,
                FixedUpdatesPerFrameLimit = 123,
                FixedUpdatesPerSecond = 456,
                LogLevel = LogLevel.Trace,
                ShowAllEntitiesCount = true,
                ShowRootEntitiesCount = true,
                ShowFps = true,
                ShowFrameTime = true,
                ShowTotalFrames = true,
                ShowTotalTime = true,
                ShowGameLoopStatistics = true,
                StartUpScene = "Path to start up scene file",
                StartUpSceneBehavior = "Name of scene behavior for empty start up scene"
            },
            Input = configuration.Input with
            {
                UseDefaultDeadZones = false
            },
            Physics = configuration.Physics with
            {
                Substeps = 12,
                VelocityIterations = 34,
                PositionIterations = 56,
                PenetrationTolerance = 1.23,
                TileSize = new SizeD(1.2, 3.4),
                BroadPhaseGridCellSize = new SizeD(12, 34),
                EnableDebugRendering = true
            },
            Rendering = configuration.Rendering with
            {
                EnableVSync = true,
                BufferingMode = BufferingMode.TripleBuffering,
                ShowRenderingStatistics = true,
                SortingLayersOrder = new[] { "Layer1", "Layer2", "Layer3" }
            },
            Windowing = configuration.Windowing with
            {
                AllowWindowResizing = true,
                CursorVisible = false,
                DisplayMode = DisplayMode.Fullscreen,
                WindowClientSize = new Size(3840, 2160)
            }
        };
    }
}