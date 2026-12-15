namespace ClientCore.Replication.ReadCharacterSerializer;

public interface IReadCharacterSerializer
{

	public void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex) { }

	public void ReadWhole(IBinaryReadStream stream, long tickIndex) { }

}

