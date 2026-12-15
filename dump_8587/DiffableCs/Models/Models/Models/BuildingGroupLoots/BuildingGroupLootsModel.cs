namespace Models.Models.BuildingGroupLoots;

public class BuildingGroupLootsModel
{
	private readonly Dictionary<LocationContainerDescription, List`1<BuildingGroupLootModel>> _containersGroups; //Field offset: 0x10
	private readonly Dictionary<LocationLootNodeDescription, List`1<BuildingGroupLootModel>> _lootNodesGroups; //Field offset: 0x18
	private readonly List<BuildingGroupLootModel> _groups; //Field offset: 0x20

	public BuildingGroupLootsModel(IReadOnlyList<LocationBuildingGroupLootDescription> groupLoots) { }

	public IEnumerable<BuildingGroupLootModel> GetAssociatedGroups(LocationContainerDescription container) { }

	public IEnumerable<BuildingGroupLootModel> GetAssociatedGroups(LocationLootNodeDescription lootNode) { }

	public void Reset() { }

}

