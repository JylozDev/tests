namespace Models.References;

[Extension]
public static class SafeDoorDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadSafeDoorDescription(IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, out SafeDoorDescription value0) { }

	[Extension]
	public static void WriteSafeDoorDescription(IBinaryWriteStream stream0, SafeDoorDescription value) { }

}

