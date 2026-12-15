namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "hasTrunk", "canRefillCopAmmo", "trunkLocalPosition", "vehicleTransformModel", "vehicleTrunkPositionModel"})]
public class VehicleTrunkPositionSystem : System<ValueTuple`6<Int32, Boolean, Boolean, Vector3, VehicleTransformModel, VehicleTrunkPositionModel>>
{
	private readonly WorldTickData _worldTickData; //Field offset: 0x38

	public VehicleTrunkPositionSystem(WorldTickData worldTickData) { }

	protected virtual void Tick(ITick tick) { }

}

