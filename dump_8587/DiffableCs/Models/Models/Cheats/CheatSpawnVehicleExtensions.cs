namespace Models.Cheats;

public static class CheatSpawnVehicleExtensions
{

	public static ValueTuple<Vector3, Quaternion> CalculateClosestParkingSpawnPosition(LocationDescription location, BattleCharacterModel battleCharacter) { }

	public static ValueTuple<Vector3, Quaternion> CalculateInFrontOfPlayerSpawnPosition(BattleCharacterModel battleCharacter) { }

	public static ValueTuple<Vector3, Quaternion> CalculateSpawnPosition(CheatSpawnVehicleTransformType transformType, LocationDescription location, BattleCharacterModel battleCharacter, in Vector3 customPosition, in Quaternion customOrientation) { }

	private static ValueTuple<Vector3, Quaternion> FindAnyClosestLocationSpawnPoint(LocationDescription location, in Vector3 sourcePosition) { }

	private static ValueTuple<Vector3, Quaternion, Single> FindClosestSpawnPoint(IReadOnlyList<LocationVehicleSpawnPointDescription> points, in Vector3 sourcePosition, in ValueTuple<Vector3, Quaternion, Single>& progress) { }

}

