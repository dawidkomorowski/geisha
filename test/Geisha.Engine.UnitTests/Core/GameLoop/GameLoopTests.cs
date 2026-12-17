using System;
using Geisha.Engine.Core;
using Geisha.Engine.Core.Diagnostics;
using Geisha.Engine.Core.GameLoop;
using Geisha.Engine.Core.SceneModel;
using Geisha.TestUtils;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.Extensions;
using NUnit.Framework;

namespace Geisha.Engine.UnitTests.Core.GameLoop;

[TestFixture]
public class GameLoopTests
{
    private const double Epsilon = 0.000001;

    private ITimeSystemInternal _timeSystem = null!;
    private ICoreDiagnosticInfoProvider _coreDiagnosticInfoProvider = null!;
    private IGameLoopSteps _gameLoopSteps = null!;
    private ISceneManagerInternal _sceneManager = null!;
    private IPerformanceStatisticsRecorder _performanceStatisticsRecorder = null!;

    private IAnimationGameLoopStep _animationStep = null!;
    private IAudioGameLoopStep _audioStep = null!;
    private IBehaviorGameLoopStep _behaviorStep = null!;
    private ICoroutineGameLoopStep _coroutineStep = null!;
    private IInputGameLoopStep _inputStep = null!;
    private IPhysicsGameLoopStep _physicsStep = null!;
    private IRenderingGameLoopStep _renderingStep = null!;
    private ITransformInterpolationGameLoopStep _transformInterpolationStep = null!;
    private IWindowingGameLoopStep _windowingStep = null!;
    private ICustomGameLoopStep _customStep1 = null!;
    private ICustomGameLoopStep _customStep2 = null!;
    private ICustomGameLoopStep _customStep3 = null!;

    private const string AnimationStepName = "AnimationStep";
    private const string AudioStepName = "AudioStep";
    private const string BehaviorStepName = "BehaviorStep";
    private const string CoroutineStepName = "CoroutineStep";
    private const string InputStepName = "InputStep";
    private const string PhysicsStepName = "PhysicsStep";
    private const string RenderingStepName = "RenderingStep";
    private const string TransformInterpolationStepName = "TransformInterpolationStep";
    private const string WindowingStepName = "WindowingStep";
    private const string FramePacingWaitStepName = "FramePacingWaitStep";
    private const string CustomStep1Name = "CustomStep1";
    private const string CustomStep2Name = "CustomStep2";
    private const string CustomStep3Name = "CustomStep3";

