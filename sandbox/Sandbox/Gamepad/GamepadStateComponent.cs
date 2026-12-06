using System;
using Geisha.Engine.Core;
using Geisha.Engine.Core.Assets;
using Geisha.Engine.Core.Components;
using Geisha.Engine.Core.Math;
using Geisha.Engine.Core.SceneModel;
using Geisha.Engine.Input;
using Geisha.Engine.Rendering;
using Geisha.Engine.Rendering.Components;

namespace Sandbox.Gamepad;

internal sealed class GamepadStateComponent : BehaviorComponent
{
    private readonly IInputSystem _inputSystem;
    private readonly IAssetStore _assetStore;

    private InputComponent _inputComponent = null!;
    private bool _vibrationEnabled = false;

    private enum GamepadInputSource
    {
        InputSystem,
        InputComponent,
        InputMapping,
        InputMappingAxisToAction
    }

    private GamepadInputSource _gamepadInputSource = GamepadInputSource.InputSystem;

    public GamepadStateComponent(Entity entity, IInputSystem inputSystem, IAssetStore assetStore) : base(entity)
    {
        _inputSystem = inputSystem;
        _assetStore = assetStore;
    }

    public TextRendererComponent? ConnectionStateLabel { get; set; }
    public TextRendererComponent? PacketNumberLabel { get; set; }
    public TextRendererComponent? VibrationLabel { get; set; }
    public TextRendererComponent? InputSourceLabel { get; set; }

    public SpriteRendererComponent? XboxGuideImage { get; set; }

    public SpriteRendererComponent? FaceBottomImage { get; set; }
    public SpriteRendererComponent? FaceRightImage { get; set; }
    public SpriteRendererComponent? FaceLeftImage { get; set; }
    public SpriteRendererComponent? FaceTopImage { get; set; }

    public SpriteRendererComponent? DPadUpImage { get; set; }
    public SpriteRendererComponent? DPadDownImage { get; set; }
    public SpriteRendererComponent? DPadLeftImage { get; set; }
    public SpriteRendererComponent? DPadRightImage { get; set; }

    public SpriteRendererComponent? StartImage { get; set; }
    public SpriteRendererComponent? BackImage { get; set; }

    public SpriteRendererComponent? LeftStickImage { get; set; }
    public Transform2DComponent? LeftStickTransform { get; set; }

    public SpriteRendererComponent? RightStickImage { get; set; }
    public Transform2DComponent? RightStickTransform { get; set; }

    public SpriteRendererComponent? LeftShoulderImage { get; set; }
    public SpriteRendererComponent? RightShoulderImage { get; set; }

    public SpriteRendererComponent? LeftTriggerHighImage { get; set; }
    public SpriteRendererComponent? LeftTriggerLowImage { get; set; }

    public SpriteRendererComponent? RightTriggerHighImage { get; set; }
    public SpriteRendererComponent? RightTriggerLowImage { get; set; }

