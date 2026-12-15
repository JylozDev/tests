namespace Game.Global.SettingsDialog;

public class ControlBindingRowsUpdater : UpdaterPoolItem, IUpdater
{
	private const string _isHoldPrefix = "Hold "; //Field offset: 0x0
	private readonly Dictionary<String, String> _cacheHumanReadableBindingName; //Field offset: 0x20
	private readonly Dictionary<String, String> _cacheHoldBindingName; //Field offset: 0x28
	private readonly List<IUpdater> _updaters; //Field offset: 0x30
	private readonly List<InputActionBinderData> _inputActionBinders; //Field offset: 0x38
	private readonly List<InputActionBindingPair> _inputActionBindingPairs; //Field offset: 0x40
	private readonly Action _updateAllRows; //Field offset: 0x48
	private ControlBindingRowsViewModel _rowsViewModel; //Field offset: 0x50
	private KeyboardControlBindings _bindings; //Field offset: 0x58
	private GameSetting _gameSetting; //Field offset: 0x60
	private LocalizedString _emptyBinderKey; //Field offset: 0x68
	private Locale _rowsLocale; //Field offset: 0x70
	private float _dirtyChangeTs; //Field offset: 0x78
	private int _rowsVersion; //Field offset: 0x7C

	public ControlBindingRowsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private string GetHumanReadableBindingName(bool isEmptyAction, InputBinding binder, bool isHold) { }

	public ControlBindingRowsUpdater Init(ControlBindingRowsViewModel rowsViewModel, KeyboardControlBindings bindings, GameSetting gameSetting, GlobalLocalizationKeys globalLocalizationKeys, GlobalUISoundModel soundModel, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

	private void RebuildBinders() { }

	private void RequestBindingOfClicked() { }

	private void SyncRows() { }

	private void UpdateAllRows() { }

	private bool UpdateInputText(ControlActionBinderButton view, InputAction action, int binderIndex, bool isHold) { }

	private void UpdateRow(ControlActionBinderView view, ControlBindingRow row) { }

}

