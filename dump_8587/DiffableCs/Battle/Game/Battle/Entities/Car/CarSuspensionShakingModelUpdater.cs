namespace Game.Battle.Entities.Car;

public class CarSuspensionShakingModelUpdater : LODUpdater
{
	private const float _limit = 100000; //Field offset: 0x0
	private readonly CarEntityModel _carModel; //Field offset: 0x18
	private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions; //Field offset: 0x20
	private readonly CarViewDescriptions _cars; //Field offset: 0x28
	private readonly IBattleEntityDataModels _dataModels; //Field offset: 0x30
	private readonly float _noiseYCoord; //Field offset: 0x38
	private readonly CarClientModel _clientModel; //Field offset: 0x40
	private readonly int _wheelsCount; //Field offset: 0x48
	private readonly VehicleWheelDescription[] _wheelDescriptions; //Field offset: 0x50
	private readonly CarWheelClientData[] _wheelClientData; //Field offset: 0x58
	private readonly CarWheelModel[] _wheelClientModel; //Field offset: 0x60
	private readonly CarAxleClientModel[] _axles; //Field offset: 0x68

	public CarSuspensionShakingModelUpdater(CarEntityModel carModel, IBattleEntityDataModels dataModels, SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, CarViewDescriptions cars) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateWheel(VehicleWheelDescription wheelDescription, CarWheelClientData carWheelClientData, CarWheelModel clientWheelModel, CarAxleClientModel axle) { }

}

