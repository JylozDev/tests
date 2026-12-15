namespace Game.Global.SettingsDialog.Updaters;

public class StateGroupSettingUpdater : UpdaterPoolItem, IUpdater
{
	private readonly EqualityComparer<T> _comparer; //Field offset: 0x0
	private StateGroup _stateGroup; //Field offset: 0x0
	private IChangeBufferValue<T> _setting; //Field offset: 0x0
	private T _shownValue; //Field offset: 0x0

	public StateGroupSettingUpdater`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public StateGroupSettingUpdater<T> Init(StateGroup stateGroup, IChangeBufferValue<T> setting) { }

	protected virtual void OnUpdate() { }

	private void ShowValue(T value) { }

}

