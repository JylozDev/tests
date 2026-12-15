namespace Models.References.Cop;

[Extension]
public static class CopPresetDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadCopPresetDescription(IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CopCustomizeDescription> CopCustomizeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<PocketSlotDescription> PocketSlotDescriptionEnum, ReadOnlyEnum<PoliceBadgeDescription> PoliceBadgeDescriptionEnum, out CopPresetDescription value0) { }

	[Extension]
	public static void WriteCopPresetDescription(IBinaryWriteStream stream0, CopPresetDescription value) { }

}

