namespace Models.References.Inventory;

[Extension]
public static class BillOfSaleTypeBinarySerializer
{

	[Extension]
	public static bool TryReadBillOfSaleType(IBinaryReadStream stream, out BillOfSaleType value) { }

	[Extension]
	public static void WriteBillOfSaleType(IBinaryWriteStream stream, BillOfSaleType value) { }

}

