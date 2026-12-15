namespace Game.Battle.CollectionDialog;

public class CollectionDialogView : MonoBehaviour
{
	private enum CollectionStateType : int
	{
		Available = 0,
		Unavailable = 1,
	}

	internal class CollectionTabView
	{
		private CollectionTableSlotDescription _tabDescription; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private TabView<IdentifiedProperty`1<CollectionTableSlotDescription>> <Tab>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private GameObject <Notification>k__BackingField; //Field offset: 0x20

		public private GameObject Notification
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private TabView<IdentifiedProperty`1<CollectionTableSlotDescription>> Tab
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public CollectionTableSlotDescription TabDescription
		{
			 get { } //Length: 228
		}

		public CollectionTabView() { }

		[CompilerGenerated]
		public GameObject get_Notification() { }

		[CompilerGenerated]
		public TabView<IdentifiedProperty`1<CollectionTableSlotDescription>> get_Tab() { }

		public CollectionTableSlotDescription get_TabDescription() { }

		[CompilerGenerated]
		private void set_Notification(GameObject value) { }

		[CompilerGenerated]
		private void set_Tab(TabView<IdentifiedProperty`1<CollectionTableSlotDescription>> value) { }

	}

	internal enum RefreshCollectionStateType : int
	{
		Active = 0,
		Inactive = 1,
		Hide = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private InventoryDialogHeaderView <Header>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private InventoryDialogFooterView <Footer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private List<CollectionTabView> <Tabs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ScrolledCellsUiView <CellsUiView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <RefreshButton>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CollectButton>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private TextLabel<Int32> _timeInfo; //Field offset: 0x50
	[SerializeField]
	public EnumStateElement<RefreshCollectionStateType> RefreshCollectionState; //Field offset: 0x58
	[SerializeField]
	private EnumStateElement<CollectionStateType> _collectionState; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <RequiredText>k__BackingField; //Field offset: 0x68

	public private ScrolledCellsUiView CellsUiView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView CollectButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryDialogFooterView Footer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryDialogHeaderView Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView RefreshButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private TextLabel<LocalizedString> RequiredText
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<CollectionTabView> Tabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CollectionDialogView() { }

	[CompilerGenerated]
	public ScrolledCellsUiView get_CellsUiView() { }

	[CompilerGenerated]
	public CompositeButtonView get_CollectButton() { }

	[CompilerGenerated]
	public InventoryDialogFooterView get_Footer() { }

	[CompilerGenerated]
	public InventoryDialogHeaderView get_Header() { }

	[CompilerGenerated]
	public CompositeButtonView get_RefreshButton() { }

	[CompilerGenerated]
	private TextLabel<LocalizedString> get_RequiredText() { }

	[CompilerGenerated]
	public List<CollectionTabView> get_Tabs() { }

	[CompilerGenerated]
	private void set_CellsUiView(ScrolledCellsUiView value) { }

	[CompilerGenerated]
	private void set_CollectButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Footer(InventoryDialogFooterView value) { }

	[CompilerGenerated]
	private void set_Header(InventoryDialogHeaderView value) { }

	[CompilerGenerated]
	private void set_RefreshButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_RequiredText(TextLabel<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_Tabs(List<CollectionTabView> value) { }

	public void SetAvailable() { }

	public void SetTime(long time) { }

	public void SetUnavailable(LocalizedString requireItem) { }

}

