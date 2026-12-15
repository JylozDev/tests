namespace Game.Battle.Entities.Car;

public class CarUpgradeHoldersInteractPositionModelUpdater : IUpdater
{
	private readonly InteractPositionModel _positionHoodModel; //Field offset: 0x10
	private readonly InteractPositionModel _positionUndercarriageModel; //Field offset: 0x18
	private readonly CarModel _serverModel; //Field offset: 0x20

	public CarUpgradeHoldersInteractPositionModelUpdater(CarModel serverModel, InteractPositionModel positionHoodModel, InteractPositionModel positionUndercarriageModel) { }

	public override void Update() { }

}

