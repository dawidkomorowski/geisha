using System;
using System.IO;
using System.Linq;
using Geisha.Engine.Animation;
using Geisha.Engine.Animation.Assets;
using Geisha.Engine.Audio;
using Geisha.Engine.Audio.Assets;
using Geisha.Engine.Core;
using Geisha.Engine.Core.Assets;
using Geisha.Engine.Core.Math;
using Geisha.Engine.Input;
using Geisha.Engine.Input.Assets;
using Geisha.Engine.Rendering;
using Geisha.Engine.Rendering.Assets;
using Geisha.IntegrationTestsData;
using Geisha.TestUtils;
using NUnit.Framework;

namespace Geisha.Engine.IntegrationTests.Core;

public sealed class AssetStoreIntegrationTestsSut
{
    public AssetStoreIntegrationTestsSut(IAssetStore assetStore)
    {
        AssetStore = assetStore;
    }

    public IAssetStore AssetStore { get; }
}

[TestFixture]
public class AssetStoreIntegrationTests : IntegrationTests<AssetStoreIntegrationTestsSut>
{
    [Test]
    public void RegisterAssets_ShouldRegisterAssets_GivenPathToDirectoryWithAssets()
    {
        // Arrange
        var assetsDirectoryPath = Utils.GetPathUnderTestDirectory("Assets");

        // Assume
        Assert.That(SystemUnderTest.AssetStore.GetRegisteredAssets(), Is.Empty);

        // Act
        SystemUnderTest.AssetStore.RegisterAssets(assetsDirectoryPath);

        // Assert
        var registeredAssets = SystemUnderTest.AssetStore.GetRegisteredAssets().ToList();

        var inputMappingAssetInfo = registeredAssets.Single(i => i.AssetId == TestAssetIds.TestInputMapping);
        Assert.That(inputMappingAssetInfo.AssetType, Is.EqualTo(InputAssetTypes.InputMapping));

        var soundAssetInfo = registeredAssets.Single(i => i.AssetId == TestAssetIds.TestSound);
        Assert.That(soundAssetInfo.AssetType, Is.EqualTo(AudioAssetTypes.Sound));

        var textureAssetInfo = registeredAssets.Single(i => i.AssetId == TestAssetIds.TestTexture);
        Assert.That(textureAssetInfo.AssetType, Is.EqualTo(RenderingAssetTypes.Texture));

        var spriteAssetInfo = registeredAssets.Single(i => i.AssetId == TestAssetIds.TestSprite);
        Assert.That(spriteAssetInfo.AssetType, Is.EqualTo(RenderingAssetTypes.Sprite));

        var spriteAnimationAssetInfo = registeredAssets.Single(i => i.AssetId == TestAssetIds.TestSpriteAnimation);
        Assert.That(spriteAnimationAssetInfo.AssetType, Is.EqualTo(AnimationAssetTypes.SpriteAnimation));

        var fontAssetInfo = registeredAssets.Single(i => i.AssetId == TestAssetIds.TestFont);
        Assert.That(fontAssetInfo.AssetType, Is.EqualTo(RenderingAssetTypes.Font));
    }

