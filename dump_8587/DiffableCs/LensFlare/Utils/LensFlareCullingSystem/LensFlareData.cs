namespace Utils.LensFlareCullingSystem;

public struct LensFlareData
{
	public bool Enabled; //Field offset: 0x0
	public float DefaultIntensity; //Field offset: 0x4
	public float CurrentIntensity; //Field offset: 0x8
	public LensFlareSettingsData Settings; //Field offset: 0xC

	public LensFlareData(LensFlareCullingView lensFlareCullingView, LensFlareSettingsData settings) { }

}

