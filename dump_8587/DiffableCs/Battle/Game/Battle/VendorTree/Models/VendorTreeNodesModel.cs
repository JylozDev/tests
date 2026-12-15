namespace Game.Battle.VendorTree.Models;

public class VendorTreeNodesModel
{
	private readonly VendorTreeNodeViewDescriptions _viewDescriptions; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<VendorTreeNodeModel> <AllNodes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Dictionary<VendorTreeQuadrant, VendorTreeQuadrantModel> <RootNodesByQuadrant>k__BackingField; //Field offset: 0x20

	public List<VendorTreeNodeModel> AllNodes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<VendorTreeQuadrant, VendorTreeQuadrantModel> RootNodesByQuadrant
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeNodesModel(VendorTreeNodeViewDescriptions viewDescriptions, RealmVersion realmVersion) { }

	[CompilerGenerated]
	public List<VendorTreeNodeModel> get_AllNodes() { }

	[CompilerGenerated]
	public Dictionary<VendorTreeQuadrant, VendorTreeQuadrantModel> get_RootNodesByQuadrant() { }

	public void Recalculate() { }

}

