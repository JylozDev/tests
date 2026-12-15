namespace Models.Physics.Types;

[Extension]
public static class PhysicsBodyIdTypeBinarySerializer
{

	[Extension]
	public static bool TryReadPhysicsBodyIdType(IBinaryReadStream stream, out PhysicsBodyIdType value) { }

	[Extension]
	public static void WritePhysicsBodyIdType(IBinaryWriteStream stream, PhysicsBodyIdType value) { }

}

