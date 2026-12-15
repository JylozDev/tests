namespace Game.Global.SettingsDialog.Updaters;

public class ButtonSoundUpdater : UpdaterPoolItem, IUpdater
{
	private GlobalUISoundModel _soundModel; //Field offset: 0x20
	private ClickButtonView _button; //Field offset: 0x28

	public ButtonSoundUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ButtonSoundUpdater Init(GlobalUISoundModel soundModel, ClickButtonView button) { }

	protected virtual void OnUpdate() { }

}

