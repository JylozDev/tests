namespace Models.Utils.Extensions.Builder;

public static class BuilderDoorExtensions
{

	public static int BuildEntityId(IEntityIdGenerator entityIdGenerator) { }

	public static LocationBuilderDoorDescription BuildLocationBuilderDescription(int builderDoorEntityId, InteractDescription interactDescription, OrientedPoint point, Vector3 interactPoint, PlotDoorDescription plotDoorDescription) { }

	public static void ClearPlotStateValue(BuilderDoorModel builderDoorModel) { }

	public static void SetDefaultState(DoorModel doorModel) { }

	public static void SetDefaultState(DatabaseDoorData doorData) { }

	public static void SetLocationStartValues(LocationDoorModel locationDoorModel, BattleModeDescription battleModeDescription) { }

}

