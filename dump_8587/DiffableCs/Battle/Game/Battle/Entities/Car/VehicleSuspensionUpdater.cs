namespace Game.Battle.Entities.Car;

public class VehicleSuspensionUpdater : IUpdater
{
	private readonly VehicleSuspensionLimitCollisionModel _suspensionLimitCollisionModel; //Field offset: 0x10
	private readonly Event _vehicleSuspension; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private bool _isHit; //Field offset: 0x28

	public VehicleSuspensionUpdater(VehicleSuspensionLimitCollisionModel suspensionLimitCollisionModel, Event vehicleSuspension, GameObject soundEmitter) { }

	public override void Update() { }

}

