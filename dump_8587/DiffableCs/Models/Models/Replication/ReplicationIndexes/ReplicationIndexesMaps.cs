namespace Models.Replication.ReplicationIndexes;

[DefaultMember("Item")]
public class ReplicationIndexesMaps
{
	private readonly Dictionary<BattleEntityReplicationDescription, ReplicationIndexesMap> _dictionary; //Field offset: 0x10

	public ReplicationIndexesMap Item
	{
		 get { } //Length: 318
	}

	public ReplicationIndexesMaps() { }

	public ReplicationIndexesMap get_Item(BattleEntityReplicationDescription description) { }

	public bool TryGet(BattleEntityReplicationDescription description, out ReplicationIndexesMap replicationIndexesMap) { }

}

