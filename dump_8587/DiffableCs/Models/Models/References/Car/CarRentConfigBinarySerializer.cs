namespace Models.References.Car;

[Extension]
public static class CarRentConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCarRentConfig(IBinaryReadStream stream0, ReadOnlyEnum<CarSlotDescription> CarSlotDescriptionEnum, out CarRentConfig value0) { }

	[Extension]
	public static void WriteCarRentConfig(IBinaryWriteStream stream0, CarRentConfig value) { }

}

