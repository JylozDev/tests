namespace Models.References.Door;

[Extension]
public static class DoorBreakableColliderDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadDoorBreakableColliderDescription(IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderDescription> BreakableColliderDescriptionEnum, out DoorBreakableColliderDescription value0) { }

	[Extension]
	public static void WriteDoorBreakableColliderDescription(IBinaryWriteStream stream0, DoorBreakableColliderDescription value) { }

}