    public override void OnStart()
    {
        _inputComponent = Entity.GetComponent<InputComponent>();
        _inputComponent.InputMapping = InputMapping.CreateBuilder()
            .MapAction("ToggleVibration", Key.M)
            .MapAction("ToggleInputSource", Key.I)
            .MapAction("Action.GamepadButton.FaceBottom", GamepadIndex.One, GamepadButton.FaceBottom)
            .MapAction("Action.GamepadButton.FaceRight", GamepadIndex.One, GamepadButton.FaceRight)
            .MapAction("Action.GamepadButton.FaceLeft", GamepadIndex.One, GamepadButton.FaceLeft)
            .MapAction("Action.GamepadButton.FaceTop", GamepadIndex.One, GamepadButton.FaceTop)
            .MapAction("Action.GamepadButton.DPadUp", GamepadIndex.One, GamepadButton.DPadUp)
            .MapAction("Action.GamepadButton.DPadDown", GamepadIndex.One, GamepadButton.DPadDown)
            .MapAction("Action.GamepadButton.DPadLeft", GamepadIndex.One, GamepadButton.DPadLeft)
            .MapAction("Action.GamepadButton.DPadRight", GamepadIndex.One, GamepadButton.DPadRight)
            .MapAction("Action.GamepadButton.Start", GamepadIndex.One, GamepadButton.Start)
            .MapAction("Action.GamepadButton.Back", GamepadIndex.One, GamepadButton.Back)
            .MapAction("Action.GamepadButton.LeftStick", GamepadIndex.One, GamepadButton.LeftStick)
            .MapAction("Action.GamepadButton.RightStick", GamepadIndex.One, GamepadButton.RightStick)
            .MapAction("Action.GamepadButton.LeftShoulder", GamepadIndex.One, GamepadButton.LeftShoulder)
            .MapAction("Action.GamepadButton.RightShoulder", GamepadIndex.One, GamepadButton.RightShoulder)
            .MapAxis("Axis.GamepadAxis.LeftStickX", GamepadIndex.One, GamepadAxis.LeftStickX, 1d)
            .MapAxis("Axis.GamepadAxis.LeftStickY", GamepadIndex.One, GamepadAxis.LeftStickY, 1d)
            .MapAxis("Axis.GamepadAxis.RightStickX", GamepadIndex.One, GamepadAxis.RightStickX, 1d)
            .MapAxis("Axis.GamepadAxis.RightStickY", GamepadIndex.One, GamepadAxis.RightStickY, 1d)
            .MapAxis("Axis.GamepadAxis.LeftTrigger", GamepadIndex.One, GamepadAxis.LeftTrigger, 1d)
            .MapAxis("Axis.GamepadAxis.RightTrigger", GamepadIndex.One, GamepadAxis.RightTrigger, 1d)
            .MapAction("Action.GamepadAxis.LeftStickX.Right", GamepadIndex.One, GamepadAxis.LeftStickX, 0.5)
            .MapAction("Action.GamepadAxis.LeftStickX.Left", GamepadIndex.One, GamepadAxis.LeftStickX, -0.5)
            .MapAction("Action.GamepadAxis.LeftStickY.Up", GamepadIndex.One, GamepadAxis.LeftStickY, 0.5)
            .MapAction("Action.GamepadAxis.LeftStickY.Down", GamepadIndex.One, GamepadAxis.LeftStickY, -0.5)
            .MapAction("Action.GamepadAxis.RightStickX.Right", GamepadIndex.One, GamepadAxis.RightStickX, 0.5)
            .MapAction("Action.GamepadAxis.RightStickX.Left", GamepadIndex.One, GamepadAxis.RightStickX, -0.5)
            .MapAction("Action.GamepadAxis.RightStickY.Up", GamepadIndex.One, GamepadAxis.RightStickY, 0.5)
            .MapAction("Action.GamepadAxis.RightStickY.Down", GamepadIndex.One, GamepadAxis.RightStickY, -0.5)
            .MapAction("Action.GamepadAxis.LeftTrigger", GamepadIndex.One, GamepadAxis.LeftTrigger, 0.5)
            .MapAction("Action.GamepadAxis.RightTrigger", GamepadIndex.One, GamepadAxis.RightTrigger, 0.5)
            .Build();
        _inputComponent.BindAction("ToggleVibration", () => { _vibrationEnabled = !_vibrationEnabled; });
        _inputComponent.BindAction("ToggleInputSource", () =>
        {
            _gamepadInputSource = _gamepadInputSource switch
            {
                GamepadInputSource.InputSystem => GamepadInputSource.InputComponent,
                GamepadInputSource.InputComponent => GamepadInputSource.InputMapping,
                GamepadInputSource.InputMapping => GamepadInputSource.InputMappingAxisToAction,
                GamepadInputSource.InputMappingAxisToAction => GamepadInputSource.InputSystem,
                _ => throw new InvalidOperationException("Invalid gamepad input source.")
            };
        });
    }

