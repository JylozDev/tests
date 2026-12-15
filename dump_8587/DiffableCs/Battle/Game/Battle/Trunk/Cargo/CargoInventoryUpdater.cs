namespace Game.Battle.Trunk.Cargo;

public class CargoInventoryUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<CargoInventorySlotContainerModel> _slots; //Field offset: 0x20
	private readonly List<CargoInventorySlotUpdater> _updaters; //Field offset: 0x28
	private CargoInventoryModel _cargoInventoryModel; //Field offset: 0x30
	private CargoInventoryTabView _cargoInventoryView; //Field offset: 0x38
	private CargoSlotState _exceedSlotsState; //Field offset: 0x40
	private int _slotsCount; //Field offset: 0x44

	public CargoInventoryUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoInventoryUpdater Init(CargoInventoryModel cargoInventoryModel, CargoInventoryTabView cargoInventoryView, IBattleEntitiesModel battleEntitiesModel, CargoViewDescriptions viewDescriptions, CargoSlotState exceedSlotsState, CargoSlotState emptySlotState, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

	private void UpdateSlotStates() { }

}

