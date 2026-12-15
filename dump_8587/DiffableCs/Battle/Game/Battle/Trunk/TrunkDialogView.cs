namespace Game.Battle.Trunk;

public class TrunkDialogView : ExternalInventoryDialogView
{
	internal enum TrunkTab : int
	{
		Baggage = 0,
		Cargo = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private CargoInventoryTabView <CargoInventoryTabView>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private StateElementBase _trunkTabsState; //Field offset: 0x40
	[SerializeField]
	private TextLabel<Int32> _itemsCount; //Field offset: 0x48
	[SerializeField]
	private TextLabel<Int32> _cargosCount; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private List<ChosenTabView`1<TrunkTab>> <NavigationTabs>k__BackingField; //Field offset: 0x58

	public private CargoInventoryTabView CargoInventoryTabView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TrunkTab CurrentTab
	{
		 get { } //Length: 42
	}

	public private List<ChosenTabView`1<TrunkTab>> NavigationTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TrunkDialogView() { }

	[CompilerGenerated]
	public CargoInventoryTabView get_CargoInventoryTabView() { }

	public TrunkTab get_CurrentTab() { }

	[CompilerGenerated]
	public List<ChosenTabView`1<TrunkTab>> get_NavigationTabs() { }

	[CompilerGenerated]
	private void set_CargoInventoryTabView(CargoInventoryTabView value) { }

	[CompilerGenerated]
	private void set_NavigationTabs(List<ChosenTabView`1<TrunkTab>> value) { }

	public void SetCargosCount(int count) { }

	public void SetItemsCount(int count) { }

	public void SetTab(TrunkTab tab) { }

}

