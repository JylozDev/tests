namespace Utils.SkySystem;

public static class SkyShaderConstants
{
	public static readonly int SkyboxTexture; //Field offset: 0x0
	public const string FogSkyboxIsCubemapTexture = "FOG_SKYBOX_IS_CUBEMAP"; //Field offset: 0x0
	public const string FarFogEnabled = "FAR_FOG_ENABLED"; //Field offset: 0x0
	public const string AdditionalGlowAroundSunEnabled = "ADDITIOAL_SUN_GLOW_AROUND_SUN"; //Field offset: 0x0
	public const string SkyboxIsCubemapTexture = "SKYBOX_IS_CUBEMAP"; //Field offset: 0x0
	public const string FogSecondLayerEnabled = "FOG_SECOND_LAYER_ENABLED"; //Field offset: 0x0
	public static readonly int SkyboxColor; //Field offset: 0x4
	public static readonly int SkyboxLowerHemisphereColor; //Field offset: 0x8
	public static readonly int SkyboxSunTexture; //Field offset: 0xC
	public static readonly int SkyboxSunDirection; //Field offset: 0x10
	public static readonly int SkyboxRotation; //Field offset: 0x14
	public static readonly int SkyboxScrollDistance; //Field offset: 0x18
	public static readonly int SkyboxScrollDirectionAndFactor; //Field offset: 0x1C
	public static readonly int SkyboxSunColor; //Field offset: 0x20
	public static readonly int SkyboxSunScale; //Field offset: 0x24
	public static readonly int SkyboxSunGlowParams; //Field offset: 0x28
	public static readonly int SkyboxSunGlowTexture; //Field offset: 0x2C
	public static readonly int CharacterSecondLightDirection; //Field offset: 0x30
	public static readonly int CharacterSecondLightIntensity; //Field offset: 0x34
	public static readonly int CharacterSecondLightColor; //Field offset: 0x38
	public static readonly int VehicleReflectionCubemap; //Field offset: 0x3C
	public static readonly int VehicleReflectionIntensityMultiplier; //Field offset: 0x40
	public static readonly int FogEnabled; //Field offset: 0x44
	public static readonly int FogParameters; //Field offset: 0x48
	public static readonly int FogParameters2; //Field offset: 0x4C
	public static readonly int FogParameters3; //Field offset: 0x50
	public static readonly int FogSkyboxSunDirection; //Field offset: 0x54
	public static readonly int FogSkyboxTexture; //Field offset: 0x58
	public static readonly int FogSkyboxTextureMaxMip; //Field offset: 0x5C
	public static readonly int FogSkyboxTextureMinMip; //Field offset: 0x60
	public static readonly int FogSkyboxTextureMipMapSelectionBias; //Field offset: 0x64
	public static readonly int FogColor; //Field offset: 0x68
	public static readonly int FogColorObjects; //Field offset: 0x6C
	public static readonly int FogColorNearSun; //Field offset: 0x70
	public static readonly int FogColorNearSunObjects; //Field offset: 0x74
	public static readonly int FogSkyboxRotation; //Field offset: 0x78
	public static readonly int FogParameters4; //Field offset: 0x7C
	public static readonly int FogParameters5; //Field offset: 0x80

	private static SkyShaderConstants() { }

}

