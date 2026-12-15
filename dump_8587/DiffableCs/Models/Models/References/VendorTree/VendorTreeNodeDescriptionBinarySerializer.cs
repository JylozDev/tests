namespace Models.References.VendorTree;

[Extension]
public static class VendorTreeNodeDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadVendorTreeNodeDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out VendorTreeNodeDescription value0) { }

	[Extension]
	public static void WriteVendorTreeNodeDescription(IBinaryWriteStream stream0, VendorTreeNodeDescription value) { }

}

