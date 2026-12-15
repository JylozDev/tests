namespace Game.Battle.Entities.Car;

public class CarSkidSoundViewUpdater : IUpdater
{
	private readonly CarClientModel _carModel; //Field offset: 0x10
	private readonly CarEntityView _view; //Field offset: 0x18
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x20
	private bool _isInsideCar; //Field offset: 0x28

	public CarSkidSoundViewUpdater(CarClientModel carModel, CarEntityView view, CarViewDescriptions carViewDescriptions, IRegisterDisposable registerDisposable) { }

	private void PostSoundEmitters() { }

	private void StopSoundEmitters() { }

	public override void Update() { }

	private void UpdateWheelsEmittersActive() { }

}

