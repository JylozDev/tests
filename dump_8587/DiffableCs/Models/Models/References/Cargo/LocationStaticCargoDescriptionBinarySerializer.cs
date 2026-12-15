namespace Models.References.Cargo;

[Extension]
public static class LocationStaticCargoDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadLocationStaticCargoDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, out LocationStaticCargoDescription value0) { }

	[Extension]
	public static void WriteLocationStaticCargoDescription(IBinaryWriteStream stream0, LocationStaticCargoDescription value) { }

}

