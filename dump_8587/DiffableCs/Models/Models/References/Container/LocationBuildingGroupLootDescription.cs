namespace Models.References.Container;

[BinarySerializable]
public class LocationBuildingGroupLootDescription
{
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<LocationContainerDescription>> <ContainersLazy>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<LocationLootNodeDescription>> <LootNodesLazy>k__BackingField; //Field offset: 0x20

	public IReadOnlyList<LocationContainerDescription> Containers
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<LocationContainerDescription>> ContainersLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 95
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

	public LocationBuildingGroupLootDescription(int index, Lazy<IReadOnlyList`1<LocationContainerDescription>> containersLazy, Lazy<IReadOnlyList`1<LocationLootNodeDescription>> lootNodesLazy) { }

	public IReadOnlyList<LocationContainerDescription> get_Containers() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<LocationContainerDescription>> get_ContainersLazy() { }

	[CompilerGenerated]
	public int get_Index() { }

	public IReadOnlyList<LocationLootNodeDescription> get_LootNodes() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<LocationLootNodeDescription>> get_LootNodesLazy() { }

	public static LocationBuildingGroupLootDescription New(int index, IReadOnlyList<LocationContainerDescription> containers, IReadOnlyList<LocationLootNodeDescription> lootNodes) { }

}

