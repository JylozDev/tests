namespace Models.References.Inventory;

[Extension]
public static class RarityItemBinarySerializer
{

	[Extension]
	public static bool TryReadRarityItem(IBinaryReadStream stream, out RarityItem value) { }

	[Extension]
	public static void WriteRarityItem(IBinaryWriteStream stream, RarityItem value) { }

}

