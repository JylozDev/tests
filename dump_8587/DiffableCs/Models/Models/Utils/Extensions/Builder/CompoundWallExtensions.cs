namespace Models.Utils.Extensions.Builder;

public static class CompoundWallExtensions
{

	public static CompoundWallEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static LocationCompoundWallDescription BuildLocationDescription(CompoundWallDescription description, PlotModel plotModel, CompoundWallEntityIds entityIds) { }

	public static int GetAssetsTotalValue(ICompoundWallModel compoundWallModel, WorldEntitiesModel worldEntitiesModel) { }

	public static bool HasLootEntity(PlotModel plotModel) { }

	public static bool HasLootInside(ICompoundWallModel compoundWallModel, WorldEntitiesModel worldEntitiesModel) { }

}

