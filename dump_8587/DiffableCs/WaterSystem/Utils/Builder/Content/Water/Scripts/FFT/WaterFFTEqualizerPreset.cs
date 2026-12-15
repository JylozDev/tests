namespace Utils.Builder.Content.Water.Scripts.FFT;

[CreateAssetMenu(fileName = "WaterFFTEqualizerPreset", menuName = "ScriptableObjects/Water/FFT/EqualizerPreset", order = 0)]
public class WaterFFTEqualizerPreset : ScriptableObject
{
	private struct Filter
	{
		public const float MinWidth = 0,1; //Field offset: 0x0
		public FilterType Type; //Field offset: 0x0
		[Range(-1.5, 3.5)]
		public float Center; //Field offset: 0x4
		[Range(-1, 2)]
		public float Value; //Field offset: 0x8
		[Range(0.1, 3)]
		public float Width; //Field offset: 0xC

		public float Evaluate(float x) { }

	}

	private enum FilterType : int
	{
		Bell = 0,
		HighShelf = 1,
		LowShelf = 2,
	}

	public const float XMin = -1,5; //Field offset: 0x0
	public const float XMax = 3,5; //Field offset: 0x0
	private const int _resolution = 128; //Field offset: 0x0
	private static readonly Color[] _colors; //Field offset: 0x0
	private static Texture2D _defaultRamp; //Field offset: 0x8
	[SerializeField]
	private Filter[] _scaleFilters; //Field offset: 0x18
	[SerializeField]
	private Filter[] _chopFilters; //Field offset: 0x20
	private Texture2D _cachedRamp; //Field offset: 0x28

	private static WaterFFTEqualizerPreset() { }

	public WaterFFTEqualizerPreset() { }

	private void BakeRamp() { }

	private static float EvaluateFiltersArray(Filter[] filters, float x) { }

	public static Texture2D GetDefaultRamp() { }

	public Texture2D GetRamp() { }

	public void ReleaseRamp() { }

}

