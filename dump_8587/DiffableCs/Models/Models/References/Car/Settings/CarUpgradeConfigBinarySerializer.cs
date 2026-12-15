namespace Models.References.Car.Settings;

[Extension]
public static class CarUpgradeConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCarUpgradeConfig(IBinaryReadStream stream0, out CarUpgradeConfig value0) { }

	[Extension]
	public static void WriteCarUpgradeConfig(IBinaryWriteStream stream0, CarUpgradeConfig value) { }

}

