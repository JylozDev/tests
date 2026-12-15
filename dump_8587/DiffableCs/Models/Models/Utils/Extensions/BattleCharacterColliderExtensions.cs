namespace Models.Utils.Extensions;

public static class BattleCharacterColliderExtensions
{

	public static bool IsBattleCharacterWithDisabledCollisionsVsNonStaticColliders(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	public static bool IsDisabledCollisionsVsNonStaticColliders(BattleCharacterModel battleCharacter) { }

	public static bool IsDisabledCollisionsVsNonStaticColliders(IBattleCharacterStateModel battleCharacterState, KnockdownModel knockdownModel) { }

	public static bool IsDisabledCollisionsVsStaticVehicles(BattleCharacterModel battleCharacter) { }

	public static bool IsDisabledCollisionsVsStaticVehicles(IBattleCharacterStateModel battleCharacterState, KnockdownModel knockdownModel, RequestModel<Vector3> knockdownRequest) { }

}

