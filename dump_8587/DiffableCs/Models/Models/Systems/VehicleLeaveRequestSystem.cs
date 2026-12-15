namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"enterLeaveVehicleRequest", "stateModel", "vehicleLeave"})]
public class VehicleLeaveRequestSystem : System<ValueTuple`3<EnterLeaveVehicleRequestModel, IBattleCharacterStateModel, VehicleLeaveModel>>
{

	public VehicleLeaveRequestSystem() { }

	protected virtual void Tick(ITick tick) { }

}

