namespace Utils.RealtimeLights;

public struct RealtimeLightData
{
	public bool DontDisableWhenDisabledInSettings; //Field offset: 0x0
	public bool Enabled; //Field offset: 0x1
	public float DefaultIntensity; //Field offset: 0x4
	public float CurrentIntensity; //Field offset: 0x8
	public LightShadows DefaultShadows; //Field offset: 0xC
	public LightShadows CurrentShadows; //Field offset: 0x10
	public float DefaultShadowStrength; //Field offset: 0x14
	public float ShadowCurrentStrength; //Field offset: 0x18
	public RealtimeLightsSettingsData Settings; //Field offset: 0x1C

	public RealtimeLightData(RealtimeLight realtimeLight, bool additionalLightsEnabled, RealtimeLightsSettings defaultSettings) { }

}

