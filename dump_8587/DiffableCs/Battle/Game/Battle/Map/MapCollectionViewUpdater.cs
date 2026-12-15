namespace Game.Battle.Map;

internal class MapCollectionViewUpdater : IUpdater
{
	private readonly WeaponSkinsModel _weaponSkinsModel; //Field offset: 0x10
	private readonly MapCollectionContentView _view; //Field offset: 0x18
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x20
	private readonly WeaponSkinViewDescriptions _weaponSkinViewDescriptions; //Field offset: 0x28
	private readonly PointerButtonsItemModel _openTooltipButtonsModel; //Field offset: 0x30
	private readonly GatherSettlementCollectionModel _gatherSettlementCollection; //Field offset: 0x38
	private CollectionDescription _collection; //Field offset: 0x40

	public MapCollectionViewUpdater(WeaponSkinsModel weaponSkinsModel, MapCollectionContentView view, InventoryItemViewDescriptions inventoryItemViewDescriptions, WeaponSkinViewDescriptions weaponSkinViewDescriptions, GatherSettlementCollectionsModel gatherSettlementCollectionsModel, PointerButtonsItemModel openTooltipButtonsModel, CollectionTableSlotDescription tableSlotDescription) { }

	private void SetItem(InventoryItemDescription itemDescription, MapCollectionItemView view, int current, int maxCount) { }

	private void UnsetItem(MapCollectionItemView itemView) { }

	public override void Update() { }

}

