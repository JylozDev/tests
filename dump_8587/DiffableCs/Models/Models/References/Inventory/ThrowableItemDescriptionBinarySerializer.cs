namespace Models.References.Inventory;

[Extension]
public static class ThrowableItemDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadThrowableItemDescription(IBinaryReadStream stream0, ReadOnlyEnum<GrenadeDescription> GrenadeDescriptionEnum, ReadOnlyEnum<ThrowableItemTypeDescription> ThrowableItemTypeDescriptionEnum, out ThrowableItemDescription value0) { }

	[Extension]
	public static void WriteThrowableItemDescription(IBinaryWriteStream stream0, ThrowableItemDescription value) { }

}

