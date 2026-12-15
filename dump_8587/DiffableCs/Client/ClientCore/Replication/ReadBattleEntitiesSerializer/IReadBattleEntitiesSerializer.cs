namespace ClientCore.Replication.ReadBattleEntitiesSerializer;

public interface IReadBattleEntitiesSerializer
{

	public void ReadDiff(IBinaryReadStream stream, long fromTickIndex, long toTickIndex) { }

	public void ReadWhole(IBinaryReadStream stream, long tickIndex) { }

}

