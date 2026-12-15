namespace Models.Models.BattleData;

public class BattleData : IBattleData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BattleCharacterSlotDescription, BattleCharacterSlotData> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal BattleCharacterSlotData <.ctor>b__1_0(BattleCharacterSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly WorldData <WorldData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CopsRoleData <CopsRoleData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CitizensRoleData <CitizensRoleData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly RobbersRoleData <RobbersRoleData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly WorldSettingsOverrideData <WorldSettingsOverrideData>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ShooterData <ShooterData>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly SettlementData <SettlementData>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ClanBattleData <ClanBattleData>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ClanBattleTeamPositionsData <ClanBattleAttackTeamPositionsData>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ClanBattleTeamPositionsData <ClanBattleDefendTeamPositionsData>k__BackingField; //Field offset: 0x58

	public override CitizensRoleData CitizensRoleData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ClanBattleTeamPositionsData ClanBattleAttackTeamPositionsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ClanBattleData ClanBattleData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ClanBattleTeamPositionsData ClanBattleDefendTeamPositionsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CopsRoleData CopsRoleData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override RobbersRoleData RobbersRoleData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override SettlementData SettlementData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ShooterData ShooterData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override WorldData WorldData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override WorldSettingsOverrideData WorldSettingsOverrideData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleData(LocationDescription location, BattleModeDescription battleMode, BattleSettingsDescription battleSettings, LocationBoundsModel locationBoundsModel) { }

	public BattleData(LocationDescription location, BattleModeDescription battleMode, BattleSettingsDescription battleSettings, LocationBoundsModel locationBoundsModel, SettlementData settlementData) { }

	[CompilerGenerated]
	public override CitizensRoleData get_CitizensRoleData() { }

	[CompilerGenerated]
	public override ClanBattleTeamPositionsData get_ClanBattleAttackTeamPositionsData() { }

	[CompilerGenerated]
	public override ClanBattleData get_ClanBattleData() { }

	[CompilerGenerated]
	public override ClanBattleTeamPositionsData get_ClanBattleDefendTeamPositionsData() { }

	[CompilerGenerated]
	public override CopsRoleData get_CopsRoleData() { }

	[CompilerGenerated]
	public override RobbersRoleData get_RobbersRoleData() { }

	[CompilerGenerated]
	public override SettlementData get_SettlementData() { }

	[CompilerGenerated]
	public override ShooterData get_ShooterData() { }

	[CompilerGenerated]
	public override WorldData get_WorldData() { }

	[CompilerGenerated]
	public override WorldSettingsOverrideData get_WorldSettingsOverrideData() { }

}

