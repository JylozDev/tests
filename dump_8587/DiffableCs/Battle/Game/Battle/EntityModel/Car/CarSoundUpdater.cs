namespace Game.Battle.EntityModel.Car;

public class CarSoundUpdater : LODUpdater
{
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly CarEngineModel _engine; //Field offset: 0x20
	private readonly CarModel _carModel; //Field offset: 0x28
	private readonly CarViewDescriptions _viewDescriptions; //Field offset: 0x30
	private readonly CarViewDescription _carViewDescription; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private readonly CarSirenModel _sirenModel; //Field offset: 0x48
	private bool _isCutoff; //Field offset: 0x50
	private bool _isEngineOn; //Field offset: 0x51
	private bool _isSirenOn; //Field offset: 0x52
	private long _lastSpawnVehicleTs; //Field offset: 0x58
	private bool _isHornOn; //Field offset: 0x60
	private bool _isStartingEngine; //Field offset: 0x61

	public CarSoundUpdater(CarEntityView view, CarModel carModel, CarClientModel carClientModel, CarViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable, CarViewDescription carViewDescription, INow now, CarSirenModel sirenModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateEngine() { }

	private void UpdateHorn() { }

	private void UpdateSiren() { }

}

