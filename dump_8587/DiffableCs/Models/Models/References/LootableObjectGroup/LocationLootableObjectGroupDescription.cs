namespace Models.References.LootableObjectGroup;

[BinarySerializable]
public class LocationLootableObjectGroupDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly AABB <ResetZoneAabb>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<LocationHideObjectDescription>> <HideObjectsLazy>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<LocationLootNodeDescription>> <LootNodesLazy>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<StaticLootObjectDescription>> <StaticLootObjectsLazy>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<RandomLootObjectDescription>> <RandomLootObjectsLazy>k__BackingField; //Field offset: 0x58

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyList<LocationHideObjectDescription> HideObjects
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<LocationHideObjectDescription>> HideObjectsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<LocationLootNodeDescription> LootNodes
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<LocationLootNodeDescription>> LootNodesLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<RandomLootObjectDescription> RandomLootObjects
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<RandomLootObjectDescription>> RandomLootObjectsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AABB ResetZoneAabb
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public IReadOnlyList<StaticLootObjectDescription> StaticLootObjects
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<StaticLootObjectDescription>> StaticLootObjectsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationLootableObjectGroupDescription(string id, int index, int entityId, AABB resetZoneAabb, Lazy<IReadOnlyList`1<LocationHideObjectDescription>> hideObjectsLazy, Lazy<IReadOnlyList`1<LocationLootNodeDescription>> lootNodesLazy, Lazy<IReadOnlyList`1<StaticLootObjectDescription>> staticLootObjectsLazy, Lazy<IReadOnlyList`1<RandomLootObjectDescription>> randomLootObjectsLazy) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	public IReadOnlyList<LocationHideObjectDescription> get_HideObjects() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<LocationHideObjectDescription>> get_HideObjectsLazy() { }

	public IReadOnlyList<LocationLootNodeDescription> get_LootNodes() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<LocationLootNodeDescription>> get_LootNodesLazy() { }

	public IReadOnlyList<RandomLootObjectDescription> get_RandomLootObjects() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<RandomLootObjectDescription>> get_RandomLootObjectsLazy() { }

	[CompilerGenerated]
	public AABB get_ResetZoneAabb() { }

	public IReadOnlyList<StaticLootObjectDescription> get_StaticLootObjects() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<StaticLootObjectDescription>> get_StaticLootObjectsLazy() { }

	public static LocationLootableObjectGroupDescription New(string id, int index, int entityId, AABB resetZoneAabb, IReadOnlyList<LocationHideObjectDescription> hideObjects, IReadOnlyList<LocationLootNodeDescription> lootNodes, IReadOnlyList<StaticLootObjectDescription> staticLootObjects, IReadOnlyList<RandomLootObjectDescription> randomLootObjects) { }

}

