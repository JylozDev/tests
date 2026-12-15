namespace Game.Battle.Entities.Plot;

public static class PlotBuildingRules
{

	public static bool CharacterIsInsideEnemyPlot(BattleModel battleModel, BattleCharacterModel character) { }

	public static PlotModel GetCurrentPlotModelWithCharacter(BattleCharacterModel character, BattleModel battleModel, PlotModel prevModel) { }

	public static ValueTuple<Vector3, Quaternion> GetPlotRentMarkerPoint(OrientedPoint spotPoint) { }

	public static ValueTuple<Vector3, Quaternion> GetPlotRentSignPoint(OrientedPoint spotPoint) { }

	public static bool IsPlayerInOwnBase(PlayerEntityModel player) { }

	public static bool TryGetPlotWithCharacter(WorldEntitiesModel worldEntitiesModel, BattleCharacterModel character, out PlotModel plotModel) { }

}

