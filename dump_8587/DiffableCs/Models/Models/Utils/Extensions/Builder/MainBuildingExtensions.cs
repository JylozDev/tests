namespace Models.Utils.Extensions.Builder;

public static class MainBuildingExtensions
{

	public static void AddFirstAidPlayerData(BattleCharacterModel battleCharacterModel, FirstAidCabinetSlotDescription firstAidCabinetSlot) { }

	public static MainBuildingEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static LocationMainBuildingDescription BuildLocationDescription(PlotModel plotModel, MainBuildingDescription description, MainBuildingEntityIds entityIds) { }

	public static LocationNpcDescription BuildNpcDescription(LocationMainBuildingDescription locationMainBuildingDescription, MainBuildingEntityIds entityIds) { }

	public static LocationPlanningBoardDescription BuildPlanningBoardDescription(LocationMainBuildingDescription locationMainBuildingDescription, MainBuildingEntityIds entityIds) { }

	public static void CalculateAssetsValues(RealmAssetsValuesCounter counter, IMainBuildingModel mainBuildingModel, WorldEntitiesModel worldEntitiesModel) { }

	public static void ClearFirstAidPlayerData(BattleCharacterModel battleCharacterModel) { }

	public static int GetAssetsValueAvailableForRaid(IMainBuildingModel mainBuildingModel, WorldEntitiesModel worldEntitiesModel) { }

	public static ValueTuple<Int32, Int32> GetBreachedAndTotalStoragesCounts(IMainBuildingModel mainBuildingModel) { }

	public static LaunderingState GetMoneyWorkbenchState(PlotModel plotModel, long now) { }

	public static bool HasBreachedItemWithActiveTimer(IMainBuildingModel mainBuildingModel, long now) { }

	public static bool HasLootEntity(PlotModel plotModel) { }

	public static bool HasLootInside(PlotModel plotModel, WorldEntitiesModel worldEntitiesModel) { }

	public static void RemoveFirstAidPlayerData(BattleCharacterModel battleCharacterModel, FirstAidCabinetSlotDescription firstAidCabinetSlot) { }

	public static bool TryGetDefaultSpawnPoint(PlotModel plotModel, out OrientedPoint spawnPoint) { }

	public static void UpdateFirstAidPlayerData(BattleCharacterModel battleCharacterModel, PlotModel plotModel) { }

}

