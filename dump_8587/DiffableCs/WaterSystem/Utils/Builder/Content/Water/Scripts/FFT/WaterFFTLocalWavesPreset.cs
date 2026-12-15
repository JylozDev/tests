namespace Utils.Builder.Content.Water.Scripts.FFT;

[CreateAssetMenu(fileName = "WaterFFTLocalWavesPreset", menuName = "ScriptableObjects/Water/FFT/LocalWavesPreset", order = 0)]
public class WaterFFTLocalWavesPreset : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private WaterFFTSpectrumParams <Spectrum>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <ReferenceWaveHeight>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Range(0, 2)]
	[SerializeField]
	private float <Chop>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private WaterFFTEqualizerPreset <Equalizer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <WindForce>k__BackingField; //Field offset: 0x48

	public private float Chop
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private WaterFFTEqualizerPreset Equalizer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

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

	public private float WindForce
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public WaterFFTLocalWavesPreset() { }

	[CompilerGenerated]
	public float get_Chop() { }

	[CompilerGenerated]
	public WaterFFTEqualizerPreset get_Equalizer() { }

	[CompilerGenerated]
	public float get_ReferenceWaveHeight() { }

	[CompilerGenerated]
	public WaterFFTSpectrumParams get_Spectrum() { }

	[CompilerGenerated]
	public float get_WindForce() { }

	[CompilerGenerated]
	private void set_Chop(float value) { }

	[CompilerGenerated]
	private void set_Equalizer(WaterFFTEqualizerPreset value) { }

	[CompilerGenerated]
	private void set_ReferenceWaveHeight(float value) { }

	[CompilerGenerated]
	private void set_Spectrum(WaterFFTSpectrumParams value) { }

	[CompilerGenerated]
	private void set_WindForce(float value) { }

}

