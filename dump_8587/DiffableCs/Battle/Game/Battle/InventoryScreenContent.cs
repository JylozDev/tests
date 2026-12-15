namespace Game.Battle;

public class InventoryScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[Header("Views")]
	[SerializeField]
	private AssetReference _inventoryCellsItemView; //Field offset: 0x18
	[SerializeField]
	private AssetReference _traderCardView; //Field offset: 0x20
	[SerializeField]
	private AssetReference _dragItemView; //Field offset: 0x28
	[SerializeField]
	private AssetReference _inventoryItemAmmoView; //Field offset: 0x30
	[SerializeField]
	private AssetReference _inventoryItemCountView; //Field offset: 0x38
	[SerializeField]
	private AssetReference _inventoryItemCostView; //Field offset: 0x40
	[SerializeField]
	private AssetReference _inventoryItemDurabilityView; //Field offset: 0x48
	[SerializeField]
	private AssetReference _inventoryItemCollectionView; //Field offset: 0x50
	[SerializeField]
	private AssetReference _inventoryItemCumulativeView; //Field offset: 0x58
	[SerializeField]
	private AssetReference _inventoryItemCollectableView; //Field offset: 0x60
	[SerializeField]
	private AssetReference _inventoryItemArmorView; //Field offset: 0x68
	[SerializeField]
	private AssetReference _inventoryEquipItemArmorView; //Field offset: 0x70
	[SerializeField]
	private AssetReference _restrictedShadowView; //Field offset: 0x78
	[SerializeField]
	private AssetReference _dirtyCashIncomeView; //Field offset: 0x80
	[SerializeField]
	private AssetReference _cooldownView; //Field offset: 0x88
	[SerializeField]
	private AssetReference _pageIndicatorView; //Field offset: 0x90
	[SerializeField]
	private AssetReference _inventoryCellsRevealView; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Угол в градусках драга предмета инвентаря, при котором будет производиться скролл инвентаря в приоритете, а не драг предмета")]
	private float <AngleToScrollCellsInPriory>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private PooledLoadedComponentContent<InventoryCellsItemView> <InventoryCellsItemView>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private PooledLoadedComponentContent<TraderCardView> <TraderCardView>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private LoadedComponentContent<DragItemView> <DragItemView>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private PooledLoadedComponentContent<InventoryItemAmmoView> <InventoryItemAmmoView>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private PooledLoadedComponentContent<InventoryItemCountView> <InventoryItemCountView>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private PooledLoadedComponentContent<InventoryItemCostView> <InventoryItemCostView>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private PooledLoadedComponentContent<InventoryItemDurabilityView> <InventoryItemDurabilityView>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private PooledLoadedComponentContent<InventoryItemCollectionView> <InventoryItemCollectionView>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private PooledLoadedComponentContent<InventoryItemCumulativeView> <InventoryItemCumulativeView>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private PooledLoadedComponentContent<Transform> <InventoryItemCollectableView>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private PooledLoadedComponentContent<SegmentedHealthBarView> <InventoryItemArmorView>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private PooledLoadedComponentContent<SegmentedHealthBarView> <InventoryEquipItemArmorView>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private PooledLoadedComponentContent<Transform> <RestrictedShadowView>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private PooledLoadedComponentContent<ResourcePopupView> <DirtyCashIncomeView>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private PooledLoadedComponentContent<CooldownInventoryItemView> <CooldownView>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private LoadedComponentContent<PageIndicatorView> <InventoryPageIndicatorView>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private PooledLoadedComponentContent<InventoryCellsRevealView> <InventoryCellsRevealView>k__BackingField; //Field offset: 0x128

	[Header("Settings")]
	public private float AngleToScrollCellsInPriory
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private PooledLoadedComponentContent<CooldownInventoryItemView> CooldownView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ResourcePopupView> DirtyCashIncomeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<DragItemView> DragItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InventoryCellsItemView> InventoryCellsItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InventoryCellsRevealView> InventoryCellsRevealView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SegmentedHealthBarView> InventoryEquipItemArmorView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InventoryItemAmmoView> InventoryItemAmmoView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SegmentedHealthBarView> InventoryItemArmorView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<Transform> InventoryItemCollectableView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InventoryItemCollectionView> InventoryItemCollectionView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InventoryItemCostView> InventoryItemCostView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InventoryItemCountView> InventoryItemCountView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InventoryItemCumulativeView> InventoryItemCumulativeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InventoryItemDurabilityView> InventoryItemDurabilityView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<PageIndicatorView> InventoryPageIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<Transform> RestrictedShadowView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<TraderCardView> TraderCardView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public InventoryScreenContent() { }

	[CompilerGenerated]
	public float get_AngleToScrollCellsInPriory() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CooldownInventoryItemView> get_CooldownView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ResourcePopupView> get_DirtyCashIncomeView() { }

	[CompilerGenerated]
	public LoadedComponentContent<DragItemView> get_DragItemView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InventoryCellsItemView> get_InventoryCellsItemView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InventoryCellsRevealView> get_InventoryCellsRevealView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SegmentedHealthBarView> get_InventoryEquipItemArmorView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InventoryItemAmmoView> get_InventoryItemAmmoView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SegmentedHealthBarView> get_InventoryItemArmorView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<Transform> get_InventoryItemCollectableView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InventoryItemCollectionView> get_InventoryItemCollectionView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InventoryItemCostView> get_InventoryItemCostView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InventoryItemCountView> get_InventoryItemCountView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InventoryItemCumulativeView> get_InventoryItemCumulativeView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InventoryItemDurabilityView> get_InventoryItemDurabilityView() { }

	[CompilerGenerated]
	public LoadedComponentContent<PageIndicatorView> get_InventoryPageIndicatorView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<Transform> get_RestrictedShadowView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<TraderCardView> get_TraderCardView() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AngleToScrollCellsInPriory(float value) { }

	[CompilerGenerated]
	private void set_CooldownView(PooledLoadedComponentContent<CooldownInventoryItemView> value) { }

	[CompilerGenerated]
	private void set_DirtyCashIncomeView(PooledLoadedComponentContent<ResourcePopupView> value) { }

	[CompilerGenerated]
	private void set_DragItemView(LoadedComponentContent<DragItemView> value) { }

	[CompilerGenerated]
	private void set_InventoryCellsItemView(PooledLoadedComponentContent<InventoryCellsItemView> value) { }

	[CompilerGenerated]
	private void set_InventoryCellsRevealView(PooledLoadedComponentContent<InventoryCellsRevealView> value) { }

	[CompilerGenerated]
	private void set_InventoryEquipItemArmorView(PooledLoadedComponentContent<SegmentedHealthBarView> value) { }

	[CompilerGenerated]
	private void set_InventoryItemAmmoView(PooledLoadedComponentContent<InventoryItemAmmoView> value) { }

	[CompilerGenerated]
	private void set_InventoryItemArmorView(PooledLoadedComponentContent<SegmentedHealthBarView> value) { }

	[CompilerGenerated]
	private void set_InventoryItemCollectableView(PooledLoadedComponentContent<Transform> value) { }

	[CompilerGenerated]
	private void set_InventoryItemCollectionView(PooledLoadedComponentContent<InventoryItemCollectionView> value) { }

	[CompilerGenerated]
	private void set_InventoryItemCostView(PooledLoadedComponentContent<InventoryItemCostView> value) { }

	[CompilerGenerated]
	private void set_InventoryItemCountView(PooledLoadedComponentContent<InventoryItemCountView> value) { }

	[CompilerGenerated]
	private void set_InventoryItemCumulativeView(PooledLoadedComponentContent<InventoryItemCumulativeView> value) { }

	[CompilerGenerated]
	private void set_InventoryItemDurabilityView(PooledLoadedComponentContent<InventoryItemDurabilityView> value) { }

	[CompilerGenerated]
	private void set_InventoryPageIndicatorView(LoadedComponentContent<PageIndicatorView> value) { }

	[CompilerGenerated]
	private void set_RestrictedShadowView(PooledLoadedComponentContent<Transform> value) { }

	[CompilerGenerated]
	private void set_TraderCardView(PooledLoadedComponentContent<TraderCardView> value) { }

}

