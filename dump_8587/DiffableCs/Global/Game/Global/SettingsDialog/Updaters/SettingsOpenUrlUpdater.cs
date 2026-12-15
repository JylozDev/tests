namespace Game.Global.SettingsDialog.Updaters;

public class SettingsOpenUrlUpdater : UpdaterPoolItem, IUpdater
{
	private CompositeButtonView _termBtn; //Field offset: 0x20
	private GameConfig _config; //Field offset: 0x28
	private CompositeButtonView _supportBtn; //Field offset: 0x30

	public SettingsOpenUrlUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SettingsOpenUrlUpdater Init(CompositeButtonView termsButton, CompositeButtonView gameSupportButton, GameConfig config) { }

	protected virtual void OnUpdate() { }

	private void OpenUrl(string url) { }

}

