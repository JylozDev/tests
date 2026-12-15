namespace Models.References.Inventory;

[Extension]
public static class CumulativeCargoDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadCumulativeCargoDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, out CumulativeCargoDescription value0) { }

	[Extension]
	public static void WriteCumulativeCargoDescription(IBinaryWriteStream stream0, CumulativeCargoDescription value) { }

}

