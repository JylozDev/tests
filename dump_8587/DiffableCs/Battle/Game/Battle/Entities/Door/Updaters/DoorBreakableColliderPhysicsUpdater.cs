namespace Game.Battle.Entities.Door.Updaters;

public class DoorBreakableColliderPhysicsUpdater : IUpdater
{
	private readonly DoorBreakableColliderModel _breakableColliderServerModel; //Field offset: 0x10
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x18
	private bool _isBroken; //Field offset: 0x20

	public DoorBreakableColliderPhysicsUpdater(DoorBreakableColliderModel breakableColliderServerModel, PhysicsSceneModel physicsSceneModel) { }

	public override void Update() { }

}

