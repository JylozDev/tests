namespace Utils.Builder.Content.Water.Scripts.Data;

public class Wave
{
	[Range(0.001, 1)]
	public float Steepness; //Field offset: 0x10
	[Range(0.1, 100)]
	public float Wavelength; //Field offset: 0x14
	[Range(0, 359)]
	public float Direction; //Field offset: 0x18

	public Wave(float steepness, float waveLength, float direction) { }

}

