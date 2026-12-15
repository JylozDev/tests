//Type is in global namespace

[CreateAssetMenu(fileName = "WaterFFTSwellPreset", menuName = "ScriptableObjects/Water/FFT/SwellPreset", order = 0)]
public class WaterFFTSwellPreset : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private WaterFFTSpectrumParams <Spectrum>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <ReferenceWaveHeight>k__BackingField; //Field offset: 0x38

	public private float ReferenceWaveHeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private WaterFFTSpectrumParams Spectrum
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public WaterFFTSwellPreset() { }

	[CompilerGenerated]
	public float get_ReferenceWaveHeight() { }

	[CompilerGenerated]
	public WaterFFTSpectrumParams get_Spectrum() { }

	[CompilerGenerated]
	private void set_ReferenceWaveHeight(float value) { }

	[CompilerGenerated]
	private void set_Spectrum(WaterFFTSpectrumParams value) { }

}

