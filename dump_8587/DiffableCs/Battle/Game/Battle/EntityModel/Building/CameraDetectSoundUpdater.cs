namespace Game.Battle.EntityModel.Building;

public class CameraDetectSoundUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private CameraModel _cameraModel; //Field offset: 0x20
	private CameraEntityView _cameraEntityView; //Field offset: 0x28
	private IComponentInstantiateContent<SoundEmitterView> _soundEmitter; //Field offset: 0x30
	private Event _cameraDetected; //Field offset: 0x38
	private bool _isIncreasing; //Field offset: 0x40
	private int _markerId; //Field offset: 0x44
	private int _wasProgress; //Field offset: 0x48
	private IDisposableContent<SoundEmitterView> _disposableContent; //Field offset: 0x50

	public CameraDetectSoundUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public CameraDetectSoundUpdater Init(CameraModel cameraModel, CameraEntityView cameraEntityView, IComponentInstantiateContent<SoundEmitterView> soundEmitter, Event cameraDetected) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateIncreasing(bool isIncreasing) { }

}

