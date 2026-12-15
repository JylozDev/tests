namespace Models.References.Cash.Models.References;

[Extension]
public static class CashConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCashConfig(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CashConfig value0) { }

	[Extension]
	public static void WriteCashConfig(IBinaryWriteStream stream0, CashConfig value) { }

}

