namespace Game.Battle.Target;

public static class InteractAreasRules
{
	public static int RegularGridCellSize; //Field offset: 0x0
	public static float PlayerRadius; //Field offset: 0x4

	private static InteractAreasRules() { }

	public static bool CheckInside(Vector3 pivot, InteractAreasTargetObject targetObject) { }

	public static int GenerateGridId(InteractAreasNearPlayerModel nearModel) { }

	public static void SetNear(InteractAreasNearPlayerModel nearModel, int id) { }

	public static void UnsetNear(InteractAreasNearPlayerModel nearModel, int id) { }

}

