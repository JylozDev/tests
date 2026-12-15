namespace Models.References.VendorTree;

[Extension]
public static class VendorTreeNodeWithParamsBinarySerializer
{

	[Extension]
	public static bool TryReadVendorTreeNodeWithParams(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum, out VendorTreeNodeWithParams value0) { }

	[Extension]
	public static void WriteVendorTreeNodeWithParams(IBinaryWriteStream stream0, VendorTreeNodeWithParams value) { }

}

