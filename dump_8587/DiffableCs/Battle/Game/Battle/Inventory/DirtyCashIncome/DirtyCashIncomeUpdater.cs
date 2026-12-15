namespace Game.Battle.Inventory.DirtyCashIncome;

public class DirtyCashIncomeUpdater : UpdaterPoolItem, IUpdater
{
	private const long _maxTimePassToShow = 1000; //Field offset: 0x0
	private DirtyCashIncomeModel _dirtyCashIncomeModel; //Field offset: 0x20
	private PooledLoadedComponentContent<ResourcePopupView> _resourcePopupViewPool; //Field offset: 0x28
	private IInventorySlotModel _inventorySlotModel; //Field offset: 0x30
	private RectTransform _parent; //Field offset: 0x38
	private Vector2 _spawnPosition; //Field offset: 0x40
	private INow _now; //Field offset: 0x48
	private readonly HashSet<IDisposableContent`1<ResourcePopupView>> _contents; //Field offset: 0x50
	private readonly List<IDisposableContent`1<ResourcePopupView>> _removed; //Field offset: 0x58

	public DirtyCashIncomeUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public DirtyCashIncomeUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IInventorySlotModel inventorySlotModel, RectTransform parent, Vector2 itemPosition, float cellSize, InventoryItemCellsSize inventoryItemCellsSize) { }

	protected virtual void OnUpdate() { }

}