    [SetUp]
    public void SetUp()
    {
        _timeSystem = Substitute.For<ITimeSystemInternal>();
        _timeSystem.NextTimeStep().ThrowsForAnyArgs(
            new InvalidOperationException("NextTimeStep() not configured. Use: _timeSystem.Configure().NextTimeStep().Returns(timeStep);")
        );
        _timeSystem.FixedDeltaTime.ThrowsForAnyArgs(
            new InvalidOperationException("FixedDeltaTime not configured. Use: _timeSystem.Configure().FixedDeltaTime.Returns(fixedDeltaTime);")
        );
        _coreDiagnosticInfoProvider = Substitute.For<ICoreDiagnosticInfoProvider>();
        _gameLoopSteps = Substitute.For<IGameLoopSteps>();
        _sceneManager = Substitute.For<ISceneManagerInternal>();
        _performanceStatisticsRecorder = Substitute.For<IPerformanceStatisticsRecorder>();

        _animationStep = Substitute.For<IAnimationGameLoopStep>();
        _gameLoopSteps.AnimationStep.Returns(_animationStep);
        _gameLoopSteps.AnimationStepName.Returns(AnimationStepName);

        _audioStep = Substitute.For<IAudioGameLoopStep>();
        _gameLoopSteps.AudioStep.Returns(_audioStep);
        _gameLoopSteps.AudioStepName.Returns(AudioStepName);

        _behaviorStep = Substitute.For<IBehaviorGameLoopStep>();
        _gameLoopSteps.BehaviorStep.Returns(_behaviorStep);
        _gameLoopSteps.BehaviorStepName.Returns(BehaviorStepName);

        _coroutineStep = Substitute.For<ICoroutineGameLoopStep>();
        _gameLoopSteps.CoroutineStep.Returns(_coroutineStep);
        _gameLoopSteps.CoroutineStepName.Returns(CoroutineStepName);

        _inputStep = Substitute.For<IInputGameLoopStep>();
        _gameLoopSteps.InputStep.Returns(_inputStep);
        _gameLoopSteps.InputStepName.Returns(InputStepName);

        _physicsStep = Substitute.For<IPhysicsGameLoopStep>();
        _gameLoopSteps.PhysicsStep.Returns(_physicsStep);
        _gameLoopSteps.PhysicsStepName.Returns(PhysicsStepName);

        _renderingStep = Substitute.For<IRenderingGameLoopStep>();
        _gameLoopSteps.RenderingStep.Returns(_renderingStep);
        _gameLoopSteps.RenderingStepName.Returns(RenderingStepName);

        _transformInterpolationStep = Substitute.For<ITransformInterpolationGameLoopStep>();
        _gameLoopSteps.TransformInterpolationStep.Returns(_transformInterpolationStep);
        _gameLoopSteps.TransformInterpolationStepName.Returns(TransformInterpolationStepName);

        _windowingStep = Substitute.For<IWindowingGameLoopStep>();
        _gameLoopSteps.WindowingStep.Returns(_windowingStep);
        _gameLoopSteps.WindowingStepName.Returns(WindowingStepName);

        _gameLoopSteps.FramePacingWaitStepName.Returns(FramePacingWaitStepName);

        _customStep1 = Substitute.For<ICustomGameLoopStep>();
        _customStep1.Name.Returns(CustomStep1Name);
        _customStep2 = Substitute.For<ICustomGameLoopStep>();
        _customStep2.Name.Returns(CustomStep2Name);
        _customStep3 = Substitute.For<ICustomGameLoopStep>();
        _customStep3.Name.Returns(CustomStep3Name);
        _gameLoopSteps.CustomSteps.Returns(new[] { _customStep1, _customStep2, _customStep3 });
    }

    private Geisha.Engine.Core.GameLoop.GameLoop GetGameLoop(CoreConfiguration? configuration = null)
    {
        return new Geisha.Engine.Core.GameLoop.GameLoop(
            _timeSystem,
            _coreDiagnosticInfoProvider,
            _gameLoopSteps,
            _sceneManager,
            _performanceStatisticsRecorder,
            configuration ?? new CoreConfiguration());
    }

