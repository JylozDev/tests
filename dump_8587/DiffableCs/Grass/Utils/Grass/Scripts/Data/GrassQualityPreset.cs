namespace Utils.Grass.Scripts.Data;

public class GrassQualityPreset
{
	public bool Render; //Field offset: 0x10
	public float DistanceForLodCalculations; //Field offset: 0x14
	[Range(0, 3)]
	public int MaxLod; //Field offset: 0x18
	[Range(0, 2)]
	public float LodBias; //Field offset: 0x1C
	public bool EnableWind; //Field offset: 0x20
	public bool EnableSimpleLighting; //Field offset: 0x21
	public bool EnableLodCrossFade; //Field offset: 0x22
	public bool GrassEffectsEnabled; //Field offset: 0x23

	public GrassQualityPreset() { }

}

