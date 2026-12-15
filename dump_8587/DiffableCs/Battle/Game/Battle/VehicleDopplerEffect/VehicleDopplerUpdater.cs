namespace Game.Battle.VehicleDopplerEffect;

public class VehicleDopplerUpdater : LODUpdater
{
	private const float _soundWaveSpeed = 343; //Field offset: 0x0
	private const float _noDoppler = 1; //Field offset: 0x0
	private const float _smoothFactor = 0,05; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly SetMovementModel _vehicleMovementModel; //Field offset: 0x20
	private readonly int _vehicleEntityId; //Field offset: 0x28
	private readonly GameObject _vehicleSoundEmitter; //Field offset: 0x30
	private readonly RTPC _dopplerRtpc; //Field offset: 0x38
	private Vector3 _lastPlayerPosition; //Field offset: 0x40
	private Vector3 _lastPlayerVelocity; //Field offset: 0x4C
	private Vector3 _playerDampVelocity; //Field offset: 0x58
	private Vector3 _lastVehiclePosition; //Field offset: 0x64
	private Vector3 _lastVehicleVelocity; //Field offset: 0x70
	private Vector3 _vehicleDampVelocity; //Field offset: 0x7C

	public VehicleDopplerUpdater(IBattleEntitiesModel battleEntitiesModel, SetMovementModel vehicleMovementModel, int vehicleEntityId, GameObject vehicleSoundEmitter, RTPC dopplerRtpc, IRegisterDisposable registerDisposable) { }

	private Vector3 GetVelocity(Vector3 previousVelocity, Vector3 previousFramePosition, Vector3 currentPosition, ref Vector3 smoothDampVelocity, out bool isStationary) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

