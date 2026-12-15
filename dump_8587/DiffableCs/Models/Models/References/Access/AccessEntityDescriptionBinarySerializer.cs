namespace Models.References.Access;

[Extension]
public static class AccessEntityDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadAccessEntityDescription(IBinaryReadStream stream0, ReadOnlyEnum<GrandHeistDescription> GrandHeistDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out AccessEntityDescription value0) { }

	[Extension]
	public static void WriteAccessEntityDescription(IBinaryWriteStream stream0, AccessEntityDescription value) { }

}