    [Test]
    public void GetAsset_ShouldLoadAndReturn_InputMapping()
    {
        // Arrange
        RegisterAssets();

        // Act
        var inputMapping = SystemUnderTest.AssetStore.GetAsset<InputMapping>(TestAssetIds.TestInputMapping);

        // Assert
        Assert.That(inputMapping, Is.Not.Null);

        Assert.That(inputMapping.ActionMappings.Count, Is.EqualTo(2));
        // Action mapping
        Assert.That(inputMapping.ActionMappings[0].ActionName, Is.EqualTo("Jump"));
        Assert.That(inputMapping.ActionMappings[0].HardwareActions, Has.Length.EqualTo(2));
        Assert.That(inputMapping.ActionMappings[0].HardwareActions[0].InputSource,
            Is.EqualTo(InputSource.Create(Key.Space)));
        Assert.That(inputMapping.ActionMappings[0].HardwareActions[1].InputSource,
            Is.EqualTo(InputSource.Create(ControllerIndex.One, ControllerButton.FaceBottom)));

        Assert.That(inputMapping.ActionMappings[1].ActionName, Is.EqualTo("Fire"));
        Assert.That(inputMapping.ActionMappings[1].HardwareActions, Has.Length.EqualTo(2));
        Assert.That(inputMapping.ActionMappings[1].HardwareActions[0].InputSource,
            Is.EqualTo(InputSource.Create(MouseButton.Left)));
        Assert.That(inputMapping.ActionMappings[1].HardwareActions[1].InputSource,
            Is.EqualTo(InputSource.Create(ControllerIndex.One, ControllerAxis.RightTrigger)));
        Assert.That(inputMapping.ActionMappings[1].HardwareActions[1].Threshold, Is.EqualTo(0.5));

        Assert.That(inputMapping.AxisMappings.Count, Is.EqualTo(4));
        // Axis mapping 1
        Assert.That(inputMapping.AxisMappings[0].AxisName, Is.EqualTo("MoveForward"));
        Assert.That(inputMapping.AxisMappings[0].HardwareAxes, Has.Length.EqualTo(3));
        Assert.That(inputMapping.AxisMappings[0].HardwareAxes[0].InputSource,
            Is.EqualTo(InputSource.Create(Key.W)));
        Assert.That(inputMapping.AxisMappings[0].HardwareAxes[0].Scale, Is.EqualTo(1));
        Assert.That(inputMapping.AxisMappings[0].HardwareAxes[1].InputSource,
            Is.EqualTo(InputSource.Create(Key.S)));
        Assert.That(inputMapping.AxisMappings[0].HardwareAxes[1].Scale, Is.EqualTo(-1));
        Assert.That(inputMapping.AxisMappings[0].HardwareAxes[2].InputSource,
            Is.EqualTo(InputSource.Create(ControllerIndex.One, ControllerAxis.LeftStickY)));
        Assert.That(inputMapping.AxisMappings[0].HardwareAxes[2].Scale, Is.EqualTo(1));
        // Axis mapping 2
        Assert.That(inputMapping.AxisMappings[1].AxisName, Is.EqualTo("MoveRight"));
        Assert.That(inputMapping.AxisMappings[1].HardwareAxes, Has.Length.EqualTo(3));
        Assert.That(inputMapping.AxisMappings[1].HardwareAxes[0].InputSource,
            Is.EqualTo(InputSource.Create(Key.D)));
        Assert.That(inputMapping.AxisMappings[1].HardwareAxes[0].Scale, Is.EqualTo(1));
        Assert.That(inputMapping.AxisMappings[1].HardwareAxes[1].InputSource,
            Is.EqualTo(InputSource.Create(Key.A)));
        Assert.That(inputMapping.AxisMappings[1].HardwareAxes[1].Scale, Is.EqualTo(-1));
        Assert.That(inputMapping.AxisMappings[1].HardwareAxes[2].InputSource,
            Is.EqualTo(InputSource.Create(ControllerIndex.One, ControllerAxis.LeftStickX)));
        Assert.That(inputMapping.AxisMappings[1].HardwareAxes[2].Scale, Is.EqualTo(1));
        // Axis mapping 3
        Assert.That(inputMapping.AxisMappings[2].AxisName, Is.EqualTo("LookUp"));
        Assert.That(inputMapping.AxisMappings[2].HardwareAxes, Has.Length.EqualTo(2));
        Assert.That(inputMapping.AxisMappings[2].HardwareAxes[0].InputSource,
            Is.EqualTo(InputSource.Create(MouseAxis.Y)));
        Assert.That(inputMapping.AxisMappings[2].HardwareAxes[0].Scale, Is.EqualTo(1));
        Assert.That(inputMapping.AxisMappings[2].HardwareAxes[1].InputSource,
            Is.EqualTo(InputSource.Create(ControllerIndex.One, ControllerAxis.RightStickY)));
        Assert.That(inputMapping.AxisMappings[2].HardwareAxes[1].Scale, Is.EqualTo(1));
        // Axis mapping 4
        Assert.That(inputMapping.AxisMappings[3].AxisName, Is.EqualTo("LookRight"));
        Assert.That(inputMapping.AxisMappings[3].HardwareAxes, Has.Length.EqualTo(2));
        Assert.That(inputMapping.AxisMappings[3].HardwareAxes[0].InputSource,
            Is.EqualTo(InputSource.Create(MouseAxis.X)));
        Assert.That(inputMapping.AxisMappings[3].HardwareAxes[0].Scale, Is.EqualTo(1));
        Assert.That(inputMapping.AxisMappings[3].HardwareAxes[1].InputSource,
            Is.EqualTo(InputSource.Create(ControllerIndex.One, ControllerAxis.RightStickX)));
        Assert.That(inputMapping.AxisMappings[3].HardwareAxes[1].Scale, Is.EqualTo(1));
    }

