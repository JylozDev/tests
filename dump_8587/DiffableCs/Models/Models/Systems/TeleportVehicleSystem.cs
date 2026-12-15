namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "request", "Position", "Orientation", "LinearVelocity", "AngularVelocity"})]
public class TeleportVehicleSystem : System<ValueTuple`2<Int32, RequestModel`1<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>>>>
{
	private readonly VehiclesWorldModel _vehicles; //Field offset: 0x38
	private readonly TeleportWorldModel _teleportWorldModel; //Field offset: 0x40

	public TeleportVehicleSystem(VehiclesWorldModel vehicles, TeleportWorldModel teleportWorldModel) { }

	private void HandleCarTeleport(CarModel car) { }

	protected virtual void Tick(ITick tick) { }

}

