namespace Game.Battle.Entities.Car.CarSkidding;

public class CarWheelSkiddingViewUpdater : LODUpdater
{
	private readonly RaycastHit[] _resultsBuffer; //Field offset: 0x18
	private readonly float _maxDistance; //Field offset: 0x20
	private readonly float _offsetSkidTrail; //Field offset: 0x24
	private readonly Vector3 _positionOffset; //Field offset: 0x28
	private readonly int _layerMask; //Field offset: 0x34
	private readonly Transform[] _wheelEffectSpawnPoints; //Field offset: 0x38
	private readonly CarClientData _clientData; //Field offset: 0x40
	private readonly CarWheelsModel _carWheelsModel; //Field offset: 0x48
	private readonly float _skidTrailLifetime; //Field offset: 0x50
	private readonly SkidTrailSpawner _skidTrailSpawner; //Field offset: 0x58
	private readonly BurnoutSmokeVfxModel _burnoutSmokeVfxModel; //Field offset: 0x60
	private readonly SurfaceTypeViewDescriptions _surfaceViewDescriptions; //Field offset: 0x68
	private readonly LightProbeReceiver _lightProbeReceiver; //Field offset: 0x70
	private readonly Dictionary<Byte, IDisposableContent`1<BurnoutSmokeVfx>> _cacheBurnoutDustVfx; //Field offset: 0x78
	private readonly Dictionary<Byte, IDisposableContent`1<BurnoutSmokeVfx>> _cacheBurnoutSmokeVfx; //Field offset: 0x80

	public CarWheelSkiddingViewUpdater(CarClientData clientData, CarWheelsModel carWheelsModel, CarEntityView view, float skidTrailLifetime, SkidTrailSpawner skidTrailSpawner, BurnoutSmokeVfxModel burnoutSmokeVfxModel, SurfaceTypeViewDescriptions surfaceViewDescriptions, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__15_0() { }

	private BurnoutSmokeVfx CreateBurnoutDustVfx(byte surfaceType) { }

	private BurnoutSmokeVfx CreateBurnoutSmokeVfx(byte surfaceType) { }

	private void Dispose() { }

	private bool GetRaycastHit(Vector3 position, out RaycastHit hit) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void RemoveCurrentBurnoutSmokeVfx(CarWheelSkiddingModel carWheelSkiddingModel) { }

	private void RemoveCurrentDustSmokeVfx(CarWheelSkiddingModel carWheelSkiddingModel) { }

	private void SetCurrentBurnoutSmokeVfx(CarWheelSkiddingModel carWheelSkiddingModel, CarWheelClientData carWheelClientData, Transform wheelEffectSpawnPoint) { }

	private void SetCurrentDustSmokeVfx(CarWheelSkiddingModel carWheelSkiddingModel, CarWheelClientData carWheelClientData, Transform wheelEffectSpawnPoint) { }

	private void UpdateWheel(CarWheelSkiddingModel carWheelSkiddingModel, CarWheelClientData carWheelClientData, Transform wheelEffectSpawnPoint) { }

}

