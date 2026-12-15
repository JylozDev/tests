namespace Game.Battle.Inventory;

public class CooldownInventoryItemUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x20
	private IComponentInstantiateContent<CooldownInventoryItemView> _loadedContent; //Field offset: 0x28
	private UsableItemCooldownModel _usableItemCooldownModel; //Field offset: 0x30
	private ThrowableItemCooldownModel _throwableItemCooldownModel; //Field offset: 0x38
	private INow _now; //Field offset: 0x40
	private IInventoryItemModel _inventoryItemModel; //Field offset: 0x48
	private Transform _viewItemParent; //Field offset: 0x50
	private IDisposableContent<CooldownInventoryItemView> _content; //Field offset: 0x58

	public CooldownInventoryItemUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private void DisposeContent() { }

	public CooldownInventoryItemUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IInventoryItemModel inventoryItemModel, Transform viewItemParent) { }

	protected virtual void OnUpdate() { }

}

