namespace Game.Battle.Trunk.Cargo;

public class CargoInventorySlotUpdater : UpdaterPoolItem, IUpdater
{
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private CargoInventorySlotView _slotView; //Field offset: 0x28
	private CargoInventorySlotContainerModel _cargoInventorySlotContainerModel; //Field offset: 0x30
	private CargoViewDescriptions _cargoViewDescriptions; //Field offset: 0x38
	private CargoSlotState _emptySlotState; //Field offset: 0x40
	private CargoInventorySlotModel _slotModel; //Field offset: 0x48
	private CargoDescription _cargo; //Field offset: 0x50
	private bool _isInteractable; //Field offset: 0x58

	public CargoInventorySlotUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private CargoSlotState GetState() { }

	public CargoInventorySlotUpdater Init(IBattleEntitiesModel battleEntitiesModel, CargoInventorySlotView slotView, CargoInventorySlotContainerModel cargoInventorySlotContainerModel, CargoViewDescriptions cargoViewDescriptions, CargoSlotState emptySlotState) { }

	private bool IsTakeButtonInteractable() { }

	protected virtual void OnUpdate() { }

	private void UpdateCargo() { }

	private void UpdateInteractable() { }

	private void UpdateModel() { }

	private void UpdateState() { }

}

