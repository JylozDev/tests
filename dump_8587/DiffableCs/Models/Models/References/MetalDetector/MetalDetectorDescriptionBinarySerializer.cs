namespace Models.References.MetalDetector;

[Extension]
public static class MetalDetectorDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadMetalDetectorDescription(IBinaryReadStream stream0, ReadOnlyEnum<PhysicsMetalDetectorDescription> PhysicsMetalDetectorDescriptionEnum, out MetalDetectorDescription value0) { }

	[Extension]
	public static void WriteMetalDetectorDescription(IBinaryWriteStream stream0, MetalDetectorDescription value) { }

}

