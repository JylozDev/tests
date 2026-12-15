namespace Game.Battle.Entities.Car;

public class CarWheelStateEntityModelUpdater : IUpdater
{
	private readonly CarClientModel _clientModel; //Field offset: 0x10
	private readonly CarDescription _carDescription; //Field offset: 0x18
	private readonly CarTireFrictionSettingsModel _tireFrictionSettings; //Field offset: 0x20
	private readonly ISetNow _now; //Field offset: 0x28

	public CarWheelStateEntityModelUpdater(CarClientModel clientModel, CarDescription carDescription, CarTireFrictionSettingsModel tireFrictionSettings, ISetNow now) { }

	private bool IsWheelSlipping(CarWheelClientData carWheelClientData) { }

	public override void Update() { }

	private void UpdateAxleState(CarClientData carClientData, CarWheelClientData leftWheelClientData, CarWheelClientData rightWheelClientData, CarAxleClientModel axleClientModel, bool isForward) { }

}

