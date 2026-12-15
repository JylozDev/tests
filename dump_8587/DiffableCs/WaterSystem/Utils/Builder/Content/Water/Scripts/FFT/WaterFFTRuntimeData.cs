namespace Utils.Builder.Content.Water.Scripts.FFT;

public class WaterFFTRuntimeData
{
	public float Chop; //Field offset: 0x10
	public WaterFFTSpectrumParams Local; //Field offset: 0x14
	public WaterFFTSpectrumParams Swell; //Field offset: 0x34
	public Texture2D EqualizerRamp0; //Field offset: 0x58
	public Texture2D EqualizerRamp1; //Field offset: 0x60
	public float EqualizerLerpValue; //Field offset: 0x68
	public float ReferenceWaveHeight; //Field offset: 0x6C

	public WaterFFTRuntimeData() { }

}