    [Test]
    public void GetAsset_ShouldLoadAndReturn_Sound()
    {
        // Arrange
        RegisterAssets();

        // Act
        var sound = SystemUnderTest.AssetStore.GetAsset<ISound>(TestAssetIds.TestSound);

        // Assert
        Assert.That(sound, Is.Not.Null);
        Assert.That(sound.Format, Is.EqualTo(SoundFormat.Mp3));
    }

    [Test]
    public void GetAsset_ShouldLoadAndReturn_Texture()
    {
        // Arrange
        RegisterAssets();

        // Act
        var texture = SystemUnderTest.AssetStore.GetAsset<ITexture>(TestAssetIds.TestTexture);

        // Assert
        Assert.That(texture, Is.Not.Null);
        Assert.That(texture.Dimensions, Is.EqualTo(new Vector2(10, 10)));
        Assert.That(texture.RuntimeId, Is.Not.EqualTo(RuntimeId.Invalid));
    }

    [Test]
    public void GetAsset_ShouldLoadAndReturn_Sprite()
    {
        // Arrange
        RegisterAssets();

        // Act
        var sprite = SystemUnderTest.AssetStore.GetAsset<Sprite>(TestAssetIds.TestSprite);

        // Assert
        Assert.That(sprite, Is.Not.Null);
        Assert.That(sprite.PixelsPerUnit, Is.EqualTo(1));
        Assert.That(sprite.Pivot, Is.EqualTo(new Vector2(5, 5)));
        Assert.That(sprite.SourceDimensions, Is.EqualTo(new Vector2(10, 10)));
        Assert.That(SystemUnderTest.AssetStore.GetAssetId(sprite.SourceTexture), Is.EqualTo(TestAssetIds.TestTexture));
        Assert.That(sprite.SourceUV, Is.EqualTo(new Vector2(0, 0)));
    }

    [Test]
    public void GetAsset_ShouldLoadAndReturn_SpriteAnimation()
    {
        // Arrange
        RegisterAssets();

        // Act
        var spriteAnimation = SystemUnderTest.AssetStore.GetAsset<SpriteAnimation>(TestAssetIds.TestSpriteAnimation);

        // Assert
        Assert.That(spriteAnimation, Is.Not.Null);
        Assert.That(spriteAnimation.Duration, Is.EqualTo(TimeSpan.FromSeconds(2)));
        Assert.That(spriteAnimation.Frames, Has.Length.EqualTo(3));
        Assert.That(spriteAnimation.Frames[0].Duration, Is.EqualTo(1));
        Assert.That(SystemUnderTest.AssetStore.GetAssetId(spriteAnimation.Frames[0].Sprite), Is.EqualTo(TestAssetIds.TestSpriteAnimationFrame1));
        Assert.That(spriteAnimation.Frames[1].Duration, Is.EqualTo(1.5));
        Assert.That(SystemUnderTest.AssetStore.GetAssetId(spriteAnimation.Frames[1].Sprite), Is.EqualTo(TestAssetIds.TestSpriteAnimationFrame2));
        Assert.That(spriteAnimation.Frames[2].Duration, Is.EqualTo(0.5));
        Assert.That(SystemUnderTest.AssetStore.GetAssetId(spriteAnimation.Frames[2].Sprite), Is.EqualTo(TestAssetIds.TestSpriteAnimationFrame3));
    }

    [Test]
    public void GetAsset_ShouldLoadAndReturn_FontFileInfo()
    {
        // Arrange
        RegisterAssets();

        // Act
        var fontFileInfo = SystemUnderTest.AssetStore.GetAsset<FontFileInfo>(TestAssetIds.TestFont);

        // Assert
        Assert.That(fontFileInfo, Is.Not.Null);
        Assert.That(fontFileInfo.Path, Is.Not.Empty);
        Assert.That(Path.IsPathFullyQualified(fontFileInfo.Path), Is.True);
        Assert.That(fontFileInfo.Path, Contains.Substring("Kenney Blocks.ttf"));
    }

    private void RegisterAssets()
    {
        var assetsDirectoryPath = Utils.GetPathUnderTestDirectory("Assets");
        SystemUnderTest.AssetStore.RegisterAssets(assetsDirectoryPath);
    }
}