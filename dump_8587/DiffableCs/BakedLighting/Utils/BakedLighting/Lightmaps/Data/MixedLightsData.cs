namespace Utils.BakedLighting.Lightmaps.Data;

public class MixedLightsData
{
	public List<Light> Lights; //Field offset: 0x10
	public List<MixedLightBakingOutput> LightBakingOutputs; //Field offset: 0x18

	public MixedLightsData(List<Light> lights, List<MixedLightBakingOutput> lightBakingOutputs) { }

	public void Apply() { }

}

