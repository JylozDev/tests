namespace Models.References.DefenseBlock;

[Extension]
public static class DefenseBlockSpecialModuleDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadDefenseBlockSpecialModuleDescription(IBinaryReadStream stream0, ReadOnlyEnum<DefenseBlockSpecialModuleTypeDescription> DefenseBlockSpecialModuleTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out DefenseBlockSpecialModuleDescription value0) { }

	[Extension]
	public static void WriteDefenseBlockSpecialModuleDescription(IBinaryWriteStream stream0, DefenseBlockSpecialModuleDescription value) { }

}

