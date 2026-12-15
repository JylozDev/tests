namespace Models.Replication.ReplicationIndexes;

public class ReplicationIndexesMap
{
	private readonly DualDictionaryModel<Int32, Int32> _entityIdToIndex; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Description>k__BackingField; //Field offset: 0x18

	public BattleEntityReplicationDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReplicationIndexesMap(BattleEntityReplicationDescription description) { }

	public void Add(int entityId, int index) { }

	[CompilerGenerated]
	public BattleEntityReplicationDescription get_Description() { }

	public void RemoveByEntityId(int entityId) { }

	public void RemoveByIndex(int index) { }

	public bool TryGetEntityId(int index, out int entityId) { }

	public bool TryGetIndex(int entityId, out int index) { }

}

