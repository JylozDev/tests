namespace Models.Replication.ReplicatedBattleEntitiesCollections;

public class ReplicatedBattleEntitiesCollections : IReplicatedBattleEntitiesCollections
{
	private readonly Dictionary<BattleEntityReplicationDescription, IReplicatedBattleEntitiesCollection> _dictionary; //Field offset: 0x10

	public ReplicatedBattleEntitiesCollections(IBattleEntitiesReplicationDescriptions descriptions) { }

	public override void Clear() { }

	public override IReplicatedBattleEntitiesCollection Get(BattleEntityReplicationDescription description) { }

}

