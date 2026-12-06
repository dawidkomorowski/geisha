using System;
using System.Collections.Generic;
using System.Diagnostics;
using Geisha.Engine.Core.GameLoop;
using Geisha.Engine.Core.SceneModel;
using Geisha.Engine.Input.Backend;

namespace Geisha.Engine.Input;

internal sealed class InputSystem : IInputSystem, IInputGameLoopStep, ISceneObserver
{
    private readonly IInputBackend _inputBackend;
    private readonly List<InputComponent> _inputComponents = new();
    private HardwareInput _hardwareInput = HardwareInput.Empty;

    public InputSystem(IInputBackend inputBackend)
    {
        _inputBackend = inputBackend;
    }


    #region Implementation of IInputSystem

    public bool UseDefaultDeadZones
    {
        get => _inputBackend.UseDefaultDeadZones;
        set => _inputBackend.UseDefaultDeadZones = value;
    }

    public HardwareInput GetHardwareInput() => _hardwareInput;

    public GamepadState GetGamepadState(GamepadIndex gamepadIndex) => _hardwareInput.GetGamepadState(gamepadIndex);

    public void SetGamepadVibration(GamepadIndex gamepadIndex, GamepadVibration vibration) =>
        _inputBackend.SetGamepadVibration(gamepadIndex, vibration);

    #endregion

    #region Implementation of IInputGameLoopStep

    public void ProcessInput()
    {
        var keyboardInput = _inputBackend.GetKeyboardInput();
        var mouseInput = _inputBackend.GetMouseInput();
        var gamepadState1 = _inputBackend.GetGamepadState(GamepadIndex.One);
        var gamepadState2 = _inputBackend.GetGamepadState(GamepadIndex.Two);
        var gamepadState3 = _inputBackend.GetGamepadState(GamepadIndex.Three);
        var gamepadState4 = _inputBackend.GetGamepadState(GamepadIndex.Four);

        _hardwareInput = new HardwareInput
        {
            KeyboardInput = keyboardInput,
            MouseInput = mouseInput,
            Gamepad1 = gamepadState1,
            Gamepad2 = gamepadState2,
            Gamepad3 = gamepadState3,
            Gamepad4 = gamepadState4
        };

        foreach (var inputComponent in _inputComponents)
        {
            if (!inputComponent.Enabled) continue;

            inputComponent.HardwareInput = _hardwareInput;

            HandleActionMappings(inputComponent);
            HandleAxisMappings(inputComponent);
        }
    }

    #endregion

    #region Implementation of ISceneObserver

    public void OnEntityCreated(Entity entity)
    {
    }

    public void OnEntityRemoved(Entity entity)
    {
    }

    public void OnEntityParentChanged(Entity entity, Entity? oldParent, Entity? newParent)
    {
    }

    public void OnComponentCreated(Component component)
    {
        if (component is InputComponent inputComponent)
        {
            _inputComponents.Add(inputComponent);
        }
    }

    public void OnComponentRemoved(Component component)
    {
        if (component is InputComponent inputComponent)
        {
            _inputComponents.Remove(inputComponent);
        }
    }

    #endregion

    private static double ActionStateToAxisState(bool actionState) => actionState ? 1 : 0;

    private static bool AxisStateToActionState(double axisState, double threshold) =>
        double.IsNegative(threshold) ? axisState <= threshold : axisState >= threshold;

    #region Action mapping handling

    private static void HandleActionMappings(InputComponent inputComponent)
    {
        if (inputComponent.InputMapping == null) return;

        if (!inputComponent.HasActionStatesInitialized)
        {
            InitializeActionStates(inputComponent);
            inputComponent.HasActionStatesInitialized = true;
            return;
        }

        var actionMappings = inputComponent.InputMapping.ActionMappings;

        foreach (var actionMapping in actionMappings)
        {
            var actionName = actionMapping.ActionName;
            var previousState = inputComponent.ActionStates[actionName];
            var currentState = false;

            foreach (var hardwareAction in actionMapping.HardwareActions)
            {
                currentState = ComputeState(inputComponent.HardwareInput, hardwareAction);
                inputComponent.ActionStates[actionName] = currentState;
                if (currentState) break;
            }

            if (!previousState && currentState)
            {
                if (inputComponent.ActionBindings.TryGetValue(actionName, out var binding))
                {
                    binding();
                }
            }
        }
    }

    private static void InitializeActionStates(InputComponent inputComponent)
    {
        Debug.Assert(inputComponent.InputMapping != null, "inputComponent.InputMapping != null");
        var actionMappings = inputComponent.InputMapping.ActionMappings;

        foreach (var actionMapping in actionMappings)
        {
            var actionName = actionMapping.ActionName;

            foreach (var hardwareAction in actionMapping.HardwareActions)
            {
                var state = ComputeState(inputComponent.HardwareInput, hardwareAction);
                inputComponent.ActionStates[actionName] = state;
                if (state) break;
            }
        }
    }

