namespace Utils.Builder.Content.Water.Scripts.FFT;

[CreateAssetMenu(fileName = "WaterFFTModuleSettings", menuName = "ScriptableObjects/Water/FFT/Settings", order = 0)]
public class WaterFFTModuleSettings : ScriptableObject
{
	private enum CascadesNumberValue : int
	{
		_2 = 2,
		_3 = 3,
		_4 = 4,
	}

	private enum InputsProviderMode : int
	{
		Fixed = 0,
		Scale = 1,
	}

	private struct LerpVars
	{
		public float T; //Field offset: 0x0
		public WaterFFTLocalWavesPreset Start; //Field offset: 0x8
		public WaterFFTLocalWavesPreset End; //Field offset: 0x10

	}

	private enum ResolutionValue : int
	{
		_64 = 64,
		_128 = 128,
		_256 = 256,
		_512 = 512,
	}

	private const int _smallestWaveMultiplierAuto = 4; //Field offset: 0x0
	private const int _minWavesInCascadeAuto = 6; //Field offset: 0x0
	public const int ThreadsCountX = 8; //Field offset: 0x0
	public const int ThreadsCountY = 8; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private ComputeShader <InitialSpectrumShader>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private ComputeShader <TimeDependentSpectrumShader>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ComputeShader <FFTShader>k__BackingField; //Field offset: 0x28
	[Header("Simulation Settings")]
	[SerializeField]
	private ResolutionValue _resolution; //Field offset: 0x30
	[SerializeField]
	private CascadesNumberValue _cascadesNumber; //Field offset: 0x34
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <TimeScale>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Range(0, 9)]
	[SerializeField]
	private int <AnisoLevel>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private bool <UpdateInitialSpectrumEveryFrameInPlayMode>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private bool <UpdateInitialSpectrumEveryFrameInEditMode>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	[Range(0, 360)]
	[SerializeField]
	private float <LocalWindDirection>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[Range(0, 360)]
	[SerializeField]
	private float <SwellDirection>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private float <Depth>k__BackingField; //Field offset: 0x4C
	[SerializeField]
	private WaterFFTSwellPreset _swell; //Field offset: 0x50
	[SerializeField]
	private InputsProviderMode _mode; //Field offset: 0x58
	[Header("InputsProviderMode == Fixed")]
	[SerializeField]
	private WaterFFTLocalWavesPreset _localWaves; //Field offset: 0x60
	[Header("InputsProviderMode == Scale")]
	[Range(0, 1)]
	[SerializeField]
	private float _displayWindForce01; //Field offset: 0x68
	[SerializeField]
	private WaterFFTEqualizerPreset _defaultEqualizer; //Field offset: 0x70
	[HideInInspector]
	[SerializeField]
	private WaterFFTLocalWavesPreset[] _localWavesArray; //Field offset: 0x78
	[HideInInspector]
	[SerializeField]
	private float _maxWindForce; //Field offset: 0x80
	[Header("Cascade Domains")]
	[SerializeField]
	private bool _autoDomainMode; //Field offset: 0x84
	[SerializeField]
	private float _simulationScale; //Field offset: 0x88
	[Header("AutoDomainMode == false")]
	[SerializeField]
	private bool _allowOverlap; //Field offset: 0x8C
	[Range(1, 10)]
	[SerializeField]
	private float _minWavesInCascade; //Field offset: 0x90
	[SerializeField]
	private float _c0Scale; //Field offset: 0x94
	[SerializeField]
	private float _c1Scale; //Field offset: 0x98
	[SerializeField]
	private float _c2Scale; //Field offset: 0x9C
	[SerializeField]
	private float _c3Scale; //Field offset: 0xA0

	public private int AnisoLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int CascadesNumber
	{
		 get { } //Length: 4
	}

	public private float Depth
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private ComputeShader FFTShader
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ComputeShader InitialSpectrumShader
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float LocalWindDirection
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public int Resolution
	{
		 get { } //Length: 4
	}

	public private float SwellDirection
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private ComputeShader TimeDependentSpectrumShader
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float TimeScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool UpdateInitialSpectrumEveryFrameInEditMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool UpdateInitialSpectrumEveryFrameInPlayMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public WaterFFTModuleSettings() { }

	public void CalculateCascadeDomains(out Vector4 cutoffsLow, out Vector4 cutoffsHigh) { }

	private void CalculateCascadeDomainsManual(Vector4 lengthScales, bool allowOverlap, float minWavesInCascade, out Vector4 cutoffsLow, out Vector4 cutoffsHigh) { }

	[CompilerGenerated]
	public int get_AnisoLevel() { }

	public int get_CascadesNumber() { }

	[CompilerGenerated]
	public float get_Depth() { }

	[CompilerGenerated]
	public ComputeShader get_FFTShader() { }

	[CompilerGenerated]
	public ComputeShader get_InitialSpectrumShader() { }

	[CompilerGenerated]
	public float get_LocalWindDirection() { }

	public int get_Resolution() { }

	[CompilerGenerated]
	public float get_SwellDirection() { }

	[CompilerGenerated]
	public ComputeShader get_TimeDependentSpectrumShader() { }

	[CompilerGenerated]
	public float get_TimeScale() { }

	[CompilerGenerated]
	public bool get_UpdateInitialSpectrumEveryFrameInEditMode() { }

	[CompilerGenerated]
	public bool get_UpdateInitialSpectrumEveryFrameInPlayMode() { }

	private static LerpVars GetLerpVars(float windForce01, float maxWindForce, WaterFFTLocalWavesPreset[] presets) { }

	private Texture2D GetSafeRamp(WaterFFTEqualizerPreset equalizerPreset) { }

	public Vector4 LengthScales() { }

	private void OnValidate() { }

	public void ReleaseRamps() { }

	[CompilerGenerated]
	private void set_AnisoLevel(int value) { }

	[CompilerGenerated]
	private void set_Depth(float value) { }

	[CompilerGenerated]
	private void set_FFTShader(ComputeShader value) { }

	[CompilerGenerated]
	private void set_InitialSpectrumShader(ComputeShader value) { }

	[CompilerGenerated]
	private void set_LocalWindDirection(float value) { }

	[CompilerGenerated]
	private void set_SwellDirection(float value) { }

	[CompilerGenerated]
	private void set_TimeDependentSpectrumShader(ComputeShader value) { }

	[CompilerGenerated]
	private void set_TimeScale(float value) { }

	[CompilerGenerated]
	private void set_UpdateInitialSpectrumEveryFrameInEditMode(bool value) { }

	[CompilerGenerated]
	private void set_UpdateInitialSpectrumEveryFrameInPlayMode(bool value) { }

	private void SetValues(WaterFFTRuntimeData target, WaterFFTLocalWavesPreset preset) { }

	private void SetValues(WaterFFTRuntimeData target, WaterFFTLocalWavesPreset start, WaterFFTLocalWavesPreset end, float t) { }

	public void UpdateRuntimeData(WaterFFTRuntimeData target) { }

}

