namespace Models.Replication.BattleEntityReadDescription;

public class BattleEntityReadDescription
{
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <ReplicationDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IEntityStreamReader <EntityStreamReader>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IEntityDataBuilder <EntityDataBuilder>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly EntityCacheType <EntityCacheType>k__BackingField; //Field offset: 0x28

	public EntityCacheType EntityCacheType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IEntityDataBuilder EntityDataBuilder
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEntityStreamReader EntityStreamReader
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleEntityReplicationDescription ReplicationDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleEntityReadDescription(BattleEntityReplicationDescription replicationDescription, IEntityStreamReader entityStreamReader, IEntityDataBuilder entityDataBuilder, EntityCacheType entityCacheType) { }

	[CompilerGenerated]
	public EntityCacheType get_EntityCacheType() { }

	[CompilerGenerated]
	public IEntityDataBuilder get_EntityDataBuilder() { }

	[CompilerGenerated]
	public IEntityStreamReader get_EntityStreamReader() { }

	[CompilerGenerated]
	public BattleEntityReplicationDescription get_ReplicationDescription() { }

}

