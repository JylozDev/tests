namespace Game.Battle.Trunk;

public class TrunkItemCountViewUpdater : UpdaterPoolItem, IUpdater
{
	private CargoInventoryModel _cargoInventoryModel; //Field offset: 0x20
	private IInventoryModel _inventoryModel; //Field offset: 0x28
	private TrunkDialogView _trunkUIView; //Field offset: 0x30
	private int _cargosCount; //Field offset: 0x38
	private int _itemsCount; //Field offset: 0x3C

	public TrunkItemCountViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private int GetCargosCount() { }

	private int GetItemsCount() { }

	public TrunkItemCountViewUpdater Init(CargoInventoryModel cargoInventoryModel, IInventoryModel inventoryModel, TrunkDialogView trunkUIView) { }

	protected virtual void OnUpdate() { }

	private void UpdateCargos(int newCargosCount) { }

	private void UpdateItems(int newItemsCount) { }

}

