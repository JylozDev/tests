namespace Game.Global.RegionSwitch;

public class RegionSwitchListUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IDisposableContent`1<RegionEntryView>> _entries; //Field offset: 0x20
	private readonly List<Int32> _lastPings; //Field offset: 0x28
	private RegionSwitchListModel _model; //Field offset: 0x30
	private RegionSwitchListView _view; //Field offset: 0x38
	private ModalDialogComponentFactory _modalDialogComponentFactory; //Field offset: 0x40

	public RegionSwitchListUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RegionSwitchListUpdater Init(RegionSwitchListView view, RegionSwitchListModel model, ModalDialogComponentFactory modalDialogComponentFactory) { }

	protected virtual void OnUpdate() { }

}

