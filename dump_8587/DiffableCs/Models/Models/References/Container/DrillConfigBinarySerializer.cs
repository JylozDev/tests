namespace Models.References.Container;

[Extension]
public static class DrillConfigBinarySerializer
{

	[Extension]
	public static bool TryReadDrillConfig(IBinaryReadStream stream0, out DrillConfig value0) { }

	[Extension]
	public static void WriteDrillConfig(IBinaryWriteStream stream0, DrillConfig value) { }

}

