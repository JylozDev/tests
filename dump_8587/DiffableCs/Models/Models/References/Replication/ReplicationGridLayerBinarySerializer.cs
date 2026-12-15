namespace Models.References.Replication;

[Extension]
public static class ReplicationGridLayerBinarySerializer
{

	[Extension]
	public static bool TryReadReplicationGridLayer(IBinaryReadStream stream, out ReplicationGridLayer value) { }

	[Extension]
	public static void WriteReplicationGridLayer(IBinaryWriteStream stream, ReplicationGridLayer value) { }

}

