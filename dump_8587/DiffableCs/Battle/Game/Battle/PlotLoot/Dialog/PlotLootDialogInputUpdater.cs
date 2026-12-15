namespace Game.Battle.PlotLoot.Dialog;

public class PlotLootDialogInputUpdater : UpdaterPoolItem, IUpdater
{
	private PlotLootDialogModel _model; //Field offset: 0x20
	private InputActions _inputActions; //Field offset: 0x28
	private IUpdater _updater; //Field offset: 0x30
	private readonly TabData<PlotLootTab> _currentTab; //Field offset: 0x38
	private bool _isTakeAllAvailable; //Field offset: 0x40
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x48
	private readonly Action _playSound; //Field offset: 0x50

	public PlotLootDialogInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PlotLootDialogInputUpdater Init(PlotLootDialogModel model, GlobalUISoundModel uiSoundModel, InputActions inputActions, PlotLootDialogView view, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

	private void PlaySound() { }

	private void UpdateTabs() { }

	private void UpdateTakeAllAction() { }

}

