namespace Game.Battle;

public class ClanBattleTeamMembersModel
{
	public readonly HashSet<ClanBattleMemberModel> ActiveMembers; //Field offset: 0x10
	public readonly HashSet<ClanBattleMemberModel> LeftOrDeadMembers; //Field offset: 0x18
	public readonly Dictionary<BattleCharacterSlotDescription, ClanBattleMemberModel> ModelByCharacterSlot; //Field offset: 0x20

	public ClanBattleTeamMembersModel() { }

	public void Clear() { }

}

