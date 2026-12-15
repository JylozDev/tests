namespace Game.Battle.Entities.Plot;

public class MoneyWorkbenchPoopPileViewUpdater : UpdaterPoolItem, IUpdater
{
	private MoneyWorkbenchView _view; //Field offset: 0x20
	private IMoneyWorkbenchModel _moneyWorkbench; //Field offset: 0x28

	public MoneyWorkbenchPoopPileViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyWorkbenchPoopPileViewUpdater Init(MoneyWorkbenchView view, IMoneyWorkbenchModel moneyWorkbench) { }

	protected virtual void OnUpdate() { }

}

