namespace Models.Utils.Extensions.Vehicles;

public static class VehicleInteractExtensions
{

	public static bool IsBattleCharacterSpawnVehicleOnCooldown(BattleCharacterModel battleCharacter, long ts) { }

	private static bool IsClanBattleTeammateVehicle(BattleModeDescription battleMode, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, int characterEntityId, VehicleOwnerModel vehicleCharacterOwner, ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwnerModel) { }

	private static bool IsPartyTeammateVehicle(IParties parties, int characterEntityId, PartyVehicleOwnerModel vehiclePartyOwner) { }

	private static bool IsPartyVehicle(IParties parties, int characterEntityId, string vehiclePartyOwnerId) { }

	private static bool IsSelfOwner(long characterPublicId, VehicleOwnerModel vehicleCharacterOwner) { }

	public static bool IsVehicleAvailableForInteraction(VehicleModel vehicle) { }

	public static bool IsVehicleAvailableForInteraction(CarModel car) { }

	public static bool IsVehicleAvailableForInteraction(HelicopterModel helicopter) { }

	public static bool IsVehicleAvailableForInteraction(VehicleWaterModel water) { }

	public static bool IsVehicleAvailableForInteraction(WorldEntitiesModel worldEntitiesModel, int vehicleEntityId) { }

	public static bool IsVehicleAvailableForInteraction(VehiclesWorldModel vehicles, int vehicleEntityId) { }

	public static bool IsVehicleFriendly(IParties parties, BattleModeDescription battleMode, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, int characterEntityId, long characterPublicId, VehicleOwnerModel vehicleCharacterOwner, PartyVehicleOwnerModel vehiclePartyOwner, ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwner) { }

	public static bool IsVehicleGroupAvailableForRole(PlayerRoleDescription role, VehicleGroupType vehicleGroupType) { }

	public static bool IsVehicleUnowned(IPrimitiveModel<Boolean> vehicleIsUnowned) { }

}

