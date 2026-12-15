namespace ClientCore.Systems;

public class ClearVehicleBreakableCollidersCollisionSystem : IUpdateSystem
{
	private readonly IVehicleCollisionsWithBreakableCollidersModel _vehicleCollisionsWithBreakableCollidersModel; //Field offset: 0x10

	public ClearVehicleBreakableCollidersCollisionSystem(IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel) { }

	public override void Update(ITick tick) { }

}

