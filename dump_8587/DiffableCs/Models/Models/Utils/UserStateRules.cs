namespace Models.Utils;

public static class UserStateRules
{

	public static bool CanConnectToRegion(bool userIsRequesting, UserRegionModel userRegionModel, long connectRegionCooldownEndTs, long now) { }

	private static bool CanFindBattle(bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel) { }

	private static bool CanFindBattleInRealm(RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel) { }

	public static bool CanFindPrisonRoom(bool isLeavingRegion, RegionUserRealmModel realmModel, bool isInPrison, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel) { }

	public static bool CanFindRegion(bool userIsRequesting, UserRegionModel userRegionModel, PublicIdModel publicIdModel) { }

	public static bool CanFindSectorCenterBattle(RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel, UserTargetBattleDescription targetBattleModel) { }

	public static bool CanJoinHubBattle(RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel, UserTargetBattleDescription targetBattleModel) { }

	public static bool CanJoinRealm(bool regionUserIsInRegion, bool isLeavingRegion, RegionUserRealmModel realmModel, bool regionUserIsRequesting, bool isRealmSessionConvertedToYears, RegionUserBattleRoomModel battleRoomModel) { }

	public static bool CanJoinSettlementBattle(long now, RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel, ExpiringResourceModel joinSettlementExpiringResource, UserTargetBattleDescription targetBattleModel, RegionUserSettlementModel settlementModel, SectorDescription sector, SettlementDescription settlement) { }

	public static bool CanJoinShooterBattle(long now, RegionUserRealmModel realmModel, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel, bool isInParty, bool regionUserPartyIsRequesting, RegionUserClanModel clanModel, bool changePlotAddressModelIsActive, RegionUserBuySettlementModel buySettlementModel, ExpiringResourceModel joinShooterExpiringResource, UserTargetBattleDescription targetBattleModel) { }

	public static bool CanLeaveFromParty(RegionUserRealmModel realmModel, bool regionUserPartyIsRequesting, bool regionUserIsRequesting, RegionUserBattleRoomModel battleRoomModel) { }

	public static bool CanLeaveFromRealm(RegionUserBattleRoomModel battleRoomModel, RegionUserClanModel clanModel, RegionUserRealmModel realmModel, bool regionUserIsRequesting, bool partyModelIsRequesting, bool buySettlementModelIsActive, long now) { }

	public static bool CanLeaveFromRegionByRegionUserModel(RegionUserRealmModel regionUserRealmModel, bool regionUserIsRequesting, UserBattleStateDescription battleState) { }

	public static bool CanLeaveFromRegionByUserRegionModel(bool userIsRequesting, UserRegionModel userRegionModel, long now) { }

	public static bool CanPerformNotInBattleActions(RegionUserBattleRoomModel battleRoomModel) { }

	public static bool CanRegister(bool userIsRequesting, UserRegionModel userRegionModel, PublicIdModel publicIdModel) { }

	public static bool CanRename(long now, bool userIsRequesting, UserRegionModel userRegionModel, PublicIdModel publicIdModel, RenameModel renameModel, long renameCooldownEndTs) { }

	public static bool CanSubscribeRealmInfo(long now, RegionUserRealmModel realmModel, bool isSubscribed, bool regionUserIsRequesting, bool regionUserPartyIsRequesting, bool regionUserClanIsRequesting) { }

	public static bool CanUnbindPublicId(bool userIsRequesting, UserRegionModel userRegionModel, PublicIdModel publicIdModel) { }

}

