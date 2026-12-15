namespace Models.References.VendorTree;

[BinarySerializable]
public class VendorTreeNodeWithParams
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public TierDescription requiredTier; //Field offset: 0x10
		public VendorTreeNodeDescription node; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal TierDescription <New>b__0() { }

		internal VendorTreeNodeDescription <New>b__1() { }

	}

	[CompilerGenerated]
	private readonly Func<VendorTreeNodeDescription> <NodeFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VendorTreeNodeParams <NodeParams>k__BackingField; //Field offset: 0x18

	public VendorTreeNodeDescription Node
	{
		 get { } //Length: 37
	}

	public Func<VendorTreeNodeDescription> NodeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeNodeParams NodeParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeNodeWithParams(Func<VendorTreeNodeDescription> nodeFunc, VendorTreeNodeParams nodeParams) { }

	public VendorTreeNodeDescription get_Node() { }

	[CompilerGenerated]
	public Func<VendorTreeNodeDescription> get_NodeFunc() { }

	[CompilerGenerated]
	public VendorTreeNodeParams get_NodeParams() { }

	public static VendorTreeNodeWithParams New(VendorTreeNodeDescription node, bool isEnabled, InventoryItemsPrice itemsPrice, int coinsPrice, int requiredImprisonmentYears, TierDescription requiredTier, Func<IReadOnlyList`1<VendorTreeNodeDescription>> requiredNodesFunc) { }

}

