namespace Models.Replication.ReplicatedBattleEntitiesCollection;

public class ReplicatedBattleEntitiesCollection : IReplicatedBattleEntitiesCollection
{
	private readonly Int32[] _entities; //Field offset: 0x10
	private int _count; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Description>k__BackingField; //Field offset: 0x20

	public override int Count
	{
		 get { } //Length: 4
	}

	public override BattleEntityReplicationDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReplicatedBattleEntitiesCollection(BattleEntityReplicationDescription description) { }

	public override void Add(int entityId) { }

	public override void Clear() { }

	public override int Get(int index) { }

	public override int get_Count() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Description() { }

}

