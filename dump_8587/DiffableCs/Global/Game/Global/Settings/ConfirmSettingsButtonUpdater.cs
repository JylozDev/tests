namespace Game.Global.Settings;

public class ConfirmSettingsButtonUpdater : UpdaterPoolItem, IUpdater
{
	private GameSetting _gameSetting; //Field offset: 0x20
	private CompositeButtonView _button; //Field offset: 0x28
	private bool _isDirty; //Field offset: 0x30

	public ConfirmSettingsButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ConfirmSettingsButtonUpdater Init(GameSetting gameSetting, CompositeButtonView button) { }

	protected virtual void OnUpdate() { }

}

