namespace Models.References.Container;

[Extension]
public static class LootConfigBinarySerializer
{

	[Extension]
	public static bool TryReadLootConfig(IBinaryReadStream stream0, out LootConfig value0) { }

	[Extension]
	public static void WriteLootConfig(IBinaryWriteStream stream0, LootConfig value) { }

}

