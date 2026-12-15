namespace Models.Replication.ReplicatedBattleEntitiesCollections;

public interface IReplicatedBattleEntitiesCollections
{

	public void Clear() { }

	public IReplicatedBattleEntitiesCollection Get(BattleEntityReplicationDescription description) { }

}

