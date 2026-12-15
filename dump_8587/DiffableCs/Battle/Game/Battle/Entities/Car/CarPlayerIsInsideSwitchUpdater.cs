namespace Game.Battle.Entities.Car;

public class CarPlayerIsInsideSwitchUpdater : IUpdater
{
	private readonly CarClientModel _carModel; //Field offset: 0x10
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private bool _isPlayerInsideCar; //Field offset: 0x28

	public CarPlayerIsInsideSwitchUpdater(CarClientModel carModel, CarViewDescriptions carViewDescriptions, GameObject soundEmitter) { }

	public override void Update() { }

	private void UpdateSwitch() { }

}

