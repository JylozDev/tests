namespace Models.References;

public class BattleUserTypeDescription : EnumItem
{
	private static readonly Enum<BattleUserTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BattleUserTypeDescription <Player>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BattleUserTypeDescription <Observer>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<BattleUserTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static BattleUserTypeDescription Observer
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleUserTypeDescription Player
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static BattleUserTypeDescription() { }

	private BattleUserTypeDescription(string id) { }

	public static ReadOnlyEnum<BattleUserTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public static BattleUserTypeDescription get_Observer() { }

	[CompilerGenerated]
	public static BattleUserTypeDescription get_Player() { }

}

