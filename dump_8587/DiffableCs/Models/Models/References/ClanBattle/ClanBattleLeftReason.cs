namespace Models.References.ClanBattle;

public class ClanBattleLeftReason : EnumItem
{
	private static readonly Enum<ClanBattleLeftReason> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ClanBattleLeftReason <Dead>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly ClanBattleLeftReason <Flee>k__BackingField; //Field offset: 0x10

	public static ClanBattleLeftReason Dead
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<ClanBattleLeftReason> Enum
	{
		 get { } //Length: 78
	}

	public static ClanBattleLeftReason Flee
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static ClanBattleLeftReason() { }

	private ClanBattleLeftReason(string id) { }

	[CompilerGenerated]
	public static ClanBattleLeftReason get_Dead() { }

	public static ReadOnlyEnum<ClanBattleLeftReason> get_Enum() { }

	[CompilerGenerated]
	public static ClanBattleLeftReason get_Flee() { }

}

