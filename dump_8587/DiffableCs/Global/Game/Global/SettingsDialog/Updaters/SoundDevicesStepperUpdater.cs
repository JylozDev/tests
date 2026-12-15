namespace Game.Global.SettingsDialog.Updaters;

public class SoundDevicesStepperUpdater : UpdaterPoolItem, IUpdater
{
	private StepperView _stepperView; //Field offset: 0x20
	private GameSetting _gameSettings; //Field offset: 0x28
	private IChangeBufferValue<String> _deviceSetting; //Field offset: 0x30
	private List<String> _devices; //Field offset: 0x38
	private LocalizedString _defaultDeviceLocalizedString; //Field offset: 0x40
	private int _devicesCount; //Field offset: 0x48
	private int _currentIndex; //Field offset: 0x4C

	public SoundDevicesStepperUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private string GetDeviceName(string deviceKey) { }

	public SoundDevicesStepperUpdater Init(StepperView stepperView, GameSetting gameSettings, IChangeBufferValue<String> deviceSetting, List<String> devices, LocalizedString defaultDeviceLocalizedString) { }

	protected virtual void OnUpdate() { }

}

