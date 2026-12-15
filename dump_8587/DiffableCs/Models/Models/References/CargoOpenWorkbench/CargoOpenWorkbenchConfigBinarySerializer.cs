namespace Models.References.CargoOpenWorkbench;

[Extension]
public static class CargoOpenWorkbenchConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCargoOpenWorkbenchConfig(IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, out CargoOpenWorkbenchConfig value0) { }

	[Extension]
	public static void WriteCargoOpenWorkbenchConfig(IBinaryWriteStream stream0, CargoOpenWorkbenchConfig value) { }

}

