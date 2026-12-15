namespace Models.Utils.InteractRules;

public static class InteractRules
{

	public static bool CheckDistance(IPositionModel selfPosition, IPositionModel otherPosition, float sqrDistanceLimit) { }

	public static bool CheckDistance(IPositionModel selfPosition, Vector3 otherPosition, float sqrDistanceLimit) { }

	public static bool CheckDistance(IPositionModel selfPosition, float otherX, float otherY, float otherZ, float sqrDistanceLimit) { }

	public static bool CheckInteract(int entityId, long now, BattleCharacterModel battleCharacterModel, WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, bool checkRaycast = true) { }

	public static bool CheckInteract(IInteractEntityModel interactEntityModel, long now, BattleCharacterModel battleCharacterModel, InteractRaycastModel interactRaycastModel, bool checkRaycast = true) { }

	public static bool IsCharacterInsideBase(BattleCharacterModel battleCharacterModel, PlotModel plotModel) { }

}

