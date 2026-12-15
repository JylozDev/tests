namespace Models.References.Trader;

[BinarySerializable]
public class TraderInventoryDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TierDescription, Int32> <>9__0_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__0_2(TierDescription tier) { }

	}

	[CompilerGenerated]
	private readonly float <BuyPriceModifier>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsVendorTreeLocked>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<InventoryItemDescription>> <ItemsWithoutTierLazy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<TierDescription, IReadOnlyList`1<InventoryItemDescription>>> <ItemsListsByTiersLazy>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Lazy<HashSet`1<PlayerRoleDescription>> <RequiredPlayerRolesLazy>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<InventoryItemDescription>> <AllItemsLazy>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<InventoryItemDescription, TierDescription>> <ItemToTierLazy>k__BackingField; //Field offset: 0x48

	public IReadOnlyList<InventoryItemDescription> AllItems
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<InventoryItemDescription>> AllItemsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float BuyPriceModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public bool IsCategoryTrader
	{
		 get { } //Length: 184
	}

	public bool IsVendorTreeLocked
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<TierDescription, IReadOnlyList`1<InventoryItemDescription>> ItemsListsByTiers
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<TierDescription, IReadOnlyList`1<InventoryItemDescription>>> ItemsListsByTiersLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<InventoryItemDescription> ItemsWithoutTier
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<InventoryItemDescription>> ItemsWithoutTierLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<InventoryItemDescription, TierDescription> ItemToTier
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<InventoryItemDescription, TierDescription>> ItemToTierLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PlayerRoleDescription> RequiredPlayerRoles
	{
		 get { } //Length: 68
	}

	public Lazy<HashSet`1<PlayerRoleDescription>> RequiredPlayerRolesLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TraderInventoryDescription(string id, int index, float buyPriceModifier, bool isVendorTreeLocked, Lazy<IReadOnlyList`1<InventoryItemDescription>> itemsWithoutTierLazy, Lazy<IReadOnlyDictionary`2<TierDescription, IReadOnlyList`1<InventoryItemDescription>>> itemsListsByTiersLazy, Lazy<HashSet`1<PlayerRoleDescription>> requiredPlayerRolesLazy) { }

	[CompilerGenerated]
	private IReadOnlyList<InventoryItemDescription> <.ctor>b__0_0() { }

	[CompilerGenerated]
	private IReadOnlyDictionary<InventoryItemDescription, TierDescription> <.ctor>b__0_1() { }

	public IReadOnlyList<InventoryItemDescription> get_AllItems() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<InventoryItemDescription>> get_AllItemsLazy() { }

	[CompilerGenerated]
	public float get_BuyPriceModifier() { }

	public bool get_IsCategoryTrader() { }

	[CompilerGenerated]
	public bool get_IsVendorTreeLocked() { }

	public IReadOnlyDictionary<TierDescription, IReadOnlyList`1<InventoryItemDescription>> get_ItemsListsByTiers() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<TierDescription, IReadOnlyList`1<InventoryItemDescription>>> get_ItemsListsByTiersLazy() { }

	public IReadOnlyList<InventoryItemDescription> get_ItemsWithoutTier() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<InventoryItemDescription>> get_ItemsWithoutTierLazy() { }

	public IReadOnlyDictionary<InventoryItemDescription, TierDescription> get_ItemToTier() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<InventoryItemDescription, TierDescription>> get_ItemToTierLazy() { }

	public HashSet<PlayerRoleDescription> get_RequiredPlayerRoles() { }

	[CompilerGenerated]
	public Lazy<HashSet`1<PlayerRoleDescription>> get_RequiredPlayerRolesLazy() { }

}

