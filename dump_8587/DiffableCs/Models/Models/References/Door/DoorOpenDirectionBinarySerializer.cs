namespace Models.References.Door;

[Extension]
public static class DoorOpenDirectionBinarySerializer
{

	[Extension]
	public static bool TryReadDoorOpenDirection(IBinaryReadStream stream, out DoorOpenDirection value) { }

	[Extension]
	public static void WriteDoorOpenDirection(IBinaryWriteStream stream, DoorOpenDirection value) { }

}

