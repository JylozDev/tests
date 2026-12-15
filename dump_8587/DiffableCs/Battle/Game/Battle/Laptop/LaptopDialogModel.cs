namespace Game.Battle.Laptop;

public class LaptopDialogModel : ScreenModel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		public InventoryItemDescription itemDescription; //Field offset: 0x10

		public <>c__DisplayClass38_0() { }

		internal bool <IsItemTypeInCurrentFilter>b__0(InventoryItemTypeViewDescription t) { }

	}

	[CompilerGenerated]
	private Trader <CurrentInventoryModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <NeedLoad>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DirtyCashModel <DirtyCashModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TabData<Int32> <FilterIndex>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TabData<Int32> <SubFilterIndex>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private LocalizedString <Title>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private InventoryFilterViewDescription[] <SingleFilters>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Filter[] <DoubleFilters>k__BackingField; //Field offset: 0x50
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"filter", "subFilter"})]
	private readonly Dictionary<LocationNpcDescription, ValueTuple`2<Int32, Int32>> _cachedTradersTabs; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Dictionary<TierDescription, InputModel> <_levelTooltipInputModel>k__BackingField; //Field offset: 0x60
	private Dictionary<SubFilter, List`1<TierDescription>> _hasItemsWithSubFiltersCache; //Field offset: 0x68

	private Dictionary<TierDescription, InputModel> _levelTooltipInputModel
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public private Trader CurrentInventoryModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DirtyCashModel DirtyCashModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private Filter[] DoubleFilters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TabData<Int32> FilterIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool NeedLoad
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private InventoryFilterViewDescription[] SingleFilters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TabData<Int32> SubFilterIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private LocalizedString Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LaptopDialogModel() { }

	public void CacheTabs() { }

	private void CreateSubFilterCache(TierDescription currentTier, TraderInventoryDescription traderInventory, SubFilter subFilter) { }

	[CompilerGenerated]
	private Dictionary<TierDescription, InputModel> get__levelTooltipInputModel() { }

	[CompilerGenerated]
	public Trader get_CurrentInventoryModel() { }

	[CompilerGenerated]
	public DirtyCashModel get_DirtyCashModel() { }

	[CompilerGenerated]
	public Filter[] get_DoubleFilters() { }

	[CompilerGenerated]
	public TabData<Int32> get_FilterIndex() { }

	[CompilerGenerated]
	public bool get_NeedLoad() { }

	[CompilerGenerated]
	public InventoryFilterViewDescription[] get_SingleFilters() { }

	[CompilerGenerated]
	public TabData<Int32> get_SubFilterIndex() { }

	[CompilerGenerated]
	public LocalizedString get_Title() { }

	public int GetGroupIndexByTier(TierDescription currentTier, out bool hasItemsWithSubFilters) { }

	public InputModel GetLevelTooltipInputModel(TierDescription key) { }

	public bool IsItemTypeInCurrentFilter(InventoryItemDescription itemDescription) { }

	public void OpenWithDoubleFilter(TraderInventoryModel traderInventoryModel, LocalizedString title, Filter[] filters, DialogType type) { }

	public void OpenWithSingleFilter(TraderInventoryModel traderInventoryModel, LocalizedString title, InventoryFilterViewDescription[] filters) { }

	[CompilerGenerated]
	private void set_CurrentInventoryModel(Trader value) { }

	[CompilerGenerated]
	private void set_DoubleFilters(Filter[] value) { }

	[CompilerGenerated]
	public void set_NeedLoad(bool value) { }

	[CompilerGenerated]
	private void set_SingleFilters(InventoryFilterViewDescription[] value) { }

	[CompilerGenerated]
	private void set_Title(LocalizedString value) { }

}

