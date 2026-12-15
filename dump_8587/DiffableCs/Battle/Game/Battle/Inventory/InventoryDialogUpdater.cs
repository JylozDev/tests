namespace Game.Battle.Inventory;

public class InventoryDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IDisposable _disposableContent; //Field offset: 0x28
	private BattleModel _battleModel; //Field offset: 0x30
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x38

	public InventoryDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryDialogUpdater Init(GlobalModel globalModel, BattleModel battleModel, Camera uiCamera, InputActions inputActions, Transform canvasParent, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, List<IUpdater> mainInputUpdaters, ItemTooltipView tooltipView, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

