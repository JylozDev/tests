namespace Models.References.CumulativeObjects;

[Extension]
public static class CumulativeChargerDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadCumulativeChargerDescription(IBinaryReadStream stream0, ReadOnlyEnum<CumulativeItemDescription> CumulativeItemDescriptionEnum, out CumulativeChargerDescription value0) { }

	[Extension]
	public static void WriteCumulativeChargerDescription(IBinaryWriteStream stream0, CumulativeChargerDescription value) { }

}

