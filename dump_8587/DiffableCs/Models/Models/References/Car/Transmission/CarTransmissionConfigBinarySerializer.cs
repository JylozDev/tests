namespace Models.References.Car.Transmission;

[Extension]
public static class CarTransmissionConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCarTransmissionConfig(IBinaryReadStream stream0, out CarTransmissionConfig value0) { }

	[Extension]
	public static void WriteCarTransmissionConfig(IBinaryWriteStream stream0, CarTransmissionConfig value) { }

}

