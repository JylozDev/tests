namespace Models.Systems;

public class VehicleVsCharacterCollisionClientSystem : VehicleVsCharacterCollisionSystem
{

	public VehicleVsCharacterCollisionClientSystem(PhysicsSceneModel physicsSceneModel, Dictionary<Int32, BattleCharacterModel> battleCharacters, LocationDescription location, PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> vehicleVsCharacterSpecialCollisions) { }

	protected virtual void ApplyKnockdown(long now, BattleCharacterModel battleCharacter, VehicleModel vehicle, in Vector3 vehiclePosition, in Quaternion vehicleOrientation) { }

}

