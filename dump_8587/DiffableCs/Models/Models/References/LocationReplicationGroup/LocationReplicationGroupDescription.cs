namespace Models.References.LocationReplicationGroup;

public class LocationReplicationGroupDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Int32[] <LootNodeEntityIds>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Int32[] <StaticLootObjectEntityIds>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Int32[] <RandomLootObjectEntityIds>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Int32[] <PointOfInterestEntityIds>k__BackingField; //Field offset: 0x48

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Int32[] LootNodeEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Int32[] PointOfInterestEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Int32[] RandomLootObjectEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Int32[] StaticLootObjectEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationReplicationGroupDescription(int index, int entityId, Vector3 position, Int32[] lootNodeEntityIds, Int32[] staticLootObjectEntityIds, Int32[] randomLootObjectEntityIds, Int32[] pointOfInterestEntityIds) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public Int32[] get_LootNodeEntityIds() { }

	[CompilerGenerated]
	public Int32[] get_PointOfInterestEntityIds() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Int32[] get_RandomLootObjectEntityIds() { }

	[CompilerGenerated]
	public Int32[] get_StaticLootObjectEntityIds() { }

}

