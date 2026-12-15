namespace Models.References.Trader;

[Extension]
public static class TraderInventoryConfigBinarySerializer
{

	[Extension]
	public static bool TryReadTraderInventoryConfig(IBinaryReadStream stream0, ReadOnlyEnum<TraderInventoryDescription> TraderInventoryDescriptionEnum, out TraderInventoryConfig value0) { }

	[Extension]
	public static void WriteTraderInventoryConfig(IBinaryWriteStream stream0, TraderInventoryConfig value) { }

}

