namespace Models.References;

[BinarySerializable]
public class BattleModeConfig
{
	[CompilerGenerated]
	private readonly Func<BattleModeDescription> <SettlementFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<BattleModeDescription> <ShooterFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<BattleModeDescription> <ClanBattleFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<BattleModeDescription> <PrisonFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<BattleModeDescription> <HubFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<BattleModeDescription> <SectorCenterFunc>k__BackingField; //Field offset: 0x38

	public BattleModeDescription ClanBattle
	{
		 get { } //Length: 37
	}

	public Func<BattleModeDescription> ClanBattleFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleModeDescription Hub
	{
		 get { } //Length: 37
	}

	public Func<BattleModeDescription> HubFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleModeDescription Prison
	{
		 get { } //Length: 37
	}

	public Func<BattleModeDescription> PrisonFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleModeDescription SectorCenter
	{
		 get { } //Length: 37
	}

	public Func<BattleModeDescription> SectorCenterFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleModeDescription Settlement
	{
		 get { } //Length: 37
	}

	public Func<BattleModeDescription> SettlementFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleModeDescription Shooter
	{
		 get { } //Length: 37
	}

	public Func<BattleModeDescription> ShooterFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleModeConfig(Func<BattleModeDescription> settlementFunc, Func<BattleModeDescription> shooterFunc, Func<BattleModeDescription> clanBattleFunc, Func<BattleModeDescription> prisonFunc, Func<BattleModeDescription> hubFunc, Func<BattleModeDescription> sectorCenterFunc) { }

	public BattleModeDescription get_ClanBattle() { }

	[CompilerGenerated]
	public Func<BattleModeDescription> get_ClanBattleFunc() { }

	public BattleModeDescription get_Hub() { }

	[CompilerGenerated]
	public Func<BattleModeDescription> get_HubFunc() { }

	public BattleModeDescription get_Prison() { }

	[CompilerGenerated]
	public Func<BattleModeDescription> get_PrisonFunc() { }

	public BattleModeDescription get_SectorCenter() { }

	[CompilerGenerated]
	public Func<BattleModeDescription> get_SectorCenterFunc() { }

	public BattleModeDescription get_Settlement() { }

	[CompilerGenerated]
	public Func<BattleModeDescription> get_SettlementFunc() { }

	public BattleModeDescription get_Shooter() { }

	[CompilerGenerated]
	public Func<BattleModeDescription> get_ShooterFunc() { }

}

