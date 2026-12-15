namespace Game.Global.Sounds;

public class SoundDevicesUpdater : UpdaterPoolItem, IUpdater
{
	private const float _updateInterval = 5; //Field offset: 0x0
	private SoundDevicesModel _soundDevicesModel; //Field offset: 0x20
	private AkDeviceDescriptionArray _devicesArray; //Field offset: 0x28
	private Nullable<Int32> _inputDevicesCount; //Field offset: 0x30
	private Nullable<Int32> _outputDevicesCount; //Field offset: 0x38
	private float _nextUpdateTime; //Field offset: 0x40

	public SoundDevicesUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SoundDevicesUpdater Init(SoundDevicesModel soundDevicesModel) { }

	protected virtual void OnUpdate() { }

	private void UpdateInput() { }

	private void UpdateOutput() { }

}

