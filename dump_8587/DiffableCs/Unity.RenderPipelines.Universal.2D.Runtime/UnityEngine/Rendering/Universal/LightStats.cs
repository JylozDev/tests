namespace UnityEngine.Rendering.Universal;

internal struct LightStats
{
	public int totalLights; //Field offset: 0x0
	public int totalShadowLights; //Field offset: 0x4
	public int totalShadows; //Field offset: 0x8
	public int totalNormalMapUsage; //Field offset: 0xC
	public int totalVolumetricUsage; //Field offset: 0x10
	public int totalVolumetricShadowUsage; //Field offset: 0x14
	public uint blendStylesUsed; //Field offset: 0x18
	public uint blendStylesWithLights; //Field offset: 0x1C

	public bool useLights
	{
		 get { } //Length: 7
	}

	public bool useNormalMap
	{
		 get { } //Length: 8
	}

	public bool useShadows
	{
		 get { } //Length: 8
	}

	public bool useVolumetricLights
	{
		 get { } //Length: 8
	}

	public bool useVolumetricShadowLights
	{
		 get { } //Length: 8
	}

	public bool get_useLights() { }

	public bool get_useNormalMap() { }

	public bool get_useShadows() { }

	public bool get_useVolumetricLights() { }

	public bool get_useVolumetricShadowLights() { }

}

