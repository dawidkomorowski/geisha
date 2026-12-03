using System;
using Geisha.Engine.Core;
using Geisha.Engine.Core.Assets;
using Geisha.Engine.Core.Components;
using Geisha.Engine.Core.Math;
using Geisha.Engine.Core.SceneModel;
using Geisha.Engine.Input;
using Geisha.Engine.Rendering;
using Geisha.Engine.Rendering.Components;

namespace Sandbox.GamepadController;

internal sealed class ControllerStateComponent : BehaviorComponent
{
    private readonly IInputSystem _inputSystem;
    private readonly IAssetStore _assetStore;

    private InputComponent _inputComponent = null!;
    private bool _vibrationEnabled = false;

    private enum ControllerInputSource
    {
        InputSystem,
        InputComponent,
        InputMapping,
        InputMappingAxisToAction
    }

    private ControllerInputSource _controllerInputSource = ControllerInputSource.InputSystem;

    public ControllerStateComponent(Entity entity, IInputSystem inputSystem, IAssetStore assetStore) : base(entity)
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
            .MapAction("Action.ControllerButton.FaceBottom", ControllerIndex.One, ControllerButton.FaceBottom)
            .MapAction("Action.ControllerButton.FaceRight", ControllerIndex.One, ControllerButton.FaceRight)
            .MapAction("Action.ControllerButton.FaceLeft", ControllerIndex.One, ControllerButton.FaceLeft)
            .MapAction("Action.ControllerButton.FaceTop", ControllerIndex.One, ControllerButton.FaceTop)
            .MapAction("Action.ControllerButton.DPadUp", ControllerIndex.One, ControllerButton.DPadUp)
            .MapAction("Action.ControllerButton.DPadDown", ControllerIndex.One, ControllerButton.DPadDown)
            .MapAction("Action.ControllerButton.DPadLeft", ControllerIndex.One, ControllerButton.DPadLeft)
            .MapAction("Action.ControllerButton.DPadRight", ControllerIndex.One, ControllerButton.DPadRight)
            .MapAction("Action.ControllerButton.Start", ControllerIndex.One, ControllerButton.Start)
            .MapAction("Action.ControllerButton.Back", ControllerIndex.One, ControllerButton.Back)
            .MapAction("Action.ControllerButton.LeftStick", ControllerIndex.One, ControllerButton.LeftStick)
            .MapAction("Action.ControllerButton.RightStick", ControllerIndex.One, ControllerButton.RightStick)
            .MapAction("Action.ControllerButton.LeftShoulder", ControllerIndex.One, ControllerButton.LeftShoulder)
            .MapAction("Action.ControllerButton.RightShoulder", ControllerIndex.One, ControllerButton.RightShoulder)
            .MapAxis("Axis.ControllerAxis.LeftStickX", ControllerIndex.One, ControllerAxis.LeftStickX, 1d)
            .MapAxis("Axis.ControllerAxis.LeftStickY", ControllerIndex.One, ControllerAxis.LeftStickY, 1d)
            .MapAxis("Axis.ControllerAxis.RightStickX", ControllerIndex.One, ControllerAxis.RightStickX, 1d)
            .MapAxis("Axis.ControllerAxis.RightStickY", ControllerIndex.One, ControllerAxis.RightStickY, 1d)
            .MapAxis("Axis.ControllerAxis.LeftTrigger", ControllerIndex.One, ControllerAxis.LeftTrigger, 1d)
            .MapAxis("Axis.ControllerAxis.RightTrigger", ControllerIndex.One, ControllerAxis.RightTrigger, 1d)
            .MapAction("Action.ControllerAxis.LeftStickX.Right", ControllerIndex.One, ControllerAxis.LeftStickX, 0.5)
            .MapAction("Action.ControllerAxis.LeftStickX.Left", ControllerIndex.One, ControllerAxis.LeftStickX, -0.5)
            .MapAction("Action.ControllerAxis.LeftStickY.Up", ControllerIndex.One, ControllerAxis.LeftStickY, 0.5)
            .MapAction("Action.ControllerAxis.LeftStickY.Down", ControllerIndex.One, ControllerAxis.LeftStickY, -0.5)
            .MapAction("Action.ControllerAxis.RightStickX.Right", ControllerIndex.One, ControllerAxis.RightStickX, 0.5)
            .MapAction("Action.ControllerAxis.RightStickX.Left", ControllerIndex.One, ControllerAxis.RightStickX, -0.5)
            .MapAction("Action.ControllerAxis.RightStickY.Up", ControllerIndex.One, ControllerAxis.RightStickY, 0.5)
            .MapAction("Action.ControllerAxis.RightStickY.Down", ControllerIndex.One, ControllerAxis.RightStickY, -0.5)
            .MapAction("Action.ControllerAxis.LeftTrigger", ControllerIndex.One, ControllerAxis.LeftTrigger, 0.5)
            .MapAction("Action.ControllerAxis.RightTrigger", ControllerIndex.One, ControllerAxis.RightTrigger, 0.5)
            .Build();
        _inputComponent.BindAction("ToggleVibration", () => { _vibrationEnabled = !_vibrationEnabled; });
        _inputComponent.BindAction("ToggleInputSource", () =>
        {
            _controllerInputSource = _controllerInputSource switch
            {
                ControllerInputSource.InputSystem => ControllerInputSource.InputComponent,
                ControllerInputSource.InputComponent => ControllerInputSource.InputMapping,
                ControllerInputSource.InputMapping => ControllerInputSource.InputMappingAxisToAction,
                ControllerInputSource.InputMappingAxisToAction => ControllerInputSource.InputSystem,
                _ => throw new InvalidOperationException("Invalid controller input source.")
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

        var controllerState = _controllerInputSource switch
        {
            ControllerInputSource.InputSystem => _inputSystem.GetControllerState(ControllerIndex.One),
            ControllerInputSource.InputComponent => _inputComponent.HardwareInput.Controller1,
            ControllerInputSource.InputMapping => GetControllerStateFromMappedInput(_inputComponent, false),
            ControllerInputSource.InputMappingAxisToAction => GetControllerStateFromMappedInput(_inputComponent, true),
            _ => throw new InvalidOperationException("Invalid controller input source.")
        };

        ConnectionStateLabel.Text = controllerState.IsConnected ? "Connected" : "Disconnected";
        PacketNumberLabel.Text = controllerState.PacketNumber.ToString();
        VibrationLabel.Text = _vibrationEnabled ? "Enabled [LT]/[RT]" : "Disabled";
        InputSourceLabel.Text = _controllerInputSource.ToString();

        XboxGuideImage.Opacity = controllerState.IsConnected ? 1.0 : 0.5;

        FaceBottomImage.Sprite = controllerState.ButtonFaceBottom
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("ce9750b2-c9b3-4e4a-8bfa-4ff1f2ed5e65"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("ea57a9e0-815e-4789-b48c-64b33e14c14f"));

        FaceRightImage.Sprite = controllerState.ButtonFaceRight
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("3a9ff6f9-cecf-4f15-ad99-f6f557682f7a"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("e1761492-b779-4a4f-871e-188356feed46"));

        FaceLeftImage.Sprite = controllerState.ButtonFaceLeft
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("a6d8b6f3-f246-42fe-9c14-25159614d5fb"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("c4949127-9b35-4b96-b80c-5bbbe7dd130b"));

        FaceTopImage.Sprite = controllerState.ButtonFaceTop
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("1ae66fce-c0f9-474e-bddf-7718d24d219d"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("ef1ad0db-accb-4cf7-9612-faa854a17f2f"));

        DPadUpImage.Visible = controllerState.ButtonDPadUp;
        DPadDownImage.Visible = controllerState.ButtonDPadDown;
        DPadLeftImage.Visible = controllerState.ButtonDPadLeft;
        DPadRightImage.Visible = controllerState.ButtonDPadRight;

        StartImage.Sprite = controllerState.ButtonStart
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("2581e31e-3aa7-449d-8c2f-9eda5619a4cc"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("35a90976-0ffc-4bfd-86b4-be05dcf13f1c"));

        BackImage.Sprite = controllerState.ButtonBack
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("448abad2-aec2-4c23-977c-7db72df81394"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("78b192ed-8121-4b89-9d20-9c3708e1a9b1"));

        LeftStickImage.Sprite = controllerState.ButtonLeftStick
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("f785cc71-7078-44da-b5df-0d59927e60b7"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("6cbfa428-2af1-4333-bbb6-95f301b18d5d"));
        LeftStickTransform.Translation = controllerState.LeftStick * 25;

        RightStickImage.Sprite = controllerState.ButtonRightStick
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("8e9efdfd-201d-40fe-a47a-a4c0f1b9bac4"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("05dd403a-ab7a-41dd-98ea-e60f7fc8673b"));
        RightStickTransform.Translation = controllerState.RightStick * 25;

        LeftShoulderImage.Sprite = controllerState.ButtonLeftShoulder
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("5f5e00ed-e738-4c05-82ff-d2f02b572678"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("d4bd8bc1-792a-4a33-9fe0-365982ec1658"));

        RightShoulderImage.Sprite = controllerState.ButtonRightShoulder
            ? _assetStore.GetAsset<Sprite>(AssetId.Parse("a405c3be-9374-4295-aea8-afa00c822a1e"))
            : _assetStore.GetAsset<Sprite>(AssetId.Parse("0913f7df-28a2-46f1-a950-3be2d40ec886"));

        LeftTriggerHighImage.Opacity = controllerState.LeftTrigger;
        LeftTriggerLowImage.Opacity = 1 - controllerState.LeftTrigger;

        RightTriggerHighImage.Opacity = controllerState.RightTrigger;
        RightTriggerLowImage.Opacity = 1 - controllerState.RightTrigger;

        if (controllerState.IsConnected)
        {
            Vibration vibration;
            if (_vibrationEnabled)
            {
                vibration = new Vibration
                {
                    LeftMotorSpeed = controllerState.LeftTrigger,
                    RightMotorSpeed = controllerState.RightTrigger
                };
            }
            else
            {
                vibration = new Vibration();
            }

            _inputSystem.SetControllerVibration(ControllerIndex.One, vibration);
        }
    }

    private static ControllerState GetControllerStateFromMappedInput(InputComponent inputComponent, bool axisToAction)
    {
        var buttons = ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.FaceBottom") ? ControllerButtons.FaceBottom : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.FaceRight") ? ControllerButtons.FaceRight : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.FaceLeft") ? ControllerButtons.FaceLeft : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.FaceTop") ? ControllerButtons.FaceTop : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.DPadUp") ? ControllerButtons.DPadUp : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.DPadDown") ? ControllerButtons.DPadDown : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.DPadLeft") ? ControllerButtons.DPadLeft : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.DPadRight") ? ControllerButtons.DPadRight : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.Start") ? ControllerButtons.Start : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.Back") ? ControllerButtons.Back : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.LeftStick") ? ControllerButtons.LeftStick : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.RightStick") ? ControllerButtons.RightStick : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.LeftShoulder") ? ControllerButtons.LeftShoulder : ControllerButtons.None;
        buttons |= inputComponent.GetActionState("Action.ControllerButton.RightShoulder") ? ControllerButtons.RightShoulder : ControllerButtons.None;

        return new ControllerState
        {
            Index = ControllerIndex.One,
            PacketNumber = inputComponent.HardwareInput.Controller1.PacketNumber,
            IsConnected = inputComponent.HardwareInput.Controller1.IsConnected,
            Buttons = buttons,
            LeftStick = axisToAction
                ? new Vector2(
                    inputComponent.GetActionState("Action.ControllerAxis.LeftStickX.Right")
                        ? 1
                        : inputComponent.GetActionState("Action.ControllerAxis.LeftStickX.Left")
                            ? -1
                            : 0,
                    inputComponent.GetActionState("Action.ControllerAxis.LeftStickY.Up")
                        ? 1
                        : inputComponent.GetActionState("Action.ControllerAxis.LeftStickY.Down")
                            ? -1
                            : 0
                ).Unit
                : new Vector2(
                    inputComponent.GetAxisState("Axis.ControllerAxis.LeftStickX"),
                    inputComponent.GetAxisState("Axis.ControllerAxis.LeftStickY")
                ),
            RightStick = axisToAction
                ? new Vector2(
                    inputComponent.GetActionState("Action.ControllerAxis.RightStickX.Right")
                        ? 1
                        : inputComponent.GetActionState("Action.ControllerAxis.RightStickX.Left")
                            ? -1
                            : 0,
                    inputComponent.GetActionState("Action.ControllerAxis.RightStickY.Up")
                        ? 1
                        : inputComponent.GetActionState("Action.ControllerAxis.RightStickY.Down")
                            ? -1
                            : 0
                ).Unit
                : new Vector2(
                    inputComponent.GetAxisState("Axis.ControllerAxis.RightStickX"),
                    inputComponent.GetAxisState("Axis.ControllerAxis.RightStickY")
                ),
            LeftTrigger = axisToAction
                ? inputComponent.GetActionState("Action.ControllerAxis.LeftTrigger") ? 1 : 0
                : inputComponent.GetAxisState("Axis.ControllerAxis.LeftTrigger"),
            RightTrigger = axisToAction
                ? inputComponent.GetActionState("Action.ControllerAxis.RightTrigger") ? 1 : 0
                : inputComponent.GetAxisState("Axis.ControllerAxis.RightTrigger")
        };
    }
}

internal sealed class ControllerStateComponentFactory : ComponentFactory<ControllerStateComponent>
{
    private readonly IInputSystem _inputSystem;
    private readonly IAssetStore _assetStore;

    public ControllerStateComponentFactory(IInputSystem inputSystem, IAssetStore assetStore)
    {
        _inputSystem = inputSystem;
        _assetStore = assetStore;
    }

    protected override ControllerStateComponent CreateComponent(Entity entity) => new(entity, _inputSystem, _assetStore);
}