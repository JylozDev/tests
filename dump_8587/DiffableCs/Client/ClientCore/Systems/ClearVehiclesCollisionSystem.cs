namespace ClientCore.Systems;

public class ClearVehiclesCollisionSystem : IUpdateSystem
{
	private readonly IVehiclesCollisionsModel _vehiclesCollisionsModel; //Field offset: 0x10

	public ClearVehiclesCollisionSystem(IVehiclesCollisionsModel vehiclesCollisionsModel) { }

	public override void Update(ITick tick) { }

}

