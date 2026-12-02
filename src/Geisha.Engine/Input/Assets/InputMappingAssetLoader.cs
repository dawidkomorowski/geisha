using System;
using System.Collections.Immutable;
using Geisha.Engine.Core.Assets;
using Geisha.Engine.Core.FileSystem;
using Geisha.Engine.Input.Assets.Serialization;

namespace Geisha.Engine.Input.Assets;

internal sealed class InputMappingAssetLoader : IAssetLoader
{
    private readonly IFileSystem _fileSystem;

    public InputMappingAssetLoader(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public AssetType AssetType => InputAssetTypes.InputMapping;
    public Type AssetClassType { get; } = typeof(InputMapping);

    public object LoadAsset(AssetInfo assetInfo, IAssetStore assetStore)
    {
        using var fileStream = _fileSystem.GetFile(assetInfo.AssetFilePath).OpenRead();
        var assetData = AssetData.Load(fileStream);
        var inputMappingAssetContent = assetData.ReadJsonContent<InputMappingAssetContent>();

        if (inputMappingAssetContent.ActionMappings == null)
            throw new InvalidOperationException($"{nameof(InputMappingAssetContent)}.{nameof(InputMappingAssetContent.ActionMappings)} cannot be null.");
        if (inputMappingAssetContent.AxisMappings == null)
            throw new InvalidOperationException($"{nameof(InputMappingAssetContent)}.{nameof(InputMappingAssetContent.AxisMappings)} cannot be null.");

        var actionMappings = ImmutableArray.CreateBuilder<ActionMapping>();

        foreach (var (actionName, serializableHardwareActions) in inputMappingAssetContent.ActionMappings)
        {
            var hardwareActions = ImmutableArray.CreateBuilder<HardwareAction>();

            foreach (var serializableHardwareAction in serializableHardwareActions)
            {
                switch (serializableHardwareAction)
                {
                    case { Key: not null, MouseButton: null, ControllerIndex: null, ControllerButton: null, ControllerAxis: null }:
                    {
                        hardwareActions.Add(new HardwareAction
                        {
                            InputSource = InputSource.Create(serializableHardwareAction.Key.Value)
                        });
                        break;
                    }
                    case { Key: null, MouseButton: not null, ControllerIndex: null, ControllerButton: null, ControllerAxis: null }:
                    {
                        hardwareActions.Add(new HardwareAction
                        {
                            InputSource = InputSource.Create(serializableHardwareAction.MouseButton.Value)
                        });
                        break;
                    }
                    case { Key: null, MouseButton: null, ControllerIndex: not null, ControllerButton: not null, ControllerAxis: null }:
                    {
                        hardwareActions.Add(new HardwareAction
                        {
                            InputSource = InputSource.Create(
                                serializableHardwareAction.ControllerIndex.Value,
                                serializableHardwareAction.ControllerButton.Value
                            )
                        });
                        break;
                    }
                    case { Key: null, MouseButton: null, ControllerIndex: not null, ControllerButton: null, ControllerAxis: not null }:
                    {
                        hardwareActions.Add(new HardwareAction
                        {
                            InputSource = InputSource.Create(
                                serializableHardwareAction.ControllerIndex.Value,
                                serializableHardwareAction.ControllerAxis.Value
                            ),
                            Threshold = serializableHardwareAction.Threshold ?? 0d
                        });
                        break;
                    }
                    default:
                        throw new InvalidOperationException("Hardware action must specify exactly one input device key, button or axis.");
                }
            }

            actionMappings.Add(new ActionMapping
            {
                ActionName = actionName,
                HardwareActions = hardwareActions.ToImmutable()
            });
        }

        var axisMappings = ImmutableArray.CreateBuilder<AxisMapping>();

        foreach (var (axisName, serializableHardwareAxes) in inputMappingAssetContent.AxisMappings)
        {
            var hardwareAxes = ImmutableArray.CreateBuilder<HardwareAxis>();

            foreach (var serializableHardwareAxis in serializableHardwareAxes)
            {
                switch (serializableHardwareAxis)
                {
                    case { Key: not null, MouseAxis: null, ControllerIndex: null, ControllerAxis: null }:
                    {
                        hardwareAxes.Add(new HardwareAxis
                        {
                            InputSource = InputSource.Create(serializableHardwareAxis.Key.Value),
                            Scale = serializableHardwareAxis.Scale
                        });
                        break;
                    }
                    case { Key: null, MouseAxis: not null, ControllerIndex: null, ControllerAxis: null }:
                    {
                        hardwareAxes.Add(new HardwareAxis
                        {
                            InputSource = InputSource.Create(serializableHardwareAxis.MouseAxis.Value),
                            Scale = serializableHardwareAxis.Scale
                        });
                        break;
                    }
                    case { Key: null, MouseAxis: null, ControllerIndex: not null, ControllerAxis: not null }:
                    {
                        hardwareAxes.Add(new HardwareAxis
                        {
                            InputSource = InputSource.Create
                            (
                                serializableHardwareAxis.ControllerIndex.Value,
                                serializableHardwareAxis.ControllerAxis.Value
                            ),
                            Scale = serializableHardwareAxis.Scale
                        });
                        break;
                    }
                    default:
                        throw new InvalidOperationException("Hardware axis must specify exactly one input device key or axis.");
                }
            }

            axisMappings.Add(new AxisMapping
            {
                AxisName = axisName,
                HardwareAxes = hardwareAxes.ToImmutable()
            });
        }

        return new InputMapping
        {
            ActionMappings = actionMappings.ToImmutable(),
            AxisMappings = axisMappings.ToImmutable()
        };
    }

    public void UnloadAsset(object asset)
    {
    }
}