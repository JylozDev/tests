namespace Game.Battle.Entities.Car;

public class CarExhaustSmokeUpdater : LODUpdater
{
	private readonly PooledLoadedComponentContent<ExhaustSmokeVfx> _exhaustSmokeVfxContent; //Field offset: 0x18
	private readonly ExhaustSmokeVfxSpawner _exhaustSmokeVfxSpawner; //Field offset: 0x20
	private readonly Transform _exhaustEffectSpawnPoint; //Field offset: 0x28
	private readonly CarEngineModel _engineModel; //Field offset: 0x30
	private readonly VehicleSeatsModel _carSeatsModel; //Field offset: 0x38
	private IDisposableContent<ExhaustSmokeVfx> _currentExhaustSmokeVfx; //Field offset: 0x40
	private bool _isExhaustStarted; //Field offset: 0x48

	public CarExhaustSmokeUpdater(CarViewDescription carViewDescription, ExhaustSmokeVfxSpawner exhaustSmokeVfxSpawner, Transform exhaustEffectSpawnPoint, CarEngineModel engineModel, VehicleSeatsModel carSeatsModel, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private bool NeedStart() { }

}

