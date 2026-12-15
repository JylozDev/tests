namespace Models.References.LootNode;

[Extension]
public static class LootNodeConfigBinarySerializer
{

	[Extension]
	public static bool TryReadLootNodeConfig(IBinaryReadStream stream0, out LootNodeConfig value0) { }

	[Extension]
	public static void WriteLootNodeConfig(IBinaryWriteStream stream0, LootNodeConfig value) { }

}

