namespace Tayx.Graphy.Audio;

public class G_AudioMonitor : MonoBehaviour
{
	private const float m_refValue = 1; //Field offset: 0x0
	private GraphyManager m_graphyManager; //Field offset: 0x20
	private AudioListener m_audioListener; //Field offset: 0x28
	private LookForAudioListener m_findAudioListenerInCameraIfNull; //Field offset: 0x30
	private FFTWindow m_FFTWindow; //Field offset: 0x34
	private int m_spectrumSize; //Field offset: 0x38
	[CompilerGenerated]
	private Single[] <Spectrum>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Single[] <SpectrumHighestValues>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <MaxDB>k__BackingField; //Field offset: 0x50

	public private float MaxDB
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Single[] Spectrum
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool SpectrumDataAvailable
	{
		 get { } //Length: 80
	}

	public private Single[] SpectrumHighestValues
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public G_AudioMonitor() { }

	private void Awake() { }

	public float dBNormalized(float db) { }

	private AudioListener FindAudioListener() { }

	[CompilerGenerated]
	public float get_MaxDB() { }

	[CompilerGenerated]
	public Single[] get_Spectrum() { }

	public bool get_SpectrumDataAvailable() { }

	[CompilerGenerated]
	public Single[] get_SpectrumHighestValues() { }

	private void Init() { }

	public float lin2dB(float linear) { }

	private void OnDestroy() { }

	private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode) { }

	[CompilerGenerated]
	private void set_MaxDB(float value) { }

	[CompilerGenerated]
	private void set_Spectrum(Single[] value) { }

	[CompilerGenerated]
	private void set_SpectrumHighestValues(Single[] value) { }

	private void Update() { }

	public void UpdateParameters() { }

}

