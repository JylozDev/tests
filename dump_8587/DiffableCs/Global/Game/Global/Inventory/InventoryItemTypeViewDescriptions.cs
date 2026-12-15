namespace Game.Global.Inventory;

public class InventoryItemTypeViewDescriptions : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InventoryItemTypeViewDescription, InventoryItemType> <>9__25_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal InventoryItemType <OnEnable>b__25_0(InventoryItemTypeViewDescription item) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <BuyPrice>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SellPrice>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Durability>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Text <PersonalRepositoryDropMessage>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Text <PoliceBadgeRepositoryDropMessage>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rarity>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private InventoryItemTypeViewDescription[] _itemTypeDescriptions; //Field offset: 0x48
	[CompilerGenerated]
	private Dictionary<InventoryItemType, InventoryItemTypeViewDescription> <ItemTypeDescriptions>k__BackingField; //Field offset: 0x50

	public private LocalizedString BuyPrice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Durability
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Dictionary<InventoryItemType, InventoryItemTypeViewDescription> ItemTypeDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text PersonalRepositoryDropMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text PoliceBadgeRepositoryDropMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RarityItem Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString SellPrice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InventoryItemTypeViewDescriptions() { }

	[CompilerGenerated]
	public LocalizedString get_BuyPrice() { }

	[CompilerGenerated]
	public LocalizedString get_Durability() { }

	[CompilerGenerated]
	public Dictionary<InventoryItemType, InventoryItemTypeViewDescription> get_ItemTypeDescriptions() { }

	[CompilerGenerated]
	public Text get_PersonalRepositoryDropMessage() { }

	[CompilerGenerated]
	public Text get_PoliceBadgeRepositoryDropMessage() { }

	[CompilerGenerated]
	public RarityItem get_Rarity() { }

	[CompilerGenerated]
	public LocalizedString get_SellPrice() { }

	public InventoryItemTypeViewDescription GetTypeView(InventoryItemDescription description) { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_BuyPrice(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Durability(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ItemTypeDescriptions(Dictionary<InventoryItemType, InventoryItemTypeViewDescription> value) { }

	[CompilerGenerated]
	private void set_PersonalRepositoryDropMessage(Text value) { }

	[CompilerGenerated]
	private void set_PoliceBadgeRepositoryDropMessage(Text value) { }

	[CompilerGenerated]
	private void set_Rarity(RarityItem value) { }

	[CompilerGenerated]
	private void set_SellPrice(LocalizedString value) { }

}

