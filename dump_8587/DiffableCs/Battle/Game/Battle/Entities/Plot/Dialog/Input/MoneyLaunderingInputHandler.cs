namespace Game.Battle.Entities.Plot.Dialog.Input;

public class MoneyLaunderingInputHandler : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public MoneyLaunderingInputHandler() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingInputHandler Init(int modelEntityId, CoinsAccessModel coinsAccessModel, BattleModel battleModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, IRoomConnection battleConnection, MoneyLaunderingDialogView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, IMoneyWorkbenchModel moneyWorkbenchModel, BattleScreenContent content, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

