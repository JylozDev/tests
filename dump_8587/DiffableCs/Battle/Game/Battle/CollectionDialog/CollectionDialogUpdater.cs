namespace Game.Battle.CollectionDialog;

public class CollectionDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly ChangedSlotsInventoryModel _changedSlotsInventoryModel; //Field offset: 0x28
	private readonly BusySlotsModel _busySlotsModel; //Field offset: 0x30
	private readonly InventoryShadowAreaModel _shadowAreaModel; //Field offset: 0x38
	private IDisposableContent<CollectionDialogView> _disposableContent; //Field offset: 0x40

	public CollectionDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CollectionDialogUpdater Init(CollectionTable currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, IRoomConnection battleRoomConnection, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, InteractRaycastModel interactRaycastModel, InputActions inputActions, Transform canvasParent, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

