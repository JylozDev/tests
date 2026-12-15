namespace Game.Battle;

public class ClanBattleTeamsCacheModel
{
	public readonly ClanBattleTeamMembersModel Attackers; //Field offset: 0x10
	public readonly ClanBattleTeamMembersModel Defenders; //Field offset: 0x18
	[CompilerGenerated]
	private ClanBattleTeamDescription <PlayerTeam>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ClanBattleMemberSlotDescription <PlayerTeamSlot>k__BackingField; //Field offset: 0x28

	public ClanBattleTeamDescription PlayerTeam
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanBattleMemberSlotDescription PlayerTeamSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanBattleTeamsCacheModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public ClanBattleTeamDescription get_PlayerTeam() { }

	[CompilerGenerated]
	public ClanBattleMemberSlotDescription get_PlayerTeamSlot() { }

	public bool IsAlly(BattleCharacterSlotDescription slotDescription) { }

	[CompilerGenerated]
	public void set_PlayerTeam(ClanBattleTeamDescription value) { }

	[CompilerGenerated]
	public void set_PlayerTeamSlot(ClanBattleMemberSlotDescription value) { }

	public bool TryGetClanBattleTeam(out ClanBattleTeamMembersModel teamMembersModel) { }

}

