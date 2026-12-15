namespace Game.Battle.Entities.Car;

public class VehicleTrunkPositionUpdater : LODUpdater
{
	private readonly VehicleTransformModel _transform; //Field offset: 0x18
	private readonly VehicleTrunkPositionModel _trunkPositionModel; //Field offset: 0x20
	private readonly Vector3 _trunkLocalPosition; //Field offset: 0x28

	public VehicleTrunkPositionUpdater(VehicleTransformModel transform, VehicleTrunkPositionModel trunkPositionModel, Vector3 trunkLocalPosition) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

