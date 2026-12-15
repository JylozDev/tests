namespace Game.Battle.Entities.Player.BattleAssistance;

[CreateAssetMenu(fileName = "BattleAssistanceWeaponViewDescription", menuName = "ScriptableObjects/BattleAssistance/BattleAssistanceWeaponViewDescription")]
public class BattleAssistanceWeaponViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	internal struct AimAssistWeaponSettings : ISerializationCallbackReceiver
	{
		public PowerDistanceNode[] PowerDistanceNodes; //Field offset: 0x0
		public float StickinessTime; //Field offset: 0x8
		public float StickinessTimeWithActiveAutoFire; //Field offset: 0xC
		public float MaxDistance; //Field offset: 0x10

		public Vector2 GetPower(float distance) { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

	}

	internal struct AutoFireWeaponSettings
	{
		public float DelayBefore; //Field offset: 0x0
		public float DelayAfter; //Field offset: 0x4
		public float MaxDistance; //Field offset: 0x8
		[Header("SEMI AUTO ONLY")]
		public float MinDistanceRPM; //Field offset: 0xC
		public float MaxDistanceRPM; //Field offset: 0x10

	}

	internal struct PowerDistanceNode
	{
		public float Distance; //Field offset: 0x0
		public Vector2 PowerPerAxis; //Field offset: 0x4

	}

	[CompilerGenerated]
	[SerializeField]
	private AimAssistWeaponSettings <AimAssistSettings>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private AutoFireWeaponSettings <AutoFireSettings>k__BackingField; //Field offset: 0x30
	[Range(0, 1)]
	[SerializeField]
	private float _viewportCircle; //Field offset: 0x44
	[CompilerGenerated]
	private float <MaxDistance>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <CircleRadius>k__BackingField; //Field offset: 0x4C

	public private AimAssistWeaponSettings AimAssistSettings
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		private set { } //Length: 28
	}

	public private AutoFireWeaponSettings AutoFireSettings
	{
		[CompilerGenerated]
		 get { } //Length: 17
		[CompilerGenerated]
		private set { } //Length: 14
	}

	public private float CircleRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MaxDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public BattleAssistanceWeaponViewDescription() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__18_0() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__18_1() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__18_2() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__18_3() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__18_4() { }

	[CompilerGenerated]
	public AimAssistWeaponSettings get_AimAssistSettings() { }

	[CompilerGenerated]
	public AutoFireWeaponSettings get_AutoFireSettings() { }

	[CompilerGenerated]
	public float get_CircleRadius() { }

	[CompilerGenerated]
	public float get_MaxDistance() { }

	[Conditional("DEVELOP")]
	public void GetCurrentValuesCheatsOnly(List<Func`1<Object>> values) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AimAssistSettings(AimAssistWeaponSettings value) { }

	[CompilerGenerated]
	private void set_AutoFireSettings(AutoFireWeaponSettings value) { }

	[CompilerGenerated]
	private void set_CircleRadius(float value) { }

	[CompilerGenerated]
	private void set_MaxDistance(float value) { }

	[Conditional("DEVELOP")]
	public void UpdateParametersCheatsOnly(float stickinessTime, float delayBeforeFire, float delayAfterFire, float maxFireDistance, float viewportCircle) { }

}

