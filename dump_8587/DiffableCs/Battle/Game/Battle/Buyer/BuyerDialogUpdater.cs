namespace Game.Battle.Buyer;

public class BuyerDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly InventoryShadowAreaModel _buyerShadowAreaModel; //Field offset: 0x28
	private readonly ChangedSlotsInventoryModel _changedSlotsInventoryModel; //Field offset: 0x30
	private readonly BuyerDialogModel _buyerDialogModel; //Field offset: 0x38
	private readonly BusySlotsModel _busySlotsModel; //Field offset: 0x40
	private IDisposable _disposableContent; //Field offset: 0x48

	public BuyerDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuyerDialogUpdater Init(Buyer buyer, GlobalModel globalModel, BattleModel battleModel, List<IUpdater> mainInputUpdaters, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, Transform canvasParent, InputActions inputActions, Camera uiCamera, IRoomConnection battleRoomConnection, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

