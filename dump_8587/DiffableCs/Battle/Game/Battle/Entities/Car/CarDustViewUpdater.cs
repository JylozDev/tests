namespace Game.Battle.Entities.Car;

public class CarDustViewUpdater : LODUpdater
{
	private readonly VehicleDirtLevelModel _dirtLevelModel; //Field offset: 0x18
	private readonly CarMaterialView _view; //Field offset: 0x20
	private float _dustHeight; //Field offset: 0x28

	public CarDustViewUpdater(VehicleDirtLevelModel dirtLevelModel, CarMaterialView view) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