    [Test]
    public void Update_ShouldExecuteGameLoopStepsInCorrectOrder()
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.15));
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        var gameLoop = GetGameLoop();

        // Act
        gameLoop.Update();

        // Assert
        Received.InOrder(() =>
        {
            _windowingStep.Received(1).HandleWindowState();
            _renderingStep.Received(1).WaitForFramePacing();
            _inputStep.Received(1).ProcessInput();
            _behaviorStep.Received(1).ProcessBehaviorFixedUpdate();
            _coroutineStep.Received(1).ProcessCoroutines();
            _customStep1.Received(1).ProcessFixedUpdate();
            _customStep2.Received(1).ProcessFixedUpdate();
            _customStep3.Received(1).ProcessFixedUpdate();
            _physicsStep.Received(1).ProcessPhysics();
            _transformInterpolationStep.Received(1).SnapshotTransforms();
            _transformInterpolationStep.Received(1).InterpolateTransforms(0.5);
            _behaviorStep.Received(1).ProcessBehaviorUpdate(timeStep);
            _coroutineStep.Received(1).ProcessCoroutines(timeStep);
            _customStep1.Received(1).ProcessUpdate(timeStep);
            _customStep2.Received(1).ProcessUpdate(timeStep);
            _customStep3.Received(1).ProcessUpdate(timeStep);
            _physicsStep.Received(1).PreparePhysicsDebugInformation();
            _audioStep.Received(1).ProcessAudio();
            _animationStep.Received(1).ProcessAnimations(timeStep);
            _renderingStep.Received(1).RenderScene();
        });
    }

    [TestCase(0.05, 1.0, 0, 0)]
    [TestCase(0.1, 1.0, 0, 1)]
    [TestCase(0.2, 1.0, 0, 2)]
    [TestCase(0.78, 1.0, 0, 7)]
    [TestCase(0.78, 1.0, 10, 7)]
    [TestCase(0.78, 1.0, 3, 3)]
    [TestCase(0.1, 2.0, 0, 2)] // Faster time: 0.1 * 2.0 = 0.2s scaled → 2 fixed updates
    [TestCase(0.1, 0.5, 0, 0)] // Slower time: 0.1 * 0.5 = 0.05s scaled → 0 fixed updates
    [TestCase(0.2, 0.5, 0, 1)] // Slower time: 0.2 * 0.5 = 0.1s scaled → 1 fixed update
    [TestCase(0.78, 2.0, 0, 15)] // Faster time: 0.78 * 2.0 = 1.56s scaled → 15 fixed updates
    [TestCase(0.78, 2.0, 3, 3)] // Faster time with limit: limited to 3
    [TestCase(0.1, 0.0, 0, 0)] // Paused: 0.1 * 0.0 = 0.0s scaled → 0 fixed updates
    public void Update_ShouldExecuteFixedTimeStepGameLoopStepsCorrectNumberOfTimes(double dt, double timeScale, int fixedUpdatesPerFrameLimit,
        int expectedFixedUpdateCount)
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(dt), timeScale);
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        var gameLoop = GetGameLoop(new CoreConfiguration { FixedUpdatesPerFrameLimit = fixedUpdatesPerFrameLimit });

        // Act
        gameLoop.Update();

        // Assert
        Received.InOrder(() =>
        {
            // Handle window and input at beginning of frame.
            _windowingStep.Received(1).HandleWindowState();
            _renderingStep.Received(1).WaitForFramePacing();
            _inputStep.Received(1).ProcessInput();

            // Process fixed time step game loop steps expected number of times.
            for (var i = 0; i < expectedFixedUpdateCount; i++)
            {
                _behaviorStep.Received(1).ProcessBehaviorFixedUpdate();
                _coroutineStep.Received(1).ProcessCoroutines();
                _customStep1.Received(1).ProcessFixedUpdate();
                _customStep2.Received(1).ProcessFixedUpdate();
                _customStep3.Received(1).ProcessFixedUpdate();
                _physicsStep.Received(1).ProcessPhysics();
                _transformInterpolationStep.Received(1).SnapshotTransforms();
            }

            // Process variable time step game loop steps.
            _transformInterpolationStep.Received(1).InterpolateTransforms(Arg.Any<double>());
            _behaviorStep.Received(1).ProcessBehaviorUpdate(timeStep);
            _coroutineStep.Received(1).ProcessCoroutines(timeStep);
            _customStep1.Received(1).ProcessUpdate(timeStep);
            _customStep2.Received(1).ProcessUpdate(timeStep);
            _customStep3.Received(1).ProcessUpdate(timeStep);
            _physicsStep.Received(1).PreparePhysicsDebugInformation();
            _audioStep.Received(1).ProcessAudio();
            _animationStep.Received(1).ProcessAnimations(timeStep);
            _renderingStep.Received(1).RenderScene();
        });
    }

    [TestCase(0.05, 1.0, 0, 0.5)]
    [TestCase(0.07, 1.0, 0, 0.7)]
    [TestCase(0.12, 1.0, 0, 0.2)]
    [TestCase(0.38, 1.0, 0, 0.8)]
    [TestCase(0.38, 1.0, 3, 0.8)]
    [TestCase(0.38, 1.0, 2, 1.0)]
    [TestCase(0.1, 2.0, 0, 0.0)] // Faster time: 0.1 * 2.0 = 0.2s → 2 fixed, remaining=0.0, alpha=0.0
    [TestCase(0.1, 0.5, 0, 0.5)] // Slower time: 0.1 * 0.5 = 0.05s → 0 fixed, remaining=0.05, alpha=0.5
    [TestCase(0.14, 0.5, 0, 0.7)] // Slower time: 0.14 * 0.5 = 0.07s → 0 fixed, remaining=0.07, alpha=0.7
    [TestCase(0.24, 0.5, 0, 0.2)] // Slower time: 0.24 * 0.5 = 0.12s → 1 fixed, remaining=0.02, alpha=0.2
    [TestCase(0.38, 2.0, 0, 0.6)] // Faster time: 0.38 * 2.0 = 0.76s → 7 fixed, remaining=0.06, alpha=0.6
    [TestCase(0.38, 2.0, 2, 1.0)] // Faster time with limit: 0.76s, limit=2, remaining=0.56, alpha=1.0
    [TestCase(0.1, 0.0, 0, 0.0)] // Paused: 0.1 * 0.0 = 0.0s → 0 fixed, remaining=0.0, alpha=0.0
    public void Update_ShouldCallInterpolateTransformsWithCorrectAlpha(double dt, double timeScale, int fixedUpdatesPerFrameLimit, double expectedAlpha)
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(dt), timeScale);
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        var gameLoop = GetGameLoop(new CoreConfiguration { FixedUpdatesPerFrameLimit = fixedUpdatesPerFrameLimit });

        // Act
        gameLoop.Update();

        // Assert
        _transformInterpolationStep.Received(1).InterpolateTransforms(Arg.Is<double>(a => System.Math.Abs(expectedAlpha - a) < Epsilon));
    }

    [Test]
    public void Update_ShouldUpdateDiagnosticsAfterUpdateOfAllGameLoopStepsAndAfterRecordingFrame()
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.15));
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        var gameLoop = GetGameLoop();

        // Act
        gameLoop.Update();

        // Assert
        Received.InOrder(() =>
        {
            _windowingStep.Received(1).HandleWindowState();
            _renderingStep.Received(1).WaitForFramePacing();
            _inputStep.Received(1).ProcessInput();
            _behaviorStep.Received(1).ProcessBehaviorFixedUpdate();
            _coroutineStep.Received(1).ProcessCoroutines();
            _customStep1.Received(1).ProcessFixedUpdate();
            _customStep2.Received(1).ProcessFixedUpdate();
            _customStep3.Received(1).ProcessFixedUpdate();
            _physicsStep.Received(1).ProcessPhysics();
            _transformInterpolationStep.Received(1).SnapshotTransforms();
            _transformInterpolationStep.Received(1).InterpolateTransforms(0.5);
            _behaviorStep.Received(1).ProcessBehaviorUpdate(timeStep);
            _coroutineStep.Received(1).ProcessCoroutines(timeStep);
            _customStep1.Received(1).ProcessUpdate(timeStep);
            _customStep2.Received(1).ProcessUpdate(timeStep);
            _customStep3.Received(1).ProcessUpdate(timeStep);
            _physicsStep.Received(1).PreparePhysicsDebugInformation();
            _audioStep.Received(1).ProcessAudio();
            _animationStep.Received(1).ProcessAnimations(timeStep);
            _renderingStep.Received(1).RenderScene();

            _performanceStatisticsRecorder.RecordFrame();
            _coreDiagnosticInfoProvider.UpdateDiagnostics(scene);
        });
    }

    [Test]
    public void Update_ShouldFirstRecordGameLoopStepsThenRecordFrame()
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.15));
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        var gameLoop = GetGameLoop();

        // Act
        gameLoop.Update();

        // Assert
        Received.InOrder(() =>
        {
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(WindowingStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(FramePacingWaitStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(InputStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(BehaviorStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(CoroutineStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(CustomStep1Name);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(CustomStep2Name);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(CustomStep3Name);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(PhysicsStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(TransformInterpolationStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(TransformInterpolationStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(BehaviorStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(CoroutineStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(CustomStep1Name);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(CustomStep2Name);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(CustomStep3Name);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(PhysicsStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(AudioStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(AnimationStepName);
            _performanceStatisticsRecorder.BeginStepDuration();
            _performanceStatisticsRecorder.EndStepDuration(RenderingStepName);
            _performanceStatisticsRecorder.RecordFrame();
        });
    }

    [Test]
    public void Update_ShouldExecuteSceneManagerOnNextFrameBeforeAccessingCurrentScene()
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.15));
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var sceneBeforeOnNextFrame = TestSceneFactory.Create();
        var sceneAfterOnNextFrame = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(sceneBeforeOnNextFrame);

        _sceneManager.OnNextFrame()
            .Returns(new SceneManagerEvents { NewSceneLoaded = true })
            .AndDoes(_ => { _sceneManager.CurrentScene.Returns(sceneAfterOnNextFrame); });

        var gameLoop = GetGameLoop();

        // Act
        gameLoop.Update();

        // Assert
        _coreDiagnosticInfoProvider.Received().UpdateDiagnostics(sceneAfterOnNextFrame);
    }

    [TestCase(false, 1)]
    [TestCase(true, 0)]
    public void Update_ShouldResetAccumulatedSimulationTime_WhenNewSceneLoadedThisFrame(bool newSceneLoaded, int expectedFixedTimeSteps)
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.15));
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        _sceneManager.OnNextFrame().Returns(new SceneManagerEvents
        {
            NewSceneLoaded = newSceneLoaded
        });

        var gameLoop = GetGameLoop();

        // Act
        gameLoop.Update();

        // Assert
        _behaviorStep.Received(expectedFixedTimeSteps).ProcessBehaviorFixedUpdate();
    }

    [Test]
    public void Update_ShouldUseZeroTimeStep_WhenNewSceneLoadedThisFrame()
    {
        // Arrange 1
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.15), 0.5);
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        _sceneManager.OnNextFrame().Returns(new SceneManagerEvents
        {
            NewSceneLoaded = true
        });

        var gameLoop = GetGameLoop();

        // Act 1
        gameLoop.Update(); // First time step should be zero.

        // Arrange 2
        _sceneManager.OnNextFrame().Returns(new SceneManagerEvents
        {
            NewSceneLoaded = false
        });

        // Act 2
        gameLoop.Update(); // Second time step should be non-zero.

        // Assert
        Received.InOrder(() =>
        {
            _behaviorStep.Received().ProcessBehaviorUpdate(new TimeStep(TimeSpan.Zero, 0.5));
            _behaviorStep.Received().ProcessBehaviorUpdate(timeStep);
        });
    }

    #region Entities removal

    [Test]
    public void Update_ShouldNotRemoveEntityFromScene_WhenNoRemoveMethodIsExecutedForEntity()
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.15));
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        var gameLoop = GetGameLoop();

        var entity = scene.CreateEntity();

        // Assume
        Assert.That(scene.AllEntities, Contains.Item(entity));

        // Act
        gameLoop.Update();

        // Assert
        Assert.That(scene.AllEntities, Contains.Item(entity));
    }

    [Test]
    public void Update_ShouldNotRemoveEntityFromScene_WhenRemoveAfterFixedTimeStepIsExecutedForEntityButFixedTimeStepDoesNotHappen()
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.05));
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        var gameLoop = GetGameLoop();

        var entity = scene.CreateEntity();
        entity.RemoveAfterFixedTimeStep();

        // Assume
        Assert.That(scene.AllEntities, Contains.Item(entity));

        // Act
        gameLoop.Update();

        // Assert
        Assert.That(scene.AllEntities, Contains.Item(entity));
    }

    [Test]
    public void Update_ShouldRemoveEntityFromScene_WhenRemoveAfterFixedTimeStepIsExecutedForEntityAndFixedTimeStepHappens()
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.15));
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        var gameLoop = GetGameLoop();

        var entity = scene.CreateEntity();
        entity.RemoveAfterFixedTimeStep();

        // Assume
        Assert.That(scene.AllEntities, Contains.Item(entity));

        // Act
        gameLoop.Update();

        // Assert
        Assert.That(scene.AllEntities, Does.Not.Contains(entity));
    }

    [Test]
    public void Update_ShouldRemoveEntityFromScene_WhenRemoveAfterFullFrameIsExecutedForEntityDespiteFixedTimeStepDoesNotHappen()
    {
        // Arrange
        var timeStep = new TimeStep(TimeSpan.FromSeconds(0.05));
        _timeSystem.Configure().NextTimeStep().Returns(timeStep);
        _timeSystem.Configure().FixedDeltaTime.Returns(TimeSpan.FromSeconds(0.1));

        var scene = TestSceneFactory.Create();
        _sceneManager.CurrentScene.Returns(scene);

        var gameLoop = GetGameLoop();

        var entity = scene.CreateEntity();
        entity.RemoveAfterFullFrame();

        // Assume
        Assert.That(scene.AllEntities, Contains.Item(entity));

        // Act
        gameLoop.Update();

        // Assert
        Assert.That(scene.AllEntities, Does.Not.Contains(entity));
    }

    #endregion
}