namespace Game.Global.SettingsDialog.Updaters;

public class InputFieldSettingUpdater : UpdaterPoolItem, IUpdater
{
	private IChangeBufferValue<String> _setting; //Field offset: 0x20
	private InputFieldView _inputField; //Field offset: 0x28
	private string _value; //Field offset: 0x30

	public InputFieldSettingUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InputFieldSettingUpdater Init(InputFieldView inputField, IChangeBufferValue<String> setting) { }

	protected virtual void OnUpdate() { }

}

