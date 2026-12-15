namespace Game.Battle.CollectionDialog;

public class ItemSlotCollectionUpdater : UpdaterPoolItem, IUpdater
{
	private PooledLoadedComponentContent<InventoryItemCollectionView> _inventoryItemCollectionView; //Field offset: 0x20
	private CollectionItemMoveContext _collectionItemMoveContext; //Field offset: 0x28
	private IDisposableContent<InventoryItemCollectionView> _itemSlotCollectionContent; //Field offset: 0x30

	public ItemSlotCollectionUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ItemSlotCollectionUpdater Init(InventoryScreenContent inventoryScreenContent, CollectionItemMoveContext collectionItemMoveContext, RectTransform compositeParent) { }

	protected virtual void OnUpdate() { }

}

