namespace Models.Models.WorldModel.TeleportWorld;

public class TeleportWorldModel
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly WorldTickData _worldTickData; //Field offset: 0x18

	public TeleportWorldModel(PhysicsSceneModel physicsSceneModel, WorldTickData worldTickData) { }

	public void TeleportBattleCharacter(BattleCharacterModel battleCharacterModel, in Vector3 teleportPosition, in Vector3 teleportLookDirection, long now, bool saveCollisionData) { }

	public void TeleportSimpleDotPhysicsEntity(ITransformModel transform, ISimpleDotPhysicsSourceModel physicsSource, ISimpleDotPhysicsStateModel physicsState, PhysicsAwakeObserverModel physicsAwakeObserver, in Vector3 teleportPosition, long now) { }

	public void TeleportVehicle(VehicleModel vehicleModel, in Vector3 teleportPosition, in Quaternion teleportOrientation, in Vector3 linearVelocity, in Vector3 angularVelocity) { }

}

