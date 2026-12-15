namespace Game.Battle.EntityModel.VehicleBench;

public class HelicopterBenchDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private InventoryModels _inventoryModels; //Field offset: 0x28
	private IDisposable _disposableContent; //Field offset: 0x30
	private GlobalModel _globalModel; //Field offset: 0x38

	public HelicopterBenchDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public HelicopterBenchDialogUpdater Init(HelicopterBench currentInventoryModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, InputActions inputActions, List<IUpdater> mainInputUpdaters, GlobalModel globalModel, BattleModel battleModel, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable) { }

	private bool IsDragSuitableHelicopterItem() { }

	private bool IsValidItem(IInventoryItemModel itemModel) { }

	protected virtual void OnUpdate() { }

}

