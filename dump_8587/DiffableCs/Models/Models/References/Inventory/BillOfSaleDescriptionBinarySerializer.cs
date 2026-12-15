namespace Models.References.Inventory;

[Extension]
public static class BillOfSaleDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadBillOfSaleDescription(IBinaryReadStream stream0, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out BillOfSaleDescription value0) { }

	[Extension]
	public static void WriteBillOfSaleDescription(IBinaryWriteStream stream0, BillOfSaleDescription value) { }

}