    public override void OnUpdate(in TimeStep timeStep)
    {
        if (ConnectionStateLabel is null) return;
        if (PacketNumberLabel is null) return;
        if (VibrationLabel is null) return;
        if (InputSourceLabel is null) return;

        if (XboxGuideImage is null) return;

        if (FaceBottomImage is null) return;
        if (FaceRightImage is null) return;
        if (FaceLeftImage is null) return;
        if (FaceTopImage is null) return;

        if (DPadUpImage is null) return;
        if (DPadDownImage is null) return;
        if (DPadLeftImage is null) return;
        if (DPadRightImage is null) return;

        if (StartImage is null) return;
        if (BackImage is null) return;

        if (LeftStickImage is null) return;
        if (LeftStickTransform is null) return;

        if (RightStickImage is null) return;
        if (RightStickTransform is null) return;

        if (LeftShoulderImage is null) return;
        if (RightShoulderImage is null) return;

        if (LeftTriggerHighImage is null) return;
        if (LeftTriggerLowImage is null) return;

        if (RightTriggerHighImage is null) return;
        if (RightTriggerLowImage is null) return;

        var gamepadState = _gamepadInputSource switch
        {
            GamepadInputSource.InputSystem => _inputSystem.GetGamepadState(GamepadIndex.One),
            GamepadInputSource.InputComponent => _inputComponent.HardwareInput.Gamepad1,
            GamepadInputSource.InputMapping => GetGamepadStateFromMappedInput(_inputComponent, false),
            GamepadInputSource.InputMappingAxisToAction => GetGamepadStateFromMappedInput(_inputComponent, true),
            _ => throw new InvalidOperationException("Invalid gamepad input source.")
        };

        ConnectionStateLabel.Text = gamepadState.IsConnected ? "Connected" : "Disconnected";
        PacketNumberLabel.Text = gamepadState.PacketNumber.ToString();
        VibrationLabel.Text = _vibrationEnabled ? "Enabled [LT]/[RT]" : "Disabled";
        InputSourceLabel.Text = _gamepadInputSource.ToString();

        XboxGuideImage.Opacity = gamepadState.IsConnected ? 1.0 : 0.5;

        FaceBottomImage.Sprite = gamepadState.ButtonFaceBottom
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("ce9750b2-c9b3-4e4a-8bfa-4ff1f2ed5e65"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("ea57a9e0-815e-4789-b48c-64b33e14c14f"));

        FaceRightImage.Sprite = gamepadState.ButtonFaceRight
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("3a9ff6f9-cecf-4f15-ad99-f6f557682f7a"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("e1761492-b779-4a4f-871e-188356feed46"));

        FaceLeftImage.Sprite = gamepadState.ButtonFaceLeft
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("a6d8b6f3-f246-42fe-9c14-25159614d5fb"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("c4949127-9b35-4b96-b80c-5bbbe7dd130b"));

        FaceTopImage.Sprite = gamepadState.ButtonFaceTop
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("1ae66fce-c0f9-474e-bddf-7718d24d219d"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("ef1ad0db-accb-4cf7-9612-faa854a17f2f"));

        DPadUpImage.Visible = gamepadState.ButtonDPadUp;
        DPadDownImage.Visible = gamepadState.ButtonDPadDown;
        DPadLeftImage.Visible = gamepadState.ButtonDPadLeft;
        DPadRightImage.Visible = gamepadState.ButtonDPadRight;

        StartImage.Sprite = gamepadState.ButtonStart
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("2581e31e-3aa7-449d-8c2f-9eda5619a4cc"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("35a90976-0ffc-4bfd-86b4-be05dcf13f1c"));

        BackImage.Sprite = gamepadState.ButtonBack
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("448abad2-aec2-4c23-977c-7db72df81394"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("78b192ed-8121-4b89-9d20-9c3708e1a9b1"));

        LeftStickImage.Sprite = gamepadState.ButtonLeftStick
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("f785cc71-7078-44da-b5df-0d59927e60b7"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("6cbfa428-2af1-4333-bbb6-95f301b18d5d"));
        LeftStickTransform.Translation = gamepadState.LeftStick * 25;

        RightStickImage.Sprite = gamepadState.ButtonRightStick
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("8e9efdfd-201d-40fe-a47a-a4c0f1b9bac4"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("05dd403a-ab7a-41dd-98ea-e60f7fc8673b"));
        RightStickTransform.Translation = gamepadState.RightStick * 25;

        LeftShoulderImage.Sprite = gamepadState.ButtonLeftShoulder
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("5f5e00ed-e738-4c05-82ff-d2f02b572678"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("d4bd8bc1-792a-4a33-9fe0-365982ec1658"));

        RightShoulderImage.Sprite = gamepadState.ButtonRightShoulder
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("a405c3be-9374-4295-aea8-afa00c822a1e"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("0913f7df-28a2-46f1-a950-3be2d40ec886"));

        LeftTriggerHighImage.Opacity = gamepadState.LeftTrigger;
        LeftTriggerLowImage.Opacity = 1 - gamepadState.LeftTrigger;

        RightTriggerHighImage.Opacity = gamepadState.RightTrigger;
        RightTriggerLowImage.Opacity = 1 - gamepadState.RightTrigger;

        if (gamepadState.IsConnected)
        {
            GamepadVibration vibration;
            if (_vibrationEnabled)
            {
                vibration = new GamepadVibration
                {
                    LeftMotorSpeed = gamepadState.LeftTrigger,
                    RightMotorSpeed = gamepadState.RightTrigger
                };
            }
            else
            {
                vibration = new GamepadVibration();
            }

            _inputSystem.SetGamepadVibration(GamepadIndex.One, vibration);
        }
    }

