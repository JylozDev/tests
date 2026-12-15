namespace Game.Battle.Entities.Plot.Dialog.Input;

public class KeyboardMoneyLaunderingInputHandler : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public KeyboardMoneyLaunderingInputHandler() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public KeyboardMoneyLaunderingInputHandler Init(int modelEntityId, CoinsAccessModel coinsAccessModel, MoneyLaunderingDialogModel model, BattleModel battleModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, IRoomConnection battleConnection, MoneyLaunderingDialogView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, IMoneyWorkbenchModel moneyWorkbenchModel, BattleScreenContent content, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

