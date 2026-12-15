namespace Utils.BakedLighting.Lightmaps.Data;

public class MixedLightBakingOutput
{
	public int ProbeOcclusionLightIndex; //Field offset: 0x10
	public int OcclusionMaskChannel; //Field offset: 0x14
	public LightmapBakeType LightmapBakeType; //Field offset: 0x18
	public MixedLightingMode MixedLightingMode; //Field offset: 0x1C
	public bool IsBaked; //Field offset: 0x20

	public MixedLightBakingOutput(LightBakingOutput lightBakingOutput) { }

	public LightBakingOutput ToLightBakingOutput() { }

}

