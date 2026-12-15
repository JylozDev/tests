namespace Models.ReferencesProject.Descriptions;

public static class BattleModeDescriptions
{
	private static readonly Enum<BattleModeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BattleModeDescription <Settlement>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BattleModeDescription <Shooter>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly BattleModeDescription <ClanBattle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly BattleModeDescription <Prison>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly BattleModeDescription <Hub>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly BattleModeDescription <SectorCenter>k__BackingField; //Field offset: 0x30

	public static BattleModeDescription ClanBattle
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<BattleModeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static BattleModeDescription Hub
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleModeDescription Prison
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleModeDescription SectorCenter
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleModeDescription Settlement
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleModeDescription Shooter
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static BattleModeDescriptions() { }

	[CompilerGenerated]
	public static BattleModeDescription get_ClanBattle() { }

	public static ReadOnlyEnum<BattleModeDescription> get_Enum() { }

	[CompilerGenerated]
	public static BattleModeDescription get_Hub() { }

	[CompilerGenerated]
	public static BattleModeDescription get_Prison() { }

	[CompilerGenerated]
	public static BattleModeDescription get_SectorCenter() { }

	[CompilerGenerated]
	public static BattleModeDescription get_Settlement() { }

	[CompilerGenerated]
	public static BattleModeDescription get_Shooter() { }

	private static BattleModeDescription New(string id, bool canTakeItemInHands, bool canDealDamage, long cargoRemoveDelay, int cargoMaxCount) { }

}

