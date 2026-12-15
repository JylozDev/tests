namespace Models.References.Vehicle.Trunk;

[Extension]
public static class PoliceCarTrunkDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadPoliceCarTrunkDescription(IBinaryReadStream stream0, ReadOnlyEnum<CarTrunkDescription> CarTrunkDescriptionEnum, out PoliceCarTrunkDescription value0) { }

	[Extension]
	public static void WritePoliceCarTrunkDescription(IBinaryWriteStream stream0, PoliceCarTrunkDescription value) { }

}

