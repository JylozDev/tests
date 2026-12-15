namespace Models.References.Character;

public class DeathReasonDescription : EnumItem
{
	private static readonly Enum<DeathReasonDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly DeathReasonDescription <PlayerDamage>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly DeathReasonDescription <FallDamage>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly DeathReasonDescription <VelocityDamage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly DeathReasonDescription <Drowned>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly DeathReasonDescription <UnderLocation>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly DeathReasonDescription <Suicide>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly DeathReasonDescription <DamageZone>k__BackingField; //Field offset: 0x38

	public static DeathReasonDescription DamageZone
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static DeathReasonDescription Drowned
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<DeathReasonDescription> Enum
	{
		 get { } //Length: 78
	}

	public static DeathReasonDescription FallDamage
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static DeathReasonDescription PlayerDamage
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static DeathReasonDescription Suicide
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static DeathReasonDescription UnderLocation
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static DeathReasonDescription VelocityDamage
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static DeathReasonDescription() { }

	private DeathReasonDescription(string id) { }

	[CompilerGenerated]
	public static DeathReasonDescription get_DamageZone() { }

	[CompilerGenerated]
	public static DeathReasonDescription get_Drowned() { }

	public static ReadOnlyEnum<DeathReasonDescription> get_Enum() { }

	[CompilerGenerated]
	public static DeathReasonDescription get_FallDamage() { }

	[CompilerGenerated]
	public static DeathReasonDescription get_PlayerDamage() { }

	[CompilerGenerated]
	public static DeathReasonDescription get_Suicide() { }

	[CompilerGenerated]
	public static DeathReasonDescription get_UnderLocation() { }

	[CompilerGenerated]
	public static DeathReasonDescription get_VelocityDamage() { }

}

