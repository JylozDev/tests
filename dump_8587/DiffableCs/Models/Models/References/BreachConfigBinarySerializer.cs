namespace Models.References;

[Extension]
public static class BreachConfigBinarySerializer
{

	[Extension]
	public static bool TryReadBreachConfig(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out BreachConfig value0) { }

	[Extension]
	public static void WriteBreachConfig(IBinaryWriteStream stream0, BreachConfig value) { }

}

