namespace Game.Battle.VendorTree.Models;

public class VendorTreeQuadrantModel
{
	[CompilerGenerated]
	private readonly VendorTreeQuadrant <Quadrant>k__BackingField; //Field offset: 0x10
	private readonly List<VendorTreeNodeModel> _allNodes; //Field offset: 0x18
	private readonly List<VendorTreeNodeModel> _children; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<VendorTreeNodeModel> <RootNodes>k__BackingField; //Field offset: 0x28

	public VendorTreeQuadrant Quadrant
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public List<VendorTreeNodeModel> RootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeQuadrantModel(VendorTreeQuadrant quadrant, List<VendorTreeNodeModel> allNodes) { }

	private int Comparison(VendorTreeNodeModel x, VendorTreeNodeModel y) { }

	[CompilerGenerated]
	public VendorTreeQuadrant get_Quadrant() { }

	[CompilerGenerated]
	public List<VendorTreeNodeModel> get_RootNodes() { }

	public void Recalculate(int startPosX) { }

	private void UpdateQuadrantRecursive(VendorTreeNodeModel node) { }

}

