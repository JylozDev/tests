namespace Game.Battle.Player;

public static class OwnerRules
{
	internal enum OwnerStatus : int
	{
		Public = 0,
		SelfOwner = 1,
		PartyMemberOwner = 2,
		EnemyOwner = 3,
	}


	public static OwnerStatus GetOwnerStatus(int entityId, BattleModel battleModel) { }

	public static bool IsClanBattleAndPlayerInSameClan(int entityId, BattleModeDescription battleMode, ClanModel clanModel, WorldEntitiesModel worldEntitiesModel) { }

	public static bool IsFriendlyPublicId(long ownerPublicId, GlobalModel globalModel) { }

	public static bool IsOwnedByPlayer(int playerId, BattleModel battleModel, PlotSlotDescription plotSlotDescription) { }

	public static bool IsOwnedByPlayerOrHisPartyMember(int entityId, GlobalModel globalModel, BattleModel battleModel) { }

	public static bool IsOwnedByPlayerOrHisPartyMemberOrNeutral(int entityId, BattleModel battleModel) { }

	public static bool TryGetOwnerPublicId(int entityId, WorldEntitiesModel worldEntitiesModel, out long ownerPublicId) { }

}

