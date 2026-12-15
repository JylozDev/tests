namespace Models.References.VendorTree;

[BinarySerializable]
public class VendorTreeNodeParams
{
	[CompilerGenerated]
	private readonly bool <IsEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InventoryItemsPrice <ItemsPrice>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <CoinsPrice>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <RequiredImprisonmentYears>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Func<TierDescription> <RequiredTierFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<VendorTreeNodeDescription>> <RequiredNodesLazy>k__BackingField; //Field offset: 0x30

	public int CoinsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemsPrice ItemsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RequiredImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyList<VendorTreeNodeDescription> RequiredNodes
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<VendorTreeNodeDescription>> RequiredNodesLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TierDescription RequiredTier
	{
		 get { } //Length: 37
	}

	public Func<TierDescription> RequiredTierFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeNodeParams(bool isEnabled, InventoryItemsPrice itemsPrice, int coinsPrice, int requiredImprisonmentYears, Func<TierDescription> requiredTierFunc, Lazy<IReadOnlyList`1<VendorTreeNodeDescription>> requiredNodesLazy) { }

	[CompilerGenerated]
	public int get_CoinsPrice() { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public InventoryItemsPrice get_ItemsPrice() { }

	[CompilerGenerated]
	public int get_RequiredImprisonmentYears() { }

	public IReadOnlyList<VendorTreeNodeDescription> get_RequiredNodes() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<VendorTreeNodeDescription>> get_RequiredNodesLazy() { }

	public TierDescription get_RequiredTier() { }

	[CompilerGenerated]
	public Func<TierDescription> get_RequiredTierFunc() { }

}

