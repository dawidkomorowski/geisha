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

    public ControllerState GetControllerState(ControllerIndex controllerIndex) => _hardwareInput.GetControllerState(controllerIndex);

    public void SetControllerVibration(ControllerIndex controllerIndex, Vibration vibration) =>
        _inputBackend.SetControllerVibration(controllerIndex, vibration);

    #endregion

    #region Implementation of IInputGameLoopStep

    public void ProcessInput()
    {
        var keyboardInput = _inputBackend.GetKeyboardInput();
        var mouseInput = _inputBackend.GetMouseInput();
        var controllerState1 = _inputBackend.GetControllerState(ControllerIndex.One);
        var controllerState2 = _inputBackend.GetControllerState(ControllerIndex.Two);
        var controllerState3 = _inputBackend.GetControllerState(ControllerIndex.Three);
        var controllerState4 = _inputBackend.GetControllerState(ControllerIndex.Four);

        _hardwareInput = new HardwareInput
        {
            KeyboardInput = keyboardInput,
            MouseInput = mouseInput,
            Controller1 = controllerState1,
            Controller2 = controllerState2,
            Controller3 = controllerState3,
            Controller4 = controllerState4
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
                    _ => throw new InvalidOperationException() // TODO: Use unreachable exception?
                };
            case InputSource.InputKind.ControllerButton:
            {
                var (index, button) = inputSource.AsControllerButton();
                return hardwareInput.GetControllerState(index)[button];
            }
            case InputSource.InputKind.ControllerAxis:
            {
                var (index, axis) = inputSource.AsControllerAxis();
                var controllerState = hardwareInput.GetControllerState(index);
                return axis switch
                {
                    ControllerAxis.LeftStickX => AxisStateToActionState(controllerState.LeftStick.X, hardwareAction.Threshold),
                    ControllerAxis.LeftStickY => AxisStateToActionState(controllerState.LeftStick.Y, hardwareAction.Threshold),
                    ControllerAxis.RightStickX => AxisStateToActionState(controllerState.RightStick.X, hardwareAction.Threshold),
                    ControllerAxis.RightStickY => AxisStateToActionState(controllerState.RightStick.Y, hardwareAction.Threshold),
                    ControllerAxis.LeftTrigger => AxisStateToActionState(controllerState.LeftTrigger, hardwareAction.Threshold),
                    ControllerAxis.RightTrigger => AxisStateToActionState(controllerState.RightTrigger, hardwareAction.Threshold),
                    _ => throw new InvalidOperationException() // TODO: Use unreachable exception?
                };
            }
            case InputSource.InputKind.MouseAxis:
            default:
                throw new InvalidOperationException($"Unexpected {nameof(InputSource.InputKind)}: {inputSource.Kind}");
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
                    _ => throw new InvalidOperationException() // TODO: Use unreachable exception?
                };
            case InputSource.InputKind.ControllerAxis:
                var (index, axis) = inputSource.AsControllerAxis();
                var controllerState = hardwareInput.GetControllerState(index);
                return axis switch
                {
                    ControllerAxis.LeftStickX => controllerState.LeftStick.X,
                    ControllerAxis.LeftStickY => controllerState.LeftStick.Y,
                    ControllerAxis.RightStickX => controllerState.RightStick.X,
                    ControllerAxis.RightStickY => controllerState.RightStick.Y,
                    ControllerAxis.LeftTrigger => controllerState.LeftTrigger,
                    ControllerAxis.RightTrigger => controllerState.RightTrigger,
                    _ => throw new InvalidOperationException() // TODO: Use unreachable exception?
                };
            case InputSource.InputKind.MouseButton:
            case InputSource.InputKind.ControllerButton:
            default:
                throw new InvalidOperationException($"Unexpected {nameof(InputSource.InputKind)}: {inputSource.Kind}");
        }
    }

    #endregion
}