namespace Utils.GlobalWind;

public class GlobalWindController : MonoBehaviour
{
	[CompilerGenerated]
	private struct <>c__DisplayClass22_0
	{
		public int currentTime; //Field offset: 0x0
		public float currentWindStrength; //Field offset: 0x4
		public float2 currentWindDirection; //Field offset: 0x8

	}

	private const int _targetAnimationTimeDuration = 600; //Field offset: 0x0
	private static readonly int _globalWindDirection; //Field offset: 0x0
	private static readonly int _globalWindCrossDirection; //Field offset: 0x4
	private static readonly int _globalWindStrength; //Field offset: 0x8
	private static readonly float2 _defaultWindDirection; //Field offset: 0xC
	[CompilerGenerated]
	private static float2 <GlobalWindDirectionXZ>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private static float <GlobalWindStrength>k__BackingField; //Field offset: 0x1C
	[SerializeField]
	private GlobalWindSettings _globalWindSettings; //Field offset: 0x20
	[SerializeField]
	private bool _debugMode; //Field offset: 0x28
	[SerializeField]
	private Vector2 _debugWindDirectionXZ; //Field offset: 0x2C
	[Range(0, 1)]
	[SerializeField]
	private float _debugWindStrength; //Field offset: 0x34
	private Random _random; //Field offset: 0x38
	private List<WindState> _windStates; //Field offset: 0x40
	private int _fullTimelineDuration; //Field offset: 0x48

	public private static float2 GlobalWindDirectionXZ
	{
		[CompilerGenerated]
		 get { } //Length: 93
		[CompilerGenerated]
		private set { } //Length: 102
	}

	public private static float GlobalWindStrength
	{
		[CompilerGenerated]
		 get { } //Length: 80
		[CompilerGenerated]
		private set { } //Length: 93
	}

	public bool NeedToInitialize
	{
		 get { } //Length: 9
	}

	private static GlobalWindController() { }

	public GlobalWindController() { }

	[CompilerGenerated]
	internal static WindState <Initialize>g__ChangeDirectionAndSpeed|22_1(int duration, float endWindStrength, float2 windDirection, ref <>c__DisplayClass22_0 unnamed_param_3) { }

	[CompilerGenerated]
	internal static WindState <Initialize>g__ChangeSpeed|22_2(int duration, float endWindStrength, ref <>c__DisplayClass22_0 unnamed_param_2) { }

	[CompilerGenerated]
	internal static WindState <Initialize>g__ZeroOutWindSpeed|22_0(int duration, ref <>c__DisplayClass22_0 unnamed_param_1) { }

	[CompilerGenerated]
	public static float2 get_GlobalWindDirectionXZ() { }

	[CompilerGenerated]
	public static float get_GlobalWindStrength() { }

	public bool get_NeedToInitialize() { }

	private float2 GetRandomWindDirection() { }

	private float GetRandomWindStrength(WindModeSettings windModeSettings) { }

	public void Initialize(int randomSeed) { }

	public void ManualUpdate(long nowTimeInTicks) { }

	[CompilerGenerated]
	private static void set_GlobalWindDirectionXZ(float2 value) { }

	[CompilerGenerated]
	private static void set_GlobalWindStrength(float value) { }

}

