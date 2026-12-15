namespace Models.References.City;

[Extension]
public static class CityConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCityConfig(IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out CityConfig value0) { }

	[Extension]
	public static void WriteCityConfig(IBinaryWriteStream stream0, CityConfig value) { }

}

