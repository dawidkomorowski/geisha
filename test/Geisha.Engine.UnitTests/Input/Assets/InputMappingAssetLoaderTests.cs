using System;
using System.Collections.Generic;
using System.IO;
using Geisha.Engine.Core.Assets;
using Geisha.Engine.Core.FileSystem;
using Geisha.Engine.Input;
using Geisha.Engine.Input.Assets;
using Geisha.Engine.Input.Assets.Serialization;
using NSubstitute;
using NUnit.Framework;

namespace Geisha.Engine.UnitTests.Input.Assets;

[TestFixture]
public class InputMappingAssetLoaderTests
{
    private IFileSystem _fileSystem = null!;
    private IAssetStore _assetStore = null!;

    [SetUp]
    public void SetUp()
    {
        _fileSystem = Substitute.For<IFileSystem>();
        _assetStore = Substitute.For<IAssetStore>();
    }

    #region Load throws exception test cases

    private static IEnumerable<TestCaseData> LoadThrowsExceptionTestCases => new[]
    {
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Invalid Action"] = new[]
                    {
                        new SerializableHardwareAction()
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            }
        ).SetName("Hardware action does not specify input device."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Invalid Action"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            Key = Key.Space,
                            MouseButton = MouseButton.Left
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            }
        ).SetName("Hardware action specifies multiple input devices [Key, MouseButton]."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Invalid Action"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            Key = Key.Space,
                            GamepadButton = GamepadButton.FaceBottom
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            }
        ).SetName("Hardware action specifies multiple input devices [Key, GamepadButton]."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Invalid Action"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            Key = Key.Space,
                            GamepadAxis = GamepadAxis.RightTrigger
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            }
        ).SetName("Hardware action specifies multiple input devices [Key, GamepadAxis]."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Invalid Action"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            MouseButton = MouseButton.Left,
                            GamepadButton = GamepadButton.FaceBottom
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            }
        ).SetName("Hardware action specifies multiple input devices [MouseButton, GamepadButton]."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Invalid Action"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            MouseButton = MouseButton.Left,
                            GamepadAxis = GamepadAxis.RightTrigger
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            }
        ).SetName("Hardware action specifies multiple input devices [MouseButton, GamepadAxis]."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Invalid Action"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            GamepadIndex = GamepadIndex.One,
                            GamepadButton = GamepadButton.FaceBottom,
                            GamepadAxis = GamepadAxis.RightTrigger
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            }
        ).SetName("Hardware action specifies multiple input devices [GamepadButton, GamepadAxis]."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Invalid Action"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            GamepadButton = GamepadButton.FaceBottom
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            }
        ).SetName("Hardware action specifies GamepadButton without GamepadIndex."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Invalid Action"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            GamepadAxis = GamepadAxis.RightTrigger
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            }
        ).SetName("Hardware action specifies GamepadAxis without GamepadIndex."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Invalid Axis"] = new[]
                    {
                        new SerializableHardwareAxis()
                    }
                }
            }
        ).SetName("Hardware axis does not specify input device."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Invalid Axis"] = new[]
                    {
                        new SerializableHardwareAxis
                        {
                            Key = Key.Up,
                            MouseAxis = MouseAxis.X
                        }
                    }
                }
            }
        ).SetName("Hardware axis specifies multiple input devices [Key, MouseAxis]."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Invalid Axis"] = new[]
                    {
                        new SerializableHardwareAxis
                        {
                            Key = Key.Up,
                            GamepadAxis = GamepadAxis.RightTrigger
                        }
                    }
                }
            }
        ).SetName("Hardware axis specifies multiple input devices [Key, GamepadAxis]."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Invalid Axis"] = new[]
                    {
                        new SerializableHardwareAxis
                        {
                            MouseAxis = MouseAxis.X,
                            GamepadAxis = GamepadAxis.RightTrigger
                        }
                    }
                }
            }
        ).SetName("Hardware axis specifies multiple input devices [MouseAxis, GamepadAxis]."),
        new TestCaseData(
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Invalid Axis"] = new[]
                    {
                        new SerializableHardwareAxis
                        {
                            GamepadAxis = GamepadAxis.RightTrigger
                        }
                    }
                }
            }
        ).SetName("Hardware axis specifies GamepadAxis without GamepadIndex.")
    };

    [TestCaseSource(nameof(LoadThrowsExceptionTestCases))]
    public void LoadAsset_ThrowsException_WhenFileContentIsInvalid(InputMappingAssetContent inputMappingAssetContent)
    {
        // Arrange
        const string assetFilePath = "input mapping file path";

        var assetInfo = new AssetInfo(AssetId.CreateUnique(), InputAssetTypes.InputMapping, assetFilePath);
        var assetData = AssetData.CreateWithJsonContent(assetInfo.AssetId, assetInfo.AssetType, inputMappingAssetContent);
        using var memoryStream = new MemoryStream();
        assetData.Save(memoryStream);
        memoryStream.Position = 0;

        var file = Substitute.For<IFile>();
        file.OpenRead().Returns(memoryStream);
        _fileSystem.GetFile(assetFilePath).Returns(file);

        var inputMappingAssetLoader = new InputMappingAssetLoader(_fileSystem);

        // Act
        // Assert
        Assert.That(() => inputMappingAssetLoader.LoadAsset(assetInfo, _assetStore), Throws.InvalidOperationException);
    }

    #endregion

    #region Load loads input mapping from file test cases

    private static IEnumerable<LoadTestCase> LoadTestCases => new[]
    {
        new LoadTestCase("Single keyboard key mapped as action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action Key.Space"] = new[]
                    {
                        new SerializableHardwareAction { Key = Key.Space }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action Key.Space"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(1));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(Key.Space)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
            }),
        new LoadTestCase("Multiple keyboard keys mapped as single action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action Key.C and Key.LeftCtrl"] = new[]
                    {
                        new SerializableHardwareAction { Key = Key.C },
                        new SerializableHardwareAction { Key = Key.LeftCtrl }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action Key.C and Key.LeftCtrl"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(2));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(Key.C)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
                Assert.That(mapping.ActionMappings[0].HardwareActions[1].InputSource,
                    Is.EqualTo(InputSource.Create(Key.LeftCtrl)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[1].Threshold, Is.Zero);
            }),
        new LoadTestCase("Left mouse button mapped as action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action MouseButton.Left"] = new[]
                    {
                        new SerializableHardwareAction { MouseButton = MouseButton.Left }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action MouseButton.Left"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(1));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(MouseButton.Left)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
            }),
        new LoadTestCase("Middle mouse button mapped as action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action MouseButton.Middle"] = new[]
                    {
                        new SerializableHardwareAction { MouseButton = MouseButton.Middle }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action MouseButton.Middle"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(1));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(MouseButton.Middle)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
            }),
        new LoadTestCase("Right mouse button mapped as action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action MouseButton.Right"] = new[]
                    {
                        new SerializableHardwareAction { MouseButton = MouseButton.Right }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action MouseButton.Right"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(1));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(MouseButton.Right)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
            }),
        new LoadTestCase("Extended mouse button 1 mapped as action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action MouseButton.XButton1"] = new[]
                    {
                        new SerializableHardwareAction { MouseButton = MouseButton.XButton1 }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action MouseButton.XButton1"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(1));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(MouseButton.XButton1)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
            }),
        new LoadTestCase("Extended mouse button 2 mapped as action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action MouseButton.XButton2"] = new[]
                    {
                        new SerializableHardwareAction { MouseButton = MouseButton.XButton2 }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action MouseButton.XButton2"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(1));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(MouseButton.XButton2)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
            }),
        new LoadTestCase("Single gamepad button mapped as action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action Gamepad1.FaceBottom"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            GamepadIndex = GamepadIndex.One,
                            GamepadButton = GamepadButton.FaceBottom
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action Gamepad1.FaceBottom"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(1));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(GamepadIndex.One, GamepadButton.FaceBottom)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
            }),
        new LoadTestCase("Single gamepad axis without threshold mapped as action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action Gamepad1.RightTrigger"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            GamepadIndex = GamepadIndex.One,
                            GamepadAxis = GamepadAxis.RightTrigger
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action Gamepad1.RightTrigger"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(1));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(GamepadIndex.One, GamepadAxis.RightTrigger)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
            }),
        new LoadTestCase("Single gamepad axis with threshold mapped as action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action Gamepad1.RightTrigger"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            GamepadIndex = GamepadIndex.One,
                            GamepadAxis = GamepadAxis.RightTrigger,
                            Threshold = 0.5
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action Gamepad1.RightTrigger"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(1));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(GamepadIndex.One, GamepadAxis.RightTrigger)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.EqualTo(0.5));
            }),
        new LoadTestCase("Multiple gamepads mapped as single action",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>
                {
                    ["Action Gamepad1.FaceBottom and Gamepad2.FaceBottom"] = new[]
                    {
                        new SerializableHardwareAction
                        {
                            GamepadIndex = GamepadIndex.One,
                            GamepadButton = GamepadButton.FaceBottom
                        },
                        new SerializableHardwareAction
                        {
                            GamepadIndex = GamepadIndex.Two,
                            GamepadButton = GamepadButton.FaceBottom
                        }
                    }
                },
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>()
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(0));

                Assert.That(mapping.ActionMappings[0].ActionName, Is.EqualTo("Action Gamepad1.FaceBottom and Gamepad2.FaceBottom"));
                Assert.That(mapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(2));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].InputSource,
                    Is.EqualTo(InputSource.Create(GamepadIndex.One, GamepadButton.FaceBottom)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[0].Threshold, Is.Zero);
                Assert.That(mapping.ActionMappings[0].HardwareActions[1].InputSource,
                    Is.EqualTo(InputSource.Create(GamepadIndex.Two, GamepadButton.FaceBottom)));
                Assert.That(mapping.ActionMappings[0].HardwareActions[1].Threshold, Is.Zero);
            }),
        new LoadTestCase("Multiple keyboard keys mapped as single axis",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Axis Key.Up and Key.Down"] = new[]
                    {
                        new SerializableHardwareAxis { Key = Key.Up, Scale = 1.02 },
                        new SerializableHardwareAxis { Key = Key.Down, Scale = -1.03 }
                    }
                }
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(0));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(1));

                Assert.That(mapping.AxisMappings[0].AxisName, Is.EqualTo("Axis Key.Up and Key.Down"));
                Assert.That(mapping.AxisMappings[0].HardwareAxes, Has.Length.EqualTo(2));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].InputSource,
                    Is.EqualTo(InputSource.Create(Key.Up)));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].Scale, Is.EqualTo(1.02));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[1].InputSource,
                    Is.EqualTo(InputSource.Create(Key.Down)));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[1].Scale, Is.EqualTo(-1.03));
            }),
        new LoadTestCase("Mouse axis X mapped as axis",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Axis MouseAxis.X"] = new[]
                    {
                        new SerializableHardwareAxis { MouseAxis = MouseAxis.X, Scale = 1.02 }
                    }
                }
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(0));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(1));

                Assert.That(mapping.AxisMappings[0].AxisName, Is.EqualTo("Axis MouseAxis.X"));
                Assert.That(mapping.AxisMappings[0].HardwareAxes, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].InputSource,
                    Is.EqualTo(InputSource.Create(MouseAxis.X)));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].Scale, Is.EqualTo(1.02));
            }),
        new LoadTestCase("Mouse axis Y mapped as axis",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Axis MouseAxis.Y"] = new[]
                    {
                        new SerializableHardwareAxis { MouseAxis = MouseAxis.Y, Scale = 1.02 }
                    }
                }
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(0));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(1));

                Assert.That(mapping.AxisMappings[0].AxisName, Is.EqualTo("Axis MouseAxis.Y"));
                Assert.That(mapping.AxisMappings[0].HardwareAxes, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].InputSource,
                    Is.EqualTo(InputSource.Create(MouseAxis.Y)));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].Scale, Is.EqualTo(1.02));
            }),
        new LoadTestCase("Gamepad axis RightTrigger mapped as axis",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Axis Gamepad1.RightTrigger"] = new[]
                    {
                        new SerializableHardwareAxis
                        {
                            GamepadIndex = GamepadIndex.One,
                            GamepadAxis = GamepadAxis.RightTrigger,
                            Scale = 1.02
                        }
                    }
                }
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(0));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(1));

                Assert.That(mapping.AxisMappings[0].AxisName, Is.EqualTo("Axis Gamepad1.RightTrigger"));
                Assert.That(mapping.AxisMappings[0].HardwareAxes, Has.Length.EqualTo(1));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].InputSource,
                    Is.EqualTo(InputSource.Create(GamepadIndex.One, GamepadAxis.RightTrigger)));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].Scale, Is.EqualTo(1.02));
            }),
        new LoadTestCase("Multiple gamepads mapped as single axis",
            new InputMappingAssetContent
            {
                ActionMappings = new Dictionary<string, SerializableHardwareAction[]>(),
                AxisMappings = new Dictionary<string, SerializableHardwareAxis[]>
                {
                    ["Axis Gamepad1.RightTrigger and Gamepad2.RightTrigger"] = new[]
                    {
                        new SerializableHardwareAxis
                        {
                            GamepadIndex = GamepadIndex.One,
                            GamepadAxis = GamepadAxis.RightTrigger,
                            Scale = 0.1
                        },
                        new SerializableHardwareAxis
                        {
                            GamepadIndex = GamepadIndex.Two,
                            GamepadAxis = GamepadAxis.RightTrigger,
                            Scale = 0.2
                        }
                    }
                }
            },
            mapping =>
            {
                Assert.That(mapping.ActionMappings, Has.Length.EqualTo(0));
                Assert.That(mapping.AxisMappings, Has.Length.EqualTo(1));

                Assert.That(mapping.AxisMappings[0].AxisName, Is.EqualTo("Axis Gamepad1.RightTrigger and Gamepad2.RightTrigger"));
                Assert.That(mapping.AxisMappings[0].HardwareAxes, Has.Length.EqualTo(2));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].InputSource,
                    Is.EqualTo(InputSource.Create(GamepadIndex.One, GamepadAxis.RightTrigger)));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[0].Scale, Is.EqualTo(0.1));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[1].InputSource,
                    Is.EqualTo(InputSource.Create(GamepadIndex.Two, GamepadAxis.RightTrigger)));
                Assert.That(mapping.AxisMappings[0].HardwareAxes[1].Scale, Is.EqualTo(0.2));
            })
    };

    [TestCaseSource(nameof(LoadTestCases))]
    public void Load_ShouldLoadInputMappingFromFile(LoadTestCase testCase)
    {
        // Arrange
        const string filePath = "input mapping file path";

        var assetInfo = new AssetInfo(AssetId.CreateUnique(), InputAssetTypes.InputMapping, filePath);
        var assetData = AssetData.CreateWithJsonContent(assetInfo.AssetId, assetInfo.AssetType, testCase.InputMappingAssetContent);
        using var memoryStream = new MemoryStream();
        assetData.Save(memoryStream);
        memoryStream.Position = 0;

        var file = Substitute.For<IFile>();
        file.OpenRead().Returns(memoryStream);
        _fileSystem.GetFile(filePath).Returns(file);

        var inputMappingAssetLoader = new InputMappingAssetLoader(_fileSystem);

        // Act
        var actual = (InputMapping)inputMappingAssetLoader.LoadAsset(assetInfo, _assetStore);

        // Assert
        testCase.Assert(actual);
    }

    public sealed class LoadTestCase
    {
        private readonly string _name;

        public LoadTestCase(string name, InputMappingAssetContent inputMappingAssetContent, Action<InputMapping> assert)
        {
            _name = name;
            InputMappingAssetContent = inputMappingAssetContent;
            Assert = assert;
        }

        public InputMappingAssetContent InputMappingAssetContent { get; }
        public Action<InputMapping> Assert { get; }

        public override string ToString() => _name;
    }

    #endregion
}