    private static bool ComputeState(HardwareInput hardwareInput, HardwareAction hardwareAction)
    {
        var inputSource = hardwareAction.InputSource;
        switch (inputSource.Kind)
        {
            case InputSource.InputKind.KeyboardKey:
                return hardwareInput.KeyboardInput[inputSource.AsKeyboardKey()];
            case InputSource.InputKind.MouseButton:
                return inputSource.AsMouseButton() switch
                {
                    MouseButton.Left => hardwareInput.MouseInput.LeftButton,
                    MouseButton.Middle => hardwareInput.MouseInput.MiddleButton,
                    MouseButton.Right => hardwareInput.MouseInput.RightButton,
                    MouseButton.XButton1 => hardwareInput.MouseInput.XButton1,
                    MouseButton.XButton2 => hardwareInput.MouseInput.XButton2,
                    var invalidMouseButton => throw new InvalidOperationException($"Unexpected {nameof(MouseButton)}: {invalidMouseButton}.")
                };
            case InputSource.InputKind.GamepadButton:
            {
                var (index, button) = inputSource.AsGamepadButton();
                return hardwareInput.GetGamepadState(index)[button];
            }
            case InputSource.InputKind.GamepadAxis:
            {
                var (index, axis) = inputSource.AsGamepadAxis();
                var gamepadState = hardwareInput.GetGamepadState(index);
                return axis switch
                {
                    GamepadAxis.LeftStickX => AxisStateToActionState(gamepadState.LeftStick.X, hardwareAction.Threshold),
                    GamepadAxis.LeftStickY => AxisStateToActionState(gamepadState.LeftStick.Y, hardwareAction.Threshold),
                    GamepadAxis.RightStickX => AxisStateToActionState(gamepadState.RightStick.X, hardwareAction.Threshold),
                    GamepadAxis.RightStickY => AxisStateToActionState(gamepadState.RightStick.Y, hardwareAction.Threshold),
                    GamepadAxis.LeftTrigger => AxisStateToActionState(gamepadState.LeftTrigger, hardwareAction.Threshold),
                    GamepadAxis.RightTrigger => AxisStateToActionState(gamepadState.RightTrigger, hardwareAction.Threshold),
                    _ => throw new InvalidOperationException($"Unexpected {nameof(GamepadAxis)}: {axis}.")
                };
            }
            case InputSource.InputKind.MouseAxis:
            default:
                throw new InvalidOperationException($"Unexpected {nameof(InputSource.InputKind)}: {inputSource.Kind}.");
        }
    }

    #endregion

    #region Axis mapping handling

    private static void HandleAxisMappings(InputComponent inputComponent)
    {
        if (inputComponent.InputMapping == null) return;

        var axisMappings = inputComponent.InputMapping.AxisMappings;

        foreach (var axisMapping in axisMappings)
        {
            var axisName = axisMapping.AxisName;
            var currentState = 0d;

            foreach (var hardwareAxis in axisMapping.HardwareAxes)
            {
                var state = ComputeState(inputComponent.HardwareInput, hardwareAxis);
                currentState += state * hardwareAxis.Scale;
            }

            inputComponent.AxisStates[axisName] = currentState;

            if (inputComponent.AxisBindings.TryGetValue(axisName, out var binding))
            {
                binding(currentState);
            }
        }
    }

    private static double ComputeState(HardwareInput hardwareInput, HardwareAxis hardwareAxis)
    {
        var inputSource = hardwareAxis.InputSource;
        switch (inputSource.Kind)
        {
            case InputSource.InputKind.KeyboardKey:
                return ActionStateToAxisState(hardwareInput.KeyboardInput[inputSource.AsKeyboardKey()]);
            case InputSource.InputKind.MouseAxis:
                return inputSource.AsMouseAxis() switch
                {
                    MouseAxis.X => hardwareInput.MouseInput.PositionDelta.X,
                    MouseAxis.Y => -hardwareInput.MouseInput.PositionDelta.Y,
                    var invalidMouseAxis => throw new InvalidOperationException($"Unexpected {nameof(MouseAxis)}: {invalidMouseAxis}.")
                };
            case InputSource.InputKind.GamepadAxis:
                var (index, axis) = inputSource.AsGamepadAxis();
                var gamepadState = hardwareInput.GetGamepadState(index);
                return axis switch
                {
                    GamepadAxis.LeftStickX => gamepadState.LeftStick.X,
                    GamepadAxis.LeftStickY => gamepadState.LeftStick.Y,
                    GamepadAxis.RightStickX => gamepadState.RightStick.X,
                    GamepadAxis.RightStickY => gamepadState.RightStick.Y,
                    GamepadAxis.LeftTrigger => gamepadState.LeftTrigger,
                    GamepadAxis.RightTrigger => gamepadState.RightTrigger,
                    _ => throw new InvalidOperationException($"Unexpected {nameof(GamepadAxis)}: {axis}.")
                };
            case InputSource.InputKind.MouseButton:
            case InputSource.InputKind.GamepadButton:
            default:
                throw new InvalidOperationException($"Unexpected {nameof(InputSource.InputKind)}: {inputSource.Kind}.");
        }
    }

    #endregion
}