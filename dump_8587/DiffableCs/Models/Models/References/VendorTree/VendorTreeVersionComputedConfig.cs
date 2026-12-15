namespace Models.References.VendorTree;

public class VendorTreeVersionComputedConfig
{
	[CompilerGenerated]
	private readonly Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> <NodeParams>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<InventoryItemDescription, VendorTreeNodeDescription> <NodesByItem>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HashSet<InventoryItemDescription> <AlwaysCountedPriceItems>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<VendorTreeNodeDescription> <NodesWithNotAlwaysCountedPriceItems>k__BackingField; //Field offset: 0x28

	public HashSet<InventoryItemDescription> AlwaysCountedPriceItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> NodeParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<InventoryItemDescription, VendorTreeNodeDescription> NodesByItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<VendorTreeNodeDescription> NodesWithNotAlwaysCountedPriceItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeVersionComputedConfig(ReadOnlyEnum<VendorTreeNodeDescription> nodes, Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams, float alwaysCountedPriceItemThreshold) { }

	private static HashSet<InventoryItemDescription> BuildAlwaysCountedPriceItems(ReadOnlyEnum<VendorTreeNodeDescription> nodes, Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams, float threshold) { }

	private static Dictionary<InventoryItemDescription, VendorTreeNodeDescription> BuildNodesByItem(ReadOnlyEnum<VendorTreeNodeDescription> nodes, Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams) { }

	private static List<VendorTreeNodeDescription> BuildNodesWithNotAlwaysCountedPriceItems(ReadOnlyEnum<VendorTreeNodeDescription> nodes, Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams, HashSet<InventoryItemDescription> alwaysCountedPriceItems) { }

	[CompilerGenerated]
	public HashSet<InventoryItemDescription> get_AlwaysCountedPriceItems() { }

	[CompilerGenerated]
	public Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> get_NodeParams() { }

	[CompilerGenerated]
	public Dictionary<InventoryItemDescription, VendorTreeNodeDescription> get_NodesByItem() { }

	[CompilerGenerated]
	public List<VendorTreeNodeDescription> get_NodesWithNotAlwaysCountedPriceItems() { }

	private static bool TryGetEnabledItemsPrice(Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams, VendorTreeNodeDescription node, out InventoryItemsPrice itemsPrice) { }

}

