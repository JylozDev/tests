namespace Game.Battle;

public static class CharacterNicknameRules
{

	private static bool AreBothClanBattleParticipants(BattleCharacterModel character, BattleModel battleModel) { }

	public static string GetNickname(BattleCharacterSlotModel slot, BattleModel battleModel, GlobalModel globalModel, out string clanTag) { }

	private static bool TryGetCharacter(BattleCharacterSlotModel slot, BattleModel battleModel, out BattleCharacterModel character) { }

	private static bool TryGetClanBattleAllyNickname(BattleCharacterSlotModel slot, BattleModel battleModel, BattleModeDescription battleMode, out string nickname) { }

	private static bool TryGetClanMemberNickname(BattleCharacterSlotModel slot, ClanModel clanModel, out string nickname) { }

	private static bool TryGetNickname(BattleCharacterSlotModel slot, BattleModel battleModel, GlobalModel globalModel, out string nickname, out string clanTag) { }

	private static bool TryGetPartyMemberNickname(BattleCharacterSlotModel slot, PartyModel partyModel, out string nickname) { }

	private static bool TryGetPlayerTeamMember(BattleCharacterSlotModel slot, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, out ClanBattleMemberModel memberModel) { }

	private static bool TryGetPublicNickname(BattleCharacterSlotModel slot, BattleModel battleModel, out string nickname) { }

	private static bool TryGetVisibleNickname(BattleCharacterSlotModel slot, BattleModel battleModel, GlobalModel globalModel, out string nickname) { }

}

