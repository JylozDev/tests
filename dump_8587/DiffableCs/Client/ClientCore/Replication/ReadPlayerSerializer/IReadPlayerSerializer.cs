namespace ClientCore.Replication.ReadPlayerSerializer;

public interface IReadPlayerSerializer
{

	public void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex) { }

	public void ReadWhole(IBinaryReadStream stream, long tickIndex) { }

}

