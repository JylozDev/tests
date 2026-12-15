namespace Models.Utils.Extensions.Builder;

public static class OutbuildingExtensions
{

	public static void AddFirstAidPlayerData(BattleCharacterModel battleCharacterModel, OutbuildingSlotDescription outbuildingSlot, FirstAidCabinetSlotDescription firstAidCabinetSlot) { }

	public static OutbuildingEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static LocationOutbuildingDescription BuildLocationDescription(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlotDescription) { }

	public static void CalculateAssetsValues(RealmAssetsValuesCounter counter, OutbuildingModel outbuildingModel, WorldEntitiesModel worldEntitiesModel) { }

	public static void ClearFirstAidPlayerData(BattleCharacterModel battleCharacterModel) { }

	public static void ClearFirstAidPlayerData(BattleCharacterModel battleCharacterModel, OutbuildingSlotDescription outbuildingSlot) { }

	public static int GetAssetsValueAvailableForRaid(OutbuildingModel outbuildingModel, WorldEntitiesModel worldEntitiesModel) { }

	public static ValueTuple<Int32, Int32> GetBreachedAndTotalStoragesCounts(OutbuildingModel outbuildingModel) { }

	public static bool HasBreachedItemWithActiveTimer(OutbuildingModel outbuildingModel, long now) { }

	public static bool HasLootEntity(PlotModel plotModel, OutbuildingSlotDescription slotDescription) { }

	public static bool HasLootInside(OutbuildingModel outbuildingModel, WorldEntitiesModel worldEntitiesModel) { }

	public static void RemoveFirstAidPlayerData(BattleCharacterModel battleCharacterModel, OutbuildingSlotDescription outbuildingSlot, FirstAidCabinetSlotDescription firstAidCabinetSlot) { }

	public static bool TryGetOutbuildingSpawnPoint(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlot, out OrientedPoint spawnPoint) { }

	public static bool TryGetOutbuildingsSpawnPoint(PlotModel plotModel, out OrientedPoint spawnPoint) { }

	public static void UpdateFirstAidPlayerData(BattleCharacterModel battleCharacterModel, PlotModel plotModel) { }

}

