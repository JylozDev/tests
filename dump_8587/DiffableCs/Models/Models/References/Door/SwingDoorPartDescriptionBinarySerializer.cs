namespace Models.References.Door;

[Extension]
public static class SwingDoorPartDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadSwingDoorPartDescription(IBinaryReadStream stream0, ReadOnlyEnum<DoorBreakableColliderDescription> DoorBreakableColliderDescriptionEnum, out SwingDoorPartDescription value0) { }

	[Extension]
	public static void WriteSwingDoorPartDescription(IBinaryWriteStream stream0, SwingDoorPartDescription value) { }

}

