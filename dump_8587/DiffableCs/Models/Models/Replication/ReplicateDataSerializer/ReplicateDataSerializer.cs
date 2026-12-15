namespace Models.Replication.ReplicateDataSerializer;

public class ReplicateDataSerializer : IReplicateDataSerializer
{
	private readonly IWriteBinarySerializer _writeSerializer; //Field offset: 0x10
	private readonly IReadBinarySerializer _readSerializer; //Field offset: 0x18
	private readonly IPooledBinaryWriteStream _writeStream; //Field offset: 0x20

	public ReplicateDataSerializer() { }

	public override Byte[] Get(IData data) { }

	public override bool Update(IData data, Byte[] bytes) { }

}

