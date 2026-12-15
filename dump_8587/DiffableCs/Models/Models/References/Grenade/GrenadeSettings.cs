namespace Models.References.Grenade;

public static class GrenadeSettings
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__22_0(int type) { }

	}

	public const int GrenadesMaxCount = 40; //Field offset: 0x0
	public static readonly Func<Int32, Boolean> GrenadeFlyBodyTypeFilter; //Field offset: 0x0
	private const int GrenadeFlyBodyTypeExcludeFilter = 1024; //Field offset: 0x0
	public const int BlindEffectDuration = 3500; //Field offset: 0x0
	public const int ExpectedHeavyEffectsCountPerGrenade = 3; //Field offset: 0x0
	public const int MaxHeavyEffectsCountPerTick = 10; //Field offset: 0x0
	public const long RemoveDelayTime = 3000; //Field offset: 0x0
	public const int MaxReflectionsCount = 2; //Field offset: 0x0
	public const int MaxPostNormalReflectionsCount = 2; //Field offset: 0x0
	public const float DynamicVerticalReflectionVelocity = 4; //Field offset: 0x0
	public const float HorizontalReflectionPercent = 0,5; //Field offset: 0x0
	public const float VerticalReflectionPercent = 0,2; //Field offset: 0x0
	public const float AirResistance = 2; //Field offset: 0x0
	public const float Gravity = 13; //Field offset: 0x0
	public const float StartVerticalVelocity = 6; //Field offset: 0x0
	public const float StartForwardVelocity = 22; //Field offset: 0x0
	public const float DynamicHorizontalReflectionVelocity = 8; //Field offset: 0x0
	public static readonly Quaternion[] DynamicReflectionsMods; //Field offset: 0x8
	public static readonly CharacterSpeed CharacterSpeedWithGrenadeInHand; //Field offset: 0x10
	public static readonly CharacterSpeed CharacterSpeedOnGrenadeThrowOrHold; //Field offset: 0x18
	private static readonly Dictionary<DamageTypeDescription, Int64> _damageImmuneDurations; //Field offset: 0x20

	private static GrenadeSettings() { }

	public static long GetDamageImmuneDuration(DamageTypeDescription damageType) { }

}

