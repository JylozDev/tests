namespace Models.Utils.Extensions;

public static class PlotAccessExtensions
{

	public static bool HasPlotContainerAccess(PlotContainerModel plotContainerModel, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static bool HasShelvingAccess(ShelvingModel shelvingModel, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static bool HasStorageBoxAccess(StorageBoxModel storageBoxModel, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static bool HasVehicleTrunkAccess(IPlotVehicleModel plotVehicleModel, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	private static bool IsEntityBreached(BreachStateEntityModel breachStateEntityModel) { }

	public static bool IsOwner(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel) { }

	public static bool IsOwnerOrPartyAccess(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

}

