namespace Models.Models.GridModel;

public static class GridModel
{

	public static void InitEntity(float x, float y, IRegularGrids grids, LocationReplicationGridDescription locationReplicationGridDescription, IEntityGridModels entityGridModels, EntityAoiModel aoiModel) { }

	private static void InitEntityGridModel(float x, float y, IRegularGrid grid, EntityGridModel entityGridModel, GridAreasModel gridAreasModel, ReplicationGridLayerDescription replicationGridLayerDescription) { }

	public static bool UpdateEntityGridModel(float x, float y, IRegularGrid grid, EntityGridModel entityGridModel) { }

	private static void UpdateGridArea(int cellX, int cellY, IRegularGrid grid, int radius, GridCellsArea area) { }

	public static void UpdateGridAreas(int cellX, int cellY, IRegularGrid grid, GridAreasModel gridAreasModel, ReplicationGridLayerDescription replicationGridLayerDescription) { }

}

