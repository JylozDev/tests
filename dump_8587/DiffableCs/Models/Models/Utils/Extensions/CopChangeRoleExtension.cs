namespace Models.Utils.Extensions;

public static class CopChangeRoleExtension
{
	internal enum CheckCharacterError : int
	{
		CanNotPerformIdleActions = 0,
		CurrentRoleIsNotRequired = 1,
		CharacterIsFarAway = 2,
		RewardBoxNotEmpty = 3,
		Detained = 4,
		ChangeRoleCooldown = 5,
	}


	public static bool CanBeRecruitedCop(long now, BattleCharacterModel characterModel) { }

	public static bool CheckCharacter(BattleCharacterModel model, bool isInitiator, long now, PlayerRoleDescription requiredRole, PlayerRoleDescription newRole, int copPointEntityId, WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, Vector3 changeRolePoint, bool isCopRewardBoxEmpty, bool isDetained, out CheckCharacterError error) { }

	private static bool CheckPosition(IPositionModel positionModel, Vector3 changeRolePoint, float sqrDistance) { }

}

