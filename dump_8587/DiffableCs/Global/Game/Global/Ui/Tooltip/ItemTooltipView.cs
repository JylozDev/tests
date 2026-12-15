namespace Game.Global.UI.Tooltip;

public class ItemTooltipView : MonoBehaviour, IItemRareView
{
	private readonly Vector3[] _corners; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _itemName; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _itemDescription; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI _itemType; //Field offset: 0x38
	[SerializeField]
	private RectTransform _transform; //Field offset: 0x40
	[SerializeField]
	private RareView _imageRare; //Field offset: 0x48
	[SerializeField]
	private RareView _decorRare; //Field offset: 0x50
	[SerializeField]
	private RareView _nameRare; //Field offset: 0x58
	[SerializeField]
	private RectTransform[] _transformsForCorners; //Field offset: 0x60
	[SerializeField]
	private GameObject _itemTopStatsContainer; //Field offset: 0x68
	[SerializeField]
	private EnumStateElement<MoneyType> _moneyState; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <UseButton>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <EquipButton>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <UnequipButton>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <SplitButton>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <DropButton>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <SellButton>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <MoveButton>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <InstallButton>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BuyButton>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <UnloadButton>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ReloadButton>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <FindButton>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <CollectButton>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <FindInVendor>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <UseConsumableItemButton>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private List<ItemStatView> <ItemStatViews>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private DamageDistanceGraphView <DamageGraph>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private ArmorStatView <ArmorStatView>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private TooltipCumulativeProgressView <CumulativeProgressView>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private ItemStatView <DurabilityStatView>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private TooltipPriceStatView <CostPriceStatView>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private GameObject <PriceHolder>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private GameObject[] <PriceSeparators>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private TooltipHintButtonView <TooltipHintButtonView>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private ItemTooltipWarningView <ItemTooltipWarningView>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private RectChangeListener <RectChangeListener>k__BackingField; //Field offset: 0x140
	[SerializeField]
	private GameObject _actionsContainer; //Field offset: 0x148
	[SerializeField]
	private GameObject _descriptionContainer; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private TooltipCarUpgradeView <VehicleUpgradeView>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private TooltipFurnitureView <FurnitureView>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private TooltipVehicleView <VehicleView>k__BackingField; //Field offset: 0x168
	private GameObject _gameObject; //Field offset: 0x170

	public private ArmorStatView ArmorStatView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView BuyButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private GameObject CachedGameObject
	{
		private get { } //Length: 72
	}

	public private ClickButtonView CollectButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TooltipPriceStatView CostPriceStatView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TooltipCumulativeProgressView CumulativeProgressView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DamageDistanceGraphView DamageGraph
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView DropButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ItemStatView DurabilityStatView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView EquipButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private ClickButtonView FindButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView FindInVendor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TooltipFurnitureView FurnitureView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView InstallButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public TextMeshProUGUI ItemName
	{
		 get { } //Length: 5
	}

	public private List<ItemStatView> ItemStatViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ItemTooltipWarningView ItemTooltipWarningView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView MoveButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject PriceHolder
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject[] PriceSeparators
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RectChangeListener RectChangeListener
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView ReloadButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView SellButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView SplitButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TooltipHintButtonView TooltipHintButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView UnequipButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView UnloadButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView UseButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView UseConsumableItemButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TooltipCarUpgradeView VehicleUpgradeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TooltipVehicleView VehicleView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public ItemTooltipView() { }

	[CompilerGenerated]
	public ArmorStatView get_ArmorStatView() { }

	[CompilerGenerated]
	public ClickButtonView get_BuyButton() { }

	private GameObject get_CachedGameObject() { }

	[CompilerGenerated]
	public ClickButtonView get_CollectButton() { }

	[CompilerGenerated]
	public TooltipPriceStatView get_CostPriceStatView() { }

	[CompilerGenerated]
	public TooltipCumulativeProgressView get_CumulativeProgressView() { }

	[CompilerGenerated]
	public DamageDistanceGraphView get_DamageGraph() { }

	[CompilerGenerated]
	public ClickButtonView get_DropButton() { }

