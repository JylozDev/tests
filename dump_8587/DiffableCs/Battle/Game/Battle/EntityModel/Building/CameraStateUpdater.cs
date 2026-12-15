namespace Game.Battle.EntityModel.Building;

public class CameraStateUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private CameraModel _model; //Field offset: 0x20
	private CameraEntityView _view; //Field offset: 0x28
	private PooledLoadedComponentContent<ParticleSystem> _template; //Field offset: 0x30
	private ParticleSpawner _particleSpawner; //Field offset: 0x38
	private SoundEmitter _soundEmitter; //Field offset: 0x40
	private CameraViewDescriptions _cameraViewDescriptions; //Field offset: 0x48
	private Transform _transform; //Field offset: 0x50
	private SecurityAlarmModel _securityAlarmModel; //Field offset: 0x58
	private bool _isBroken; //Field offset: 0x60
	private bool _isWorking; //Field offset: 0x61

	public CameraStateUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public CameraStateUpdater Init(CameraModel model, SecurityAlarmModel securityAlarmModel, CameraEntityView view, PooledLoadedComponentContent<ParticleSystem> template, ParticleSpawner particleSpawner, SoundEmitter soundEmitter, CameraViewDescriptions cameraViewDescriptions) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

