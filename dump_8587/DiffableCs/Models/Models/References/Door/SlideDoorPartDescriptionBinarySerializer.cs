namespace Models.References.Door;

[Extension]
public static class SlideDoorPartDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadSlideDoorPartDescription(IBinaryReadStream stream0, ReadOnlyEnum<DoorBreakableColliderDescription> DoorBreakableColliderDescriptionEnum, out SlideDoorPartDescription value0) { }

	[Extension]
	public static void WriteSlideDoorPartDescription(IBinaryWriteStream stream0, SlideDoorPartDescription value) { }

}

