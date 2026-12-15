namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingTabsUpdater : UpdaterPoolItem, IUpdater
{
	private MoneyLaunderingDialogView _view; //Field offset: 0x20
	private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x28
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x30

	public MoneyLaunderingTabsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingTabsUpdater Init(MoneyLaunderingDialogView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, GlobalUISoundModel uiSoundModel) { }

	protected virtual void OnUpdate() { }

	private void SetState(TabsState tabState) { }

}