	[CompilerGenerated]
	public ItemStatView get_DurabilityStatView() { }

	[CompilerGenerated]
	public ClickButtonView get_EquipButton() { }

	[CompilerGenerated]
	public ClickButtonView get_FindButton() { }

	[CompilerGenerated]
	public ClickButtonView get_FindInVendor() { }

	[CompilerGenerated]
	public TooltipFurnitureView get_FurnitureView() { }

	[CompilerGenerated]
	public ClickButtonView get_InstallButton() { }

	public TextMeshProUGUI get_ItemName() { }

	[CompilerGenerated]
	public List<ItemStatView> get_ItemStatViews() { }

	[CompilerGenerated]
	public ItemTooltipWarningView get_ItemTooltipWarningView() { }

	[CompilerGenerated]
	public ClickButtonView get_MoveButton() { }

	[CompilerGenerated]
	public GameObject get_PriceHolder() { }

	[CompilerGenerated]
	public GameObject[] get_PriceSeparators() { }

	[CompilerGenerated]
	public RectChangeListener get_RectChangeListener() { }

	[CompilerGenerated]
	public ClickButtonView get_ReloadButton() { }

	[CompilerGenerated]
	public ClickButtonView get_SellButton() { }

	[CompilerGenerated]
	public ClickButtonView get_SplitButton() { }

	[CompilerGenerated]
	public TooltipHintButtonView get_TooltipHintButtonView() { }

	[CompilerGenerated]
	public ClickButtonView get_UnequipButton() { }

	[CompilerGenerated]
	public ClickButtonView get_UnloadButton() { }

	[CompilerGenerated]
	public ClickButtonView get_UseButton() { }

	[CompilerGenerated]
	public ClickButtonView get_UseConsumableItemButton() { }

	[CompilerGenerated]
	public TooltipCarUpgradeView get_VehicleUpgradeView() { }

	[CompilerGenerated]
	public TooltipVehicleView get_VehicleView() { }

	public ValueTuple<Vector2, Vector2> GetCorners() { }

	public Vector2 GetCurrentSize() { }

	[CompilerGenerated]
	private void set_ArmorStatView(ArmorStatView value) { }

	[CompilerGenerated]
	private void set_BuyButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_CollectButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_CostPriceStatView(TooltipPriceStatView value) { }

	[CompilerGenerated]
	private void set_CumulativeProgressView(TooltipCumulativeProgressView value) { }

	[CompilerGenerated]
	private void set_DamageGraph(DamageDistanceGraphView value) { }

	[CompilerGenerated]
	private void set_DropButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_DurabilityStatView(ItemStatView value) { }

	[CompilerGenerated]
	private void set_EquipButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_FindButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_FindInVendor(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_FurnitureView(TooltipFurnitureView value) { }

	[CompilerGenerated]
	private void set_InstallButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_ItemStatViews(List<ItemStatView> value) { }

	[CompilerGenerated]
	private void set_ItemTooltipWarningView(ItemTooltipWarningView value) { }

	[CompilerGenerated]
	private void set_MoveButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_PriceHolder(GameObject value) { }

	[CompilerGenerated]
	private void set_PriceSeparators(GameObject[] value) { }

	[CompilerGenerated]
	private void set_RectChangeListener(RectChangeListener value) { }

	[CompilerGenerated]
	private void set_ReloadButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_SellButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_SplitButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_TooltipHintButtonView(TooltipHintButtonView value) { }

	[CompilerGenerated]
	private void set_UnequipButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_UnloadButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_UseButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_UseConsumableItemButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_VehicleUpgradeView(TooltipCarUpgradeView value) { }

	[CompilerGenerated]
	private void set_VehicleView(TooltipVehicleView value) { }

	public void SetActive(bool isActive, bool isActionContainerActive, bool isDescriptionContainerActive) { }

	public void SetDescription(string description) { }

	public void SetMonetState(MoneyType state) { }

	public void SetName(LocalizedString title) { }

	public void SetPosition(Vector2 position) { }

	public override void SetRarity(RarityItem rareItem) { }

	public void SetTopStatsActive(bool isActive) { }

	public void SetType(string itemType) { }

}

