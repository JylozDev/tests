namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyWorkbenchSoundUpdater : UpdaterPoolItem, IUpdater
{
	private MoneyWorkbenchView _view; //Field offset: 0x20
	private MoneyWorkbenchViewDescription _viewDescription; //Field offset: 0x28
	private IMoneyWorkbenchModel _moneyWorkbenchModel; //Field offset: 0x30
	private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x38
	private bool _isSoundActive; //Field offset: 0x40

	public MoneyWorkbenchSoundUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyWorkbenchSoundUpdater Init(MoneyWorkbenchView view, MoneyWorkbenchViewDescription viewDescription, IMoneyWorkbenchModel moneyWorkbenchModel, PlotEntityModel plotEntityModel) { }

	protected virtual void OnUpdate() { }

	private void StopSounds() { }

}

