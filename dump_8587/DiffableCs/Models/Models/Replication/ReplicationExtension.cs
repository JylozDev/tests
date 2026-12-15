namespace Models.Replication;

[Extension]
public static class ReplicationExtension
{

	[Extension]
	public static void ReadQuaternion(IBinaryReadStream stream, out Quaternion value) { }

	[Extension]
	public static void ReadVector3(IBinaryReadStream stream, out Vector3 value) { }

	[Extension]
	public static bool TryReadBattleEntityBytes(IBinaryReadStream stream, out ReadOnlySpan<Byte>& bytes) { }

	[Extension]
	public static bool TryReadBattleEntityId(IBinaryReadStream stream, out int entityId) { }

	[Extension]
	public static bool TryReadQuaternion(IBinaryReadStream stream, out Quaternion value) { }

	[Extension]
	public static bool TryReadVector2(IBinaryReadStream stream, out Vector2 value) { }

	[Extension]
	public static bool TryReadVector3(IBinaryReadStream stream, out Vector3 value) { }

	[Extension]
	public static void WriteBattleEntityBytes(IBinaryWriteStream stream, ReadOnlySpan<Byte> bytes) { }

	[Extension]
	public static void WriteBattleEntityId(IBinaryWriteStream stream, int entityId) { }

	[Extension]
	public static void WriteQuaternion(IBinaryWriteStream stream, Quaternion value) { }

	[Extension]
	public static void WriteVector2(IBinaryWriteStream stream, Vector2 value) { }

	[Extension]
	public static void WriteVector3(IBinaryWriteStream stream, Vector3 value) { }

}

