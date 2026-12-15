namespace Models.References.CargoWorkbench;

[Extension]
public static class CargoWorkbenchTypeConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCargoWorkbenchTypeConfig(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, out CargoWorkbenchTypeConfig value0) { }

	[Extension]
	public static void WriteCargoWorkbenchTypeConfig(IBinaryWriteStream stream0, CargoWorkbenchTypeConfig value) { }

}

