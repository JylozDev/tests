namespace Models.References;

public class BattleStanceDescription : EnumItem
{
	private static readonly Enum<BattleStanceDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BattleStanceDescription <Disabled>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BattleStanceDescription <Weapon>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly BattleStanceDescription <Boxing>k__BackingField; //Field offset: 0x18

	public static BattleStanceDescription Boxing
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleStanceDescription Disabled
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<BattleStanceDescription> Enum
	{
		 get { } //Length: 78
	}

	public static BattleStanceDescription Weapon
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static BattleStanceDescription() { }

	private BattleStanceDescription(string id) { }

	[CompilerGenerated]
	public static BattleStanceDescription get_Boxing() { }

	[CompilerGenerated]
	public static BattleStanceDescription get_Disabled() { }

	public static ReadOnlyEnum<BattleStanceDescription> get_Enum() { }

	[CompilerGenerated]
	public static BattleStanceDescription get_Weapon() { }

}

