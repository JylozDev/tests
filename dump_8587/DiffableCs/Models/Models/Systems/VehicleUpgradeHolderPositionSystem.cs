namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "hoodLocalPosition", "undercarriageLocalPosition", "vehicleTransformModel", "vehicleHoodPositionModel", "vehicleUndercarriagePositionModel"})]
public class VehicleUpgradeHolderPositionSystem : System<ValueTuple`6<Int32, Vector3, Vector3, VehicleTransformModel, InteractPositionModel, InteractPositionModel>>
{
	private readonly WorldTickData _worldTickData; //Field offset: 0x38

	public VehicleUpgradeHolderPositionSystem(WorldTickData worldTickData) { }

	protected virtual void Tick(ITick tick) { }

}

