namespace Models.Replication.ReplicateDataSerializer;

public interface IReplicateDataSerializer
{

	public Byte[] Get(IData data) { }

	public bool Update(IData data, Byte[] bytes) { }

}

