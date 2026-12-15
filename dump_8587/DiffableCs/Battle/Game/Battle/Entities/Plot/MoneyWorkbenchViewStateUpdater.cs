namespace Game.Battle.Entities.Plot;

public class MoneyWorkbenchViewStateUpdater : UpdaterPoolItem, IUpdater
{
	private MoneyWorkbenchView _view; //Field offset: 0x20
	private IMoneyWorkbenchModel _moneyWorkbenchModel; //Field offset: 0x28
	private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x30
	private bool _isWorking; //Field offset: 0x38

	public MoneyWorkbenchViewStateUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyWorkbenchViewStateUpdater Init(MoneyWorkbenchView view, IMoneyWorkbenchModel moneyWorkbenchModel, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel) { }

	protected virtual void OnUpdate() { }

	private void UpdateWorkbenchView() { }

}

