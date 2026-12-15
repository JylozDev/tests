namespace Models.ReferencesProject.Descriptions;

public static class BattlePartyModeDescriptions
{
	private static readonly Enum<BattlePartyModeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BattlePartyModeDescription <Solo>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BattlePartyModeDescription <Party>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<BattlePartyModeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static BattlePartyModeDescription Party
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattlePartyModeDescription Solo
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static BattlePartyModeDescriptions() { }

	public static ReadOnlyEnum<BattlePartyModeDescription> get_Enum() { }

	[CompilerGenerated]
	public static BattlePartyModeDescription get_Party() { }

	[CompilerGenerated]
	public static BattlePartyModeDescription get_Solo() { }

	private static BattlePartyModeDescription New(string id, bool hasPartySizeBonus) { }

}

