namespace Utils.Builder.Content.Water.Scripts.Data;

public class BasicWaves
{
	public int NumWaves; //Field offset: 0x10
	public float Steepness; //Field offset: 0x14
	public float Wavelength; //Field offset: 0x18
	public float Direction; //Field offset: 0x1C

	public BasicWaves(float steepness, float waveLength, float direction) { }

}

