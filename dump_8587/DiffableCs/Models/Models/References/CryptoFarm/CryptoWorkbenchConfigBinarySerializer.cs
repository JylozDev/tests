namespace Models.References.CryptoFarm;

[Extension]
public static class CryptoWorkbenchConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCryptoWorkbenchConfig(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CryptoWorkbenchConfig value0) { }

	[Extension]
	public static void WriteCryptoWorkbenchConfig(IBinaryWriteStream stream0, CryptoWorkbenchConfig value) { }

}

