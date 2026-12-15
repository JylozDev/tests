namespace Game.Battle.EntityModel.Door;

public class DoorPhysicsStateUpdater : IUpdater
{
	private readonly DoorModel _serverModel; //Field offset: 0x10
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x18
	private DoorStateDescription _lastState; //Field offset: 0x20

	public DoorPhysicsStateUpdater(DoorModel serverModel, PhysicsSceneModel physicsSceneModel) { }

	public override void Update() { }

}

