namespace Game.Global.SettingsDialog.Updaters;

public class ToggleSettingUpdater : UpdaterPoolItem, IUpdater
{
	private IChangeBufferValue<Boolean> _setting; //Field offset: 0x20
	private ToggleStateView _toggle; //Field offset: 0x28
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private bool _value; //Field offset: 0x38

	public ToggleSettingUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ToggleSettingUpdater Init(ToggleStateView toggle, IChangeBufferValue<Boolean> setting, GlobalUISoundModel uiSoundModel) { }

	protected virtual void OnUpdate() { }

}

