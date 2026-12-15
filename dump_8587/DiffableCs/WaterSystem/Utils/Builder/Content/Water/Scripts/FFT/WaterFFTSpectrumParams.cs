namespace Utils.Builder.Content.Water.Scripts.FFT;

public struct WaterFFTSpectrumParams
{
	internal enum EnergySpectrumModel : int
	{
		Pm = 0,
		Jonswap = 1,
		Tma = 2,
	}

	public const int Size = 32; //Field offset: 0x0
	public EnergySpectrumModel EnergySpectrum; //Field offset: 0x0
	[Range(0.1, 30)]
	public float WindSpeed; //Field offset: 0x4
	[Range(0, 1)]
	public float Scale; //Field offset: 0x8
	public float CutoffWavelength; //Field offset: 0xC
	[Range(0, 1)]
	public float Alignment; //Field offset: 0x10
	[Range(0, 1)]
	public float ExtraAlignment; //Field offset: 0x14
	[Header("Not for PM")]
	public float Fetch; //Field offset: 0x18
	[Range(1, 10)]
	public float Peaking; //Field offset: 0x1C

	public static WaterFFTSpectrumParams GetDefaultLocal() { }

	public static WaterFFTSpectrumParams GetDefaultSwell() { }

	public static WaterFFTSpectrumParams Lerp(WaterFFTSpectrumParams lhs, WaterFFTSpectrumParams rhs, float t) { }

}

