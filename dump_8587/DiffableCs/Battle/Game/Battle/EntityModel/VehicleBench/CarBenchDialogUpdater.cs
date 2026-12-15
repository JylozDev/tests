namespace Game.Battle.EntityModel.VehicleBench;

public class CarBenchDialogUpdater : UpdaterPoolItem, IUpdater
{
	private static readonly Func<IInventoryItemModel, Boolean> _isValidItem; //Field offset: 0x0
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly Func<Boolean> _isDragSuitableCarItem; //Field offset: 0x28
	private InventoryModels _inventoryModels; //Field offset: 0x30
	private IDisposable _disposableContent; //Field offset: 0x38
	private GlobalModel _globalModel; //Field offset: 0x40

	private static CarBenchDialogUpdater() { }

	public CarBenchDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CarBenchDialogUpdater Init(CarBench currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, InputActions inputActions, List<IUpdater> mainInputUpdaters, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable) { }

	private bool IsDragSuitableCarItem() { }

	private static bool IsValidItem(IInventoryItemModel itemModel) { }

	protected virtual void OnUpdate() { }

}

