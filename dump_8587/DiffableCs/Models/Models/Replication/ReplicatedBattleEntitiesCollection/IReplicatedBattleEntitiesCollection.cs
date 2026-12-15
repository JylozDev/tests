namespace Models.Replication.ReplicatedBattleEntitiesCollection;

public interface IReplicatedBattleEntitiesCollection
{

	public int Count
	{
		 get { } //Length: 0
	}

	public BattleEntityReplicationDescription Description
	{
		 get { } //Length: 0
	}

	public void Add(int entityId) { }

	public void Clear() { }

	public int Get(int index) { }

	public int get_Count() { }

	public BattleEntityReplicationDescription get_Description() { }

}

