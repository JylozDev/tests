namespace Models.Models.ClanBattleMembers;

public class ClanBattleMembersModel
{
	private readonly List<ClanBattleMemberSlotDescription> _free; //Field offset: 0x10
	private readonly Dictionary<ClanBattleMemberSlotDescription, ClanBattleMemberModel> _modelByMemberSlot; //Field offset: 0x18
	private readonly Dictionary<BattleCharacterSlotDescription, ClanBattleMemberModel> _modelByCharacterSlot; //Field offset: 0x20

	public ValueCollection<ClanBattleMemberSlotDescription, ClanBattleMemberModel> Values
	{
		 get { } //Length: 68
	}

	public ClanBattleMembersModel(ReferenceMapData<ClanBattleMemberSlotDescription, ClanBattleMemberData> clanMembersData, ClanBattleTeamPositionsData clanBattleTeamPositionsData) { }

	public void Add(BattleCharacterSlotDescription slotDescription, ClanRankDescription rank, string nickname) { }

	public void CharacterLeftBattle(BattleCharacterSlotDescription slotDescription, ClanBattleLeftReason leftReason) { }

	public ValueCollection<ClanBattleMemberSlotDescription, ClanBattleMemberModel> get_Values() { }

	public void Remove(BattleCharacterSlotDescription slotDescription) { }

	public bool TryGetModel(BattleCharacterSlotDescription slot, out ClanBattleMemberModel clanBattleMemberModel) { }

}

