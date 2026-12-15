namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchAnimationUpdater : UpdaterPoolItem, IUpdater
{
	private CargoChargeWorkbenchView _view; //Field offset: 0x20
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x28
	private int _entityId; //Field offset: 0x30
	private CargoChargeWorkbenchModel _model; //Field offset: 0x38
	private bool _isOpened; //Field offset: 0x40
	private bool _isWorking; //Field offset: 0x41

	public CargoChargeWorkbenchAnimationUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoChargeWorkbenchAnimationUpdater Init(CargoChargeWorkbenchView view, InventoryDialogModel inventoryDialogModel, int entityId, CargoChargeWorkbenchModel model) { }

	private bool IsOpened() { }

	protected virtual void OnUpdate() { }

}

