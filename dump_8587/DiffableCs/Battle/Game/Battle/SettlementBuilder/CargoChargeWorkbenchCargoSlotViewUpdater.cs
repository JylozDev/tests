namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchCargoSlotViewUpdater : UpdaterPoolItem, IUpdater
{
	private int _entityId; //Field offset: 0x20
	private int _slotIndex; //Field offset: 0x24
	private CargoInventorySlotModel _cargoInventorySlotModel; //Field offset: 0x28
	private BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private GlobalModel _globalModel; //Field offset: 0x38
	private CargoChargeWorkbenchView _view; //Field offset: 0x40
	private ITargetProvider _targetProvider; //Field offset: 0x48
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x50
	private CargoChargeWorkbenchViewDescription _viewDescription; //Field offset: 0x58
	private CargoDescription _cargo; //Field offset: 0x60
	private CargoViewDescription _cargoViewDescription; //Field offset: 0x68
	private IDisposableContent<CargoSlotView> _slotContent; //Field offset: 0x70
	private IDisposableContent<CargoView> _content; //Field offset: 0x78
	private RegisterDisposable _registerDisposable; //Field offset: 0x80
	private bool _isInitialized; //Field offset: 0x88

	public CargoChargeWorkbenchCargoSlotViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateCargo() { }

	private void DestroyCargo() { }

	protected virtual void Dispose() { }

	public CargoChargeWorkbenchCargoSlotViewUpdater Init(int slotIndex, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, CargoChargeWorkbenchModel model, CargoChargeWorkbenchView view, CargoChargeWorkbenchTargetActions targetActions, ITargetSubsystem targetSubsystem, CargoChargeWorkbenchViewDescription viewDescription) { }

	protected virtual void OnUpdate() { }

}

