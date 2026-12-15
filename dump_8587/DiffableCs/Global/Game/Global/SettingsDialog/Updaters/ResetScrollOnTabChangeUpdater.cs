namespace Game.Global.SettingsDialog.Updaters;

public class ResetScrollOnTabChangeUpdater : UpdaterPoolItem, IUpdater
{
	private SettingsTabsModel _model; //Field offset: 0x20
	private ScrollRect _view; //Field offset: 0x28
	private Tab _currentTab; //Field offset: 0x30

	public ResetScrollOnTabChangeUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ResetScrollOnTabChangeUpdater Init(SettingsTabsModel model, ScrollRect view) { }

	protected virtual void OnUpdate() { }

}

