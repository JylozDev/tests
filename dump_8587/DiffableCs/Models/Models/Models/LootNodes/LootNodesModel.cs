namespace Models.Models.LootNodes;

[DefaultMember("Item")]
public class LootNodesModel
{
	private readonly Dictionary<LocationLootNodeDescription, LootNodeModel> _models; //Field offset: 0x10

	public LootNodeModel Item
	{
		 get { } //Length: 83
	}

	public LootNodesModel(ReferenceMapData<LocationLootNodeDescription, LootNodeData> lootNodesData, ReadOnlyEnum<LocationLootNodeDescription> descriptions) { }

	public LootNodeModel get_Item(LocationLootNodeDescription description) { }

	public void Reset(Random random) { }

}

