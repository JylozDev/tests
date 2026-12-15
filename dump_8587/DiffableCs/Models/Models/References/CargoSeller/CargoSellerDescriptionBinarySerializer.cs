namespace Models.References.CargoSeller;

[Extension]
public static class CargoSellerDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadCargoSellerDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, out CargoSellerDescription value0) { }

	[Extension]
	public static void WriteCargoSellerDescription(IBinaryWriteStream stream0, CargoSellerDescription value) { }

}

