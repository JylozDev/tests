namespace Utils.Builder.Content.Water.Scripts;

public static class WaterShaderConstants
{
	public static readonly int DistanceToShoreTexture; //Field offset: 0x0
	public const string CalculateAmplitudes = "CalculateAmplitudes"; //Field offset: 0x0
	public const string CalculateConjugatedSpectrum = "CalculateConjugatedSpectrum"; //Field offset: 0x0
	public const string CalculateInitialSpectrum = "CalculateInitialSpectrum"; //Field offset: 0x0
	public const string WaterQualityMaximum = "_WATER_QUALITY_MAXIMUM"; //Field offset: 0x0
	public const string WaterQualityHigh = "_WATER_QUALITY_HIGH"; //Field offset: 0x0
	public const string WaterQualityMedium = "_WATER_QUALITY_MEDIUM"; //Field offset: 0x0
	public const string WaterQualityLow = "_WATER_QUALITY_LOW"; //Field offset: 0x0
	public const string Fft = "Fft"; //Field offset: 0x0
	public const string WaterQualityMinimal = "_WATER_QUALITY_MINIMAL"; //Field offset: 0x0
	public const string PostProcess = "PostProcess"; //Field offset: 0x0
	public static readonly int WaterVoronoiNoisesTexture; //Field offset: 0x4
	public static readonly int WaterDistanceToTerrainMapMinMax; //Field offset: 0x8
	public static readonly int WaveCount; //Field offset: 0xC
	public static readonly int WaveData; //Field offset: 0x10
	public static readonly int WaterRamp0; //Field offset: 0x14
	public static readonly int WaterRamp1; //Field offset: 0x18
	public static readonly int WaterCausticsMainLightDir; //Field offset: 0x1C
	public static readonly int WaterMaxGerstnerWavesDistanceSqrAndBlend; //Field offset: 0x20

	private static WaterShaderConstants() { }

}

