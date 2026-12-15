namespace ClientCore.Extensions;

public static class CharactersRuntimeModelsExtensions
{

	private static void SetLookDirection(in Vector3 value, LookDirectionModel lookDirection) { }

	private static void SetPositionAndOrientation(in Vector3 position, float rx, float ry, float rz, ITransformModel transform) { }

	public static void UpdateCharacterByReplicatedData(BattleCharacterModel battleCharacterModel) { }

	public static void UpdateCharacterByVehicleSeat(BattleCharacterModel battleCharacterModel, Vector3 seatWorldPosition, Quaternion seatWorldOrientation) { }

	public static void UpdateCharacterEmotionByReplicatedData(BattleCharacterModel battleCharacterModel, ContentCacheModel contentCacheModel) { }

}

