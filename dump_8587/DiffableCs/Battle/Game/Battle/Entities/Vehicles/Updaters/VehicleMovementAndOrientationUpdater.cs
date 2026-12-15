namespace Game.Battle.Entities.Vehicles.Updaters;

public class VehicleMovementAndOrientationUpdater : IUpdater
{
	private readonly VehiclePhysicsDataModel _physicsDataModel; //Field offset: 0x10
	private readonly SetMovementModel _movementModel; //Field offset: 0x18
	private readonly VehicleRotationModel _rotationModel; //Field offset: 0x20

	public VehicleMovementAndOrientationUpdater(VehiclePhysicsDataModel physicsDataModel, SetMovementModel movementModel, VehicleRotationModel rotationModel) { }

	public override void Update() { }

}