    private static GamepadState GetGamepadStateFromMappedInput(InputComponent inputComponent, bool axisToAction)
    {
        var buttons = GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.FaceBottom") ? GamepadButtons.FaceBottom : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.FaceRight") ? GamepadButtons.FaceRight : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.FaceLeft") ? GamepadButtons.FaceLeft : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.FaceTop") ? GamepadButtons.FaceTop : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.DPadUp") ? GamepadButtons.DPadUp : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.DPadDown") ? GamepadButtons.DPadDown : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.DPadLeft") ? GamepadButtons.DPadLeft : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.DPadRight") ? GamepadButtons.DPadRight : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.Start") ? GamepadButtons.Start : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.Back") ? GamepadButtons.Back : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.LeftStick") ? GamepadButtons.LeftStick : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.RightStick") ? GamepadButtons.RightStick : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.LeftShoulder") ? GamepadButtons.LeftShoulder : GamepadButtons.None;
        buttons |= inputComponent.GetActionState("Action.GamepadButton.RightShoulder") ? GamepadButtons.RightShoulder : GamepadButtons.None;

        return new GamepadState
        {
            Index = GamepadIndex.One,
            PacketNumber = inputComponent.HardwareInput.Gamepad1.PacketNumber,
            IsConnected = inputComponent.HardwareInput.Gamepad1.IsConnected,
            Buttons = buttons,
            LeftStick = axisToAction
                ? new Vector2(
                    inputComponent.GetActionState("Action.GamepadAxis.LeftStickX.Right")
                        ? 1
                        : inputComponent.GetActionState("Action.GamepadAxis.LeftStickX.Left")
                            ? -1
                            : 0,
                    inputComponent.GetActionState("Action.GamepadAxis.LeftStickY.Up")
                        ? 1
                        : inputComponent.GetActionState("Action.GamepadAxis.LeftStickY.Down")
                            ? -1
                            : 0
                ).Unit
                : new Vector2(
                    inputComponent.GetAxisState("Axis.GamepadAxis.LeftStickX"),
                    inputComponent.GetAxisState("Axis.GamepadAxis.LeftStickY")
                ),
            RightStick = axisToAction
                ? new Vector2(
                    inputComponent.GetActionState("Action.GamepadAxis.RightStickX.Right")
                        ? 1
                        : inputComponent.GetActionState("Action.GamepadAxis.RightStickX.Left")
                            ? -1
                            : 0,
                    inputComponent.GetActionState("Action.GamepadAxis.RightStickY.Up")
                        ? 1
                        : inputComponent.GetActionState("Action.GamepadAxis.RightStickY.Down")
                            ? -1
                            : 0
                ).Unit
                : new Vector2(
                    inputComponent.GetAxisState("Axis.GamepadAxis.RightStickX"),
                    inputComponent.GetAxisState("Axis.GamepadAxis.RightStickY")
                ),
            LeftTrigger = axisToAction
                ? inputComponent.GetActionState("Action.GamepadAxis.LeftTrigger") ? 1 : 0
                : inputComponent.GetAxisState("Axis.GamepadAxis.LeftTrigger"),
            RightTrigger = axisToAction
                ? inputComponent.GetActionState("Action.GamepadAxis.RightTrigger") ? 1 : 0
                : inputComponent.GetAxisState("Axis.GamepadAxis.RightTrigger")
        };
    }
}

internal sealed class GamepadStateComponentFactory : ComponentFactory<GamepadStateComponent>
{
    private readonly IInputSystem _inputSystem;
    private readonly IAssetStore _assetStore;

    public GamepadStateComponentFactory(IInputSystem inputSystem, IAssetStore assetStore)
    {
        _inputSystem = inputSystem;
        _assetStore = assetStore;
    }

    protected override GamepadStateComponent CreateComponent(Entity entity) => new(entity, _inputSystem, _assetStore);
}