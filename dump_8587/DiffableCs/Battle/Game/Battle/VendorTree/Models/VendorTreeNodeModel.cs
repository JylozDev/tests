namespace Game.Battle.VendorTree.Models;

public class VendorTreeNodeModel
{
	private readonly VendorTreeNodeViewDescriptions _viewDescriptions; //Field offset: 0x10
	private readonly List<VendorTreeNodeModel> _children; //Field offset: 0x18
	[CompilerGenerated]
	private VendorTreeQuadrant <Quadrant>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly VendorTreeNodeDescription <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private VendorTreeNodeViewDescription <ViewDescription>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly List<VendorTreeNodeModel> <Children>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly List<VendorTreeNodeModel> <Parents>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Vector2Int <Coords>k__BackingField; //Field offset: 0x48

	public List<VendorTreeNodeModel> Children
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private Vector2Int Coords
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public VendorTreeNodeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsRoot
	{
		 get { } //Length: 74
	}

	public List<VendorTreeNodeModel> Parents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeQuadrant Quadrant
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public VendorTreeNodeViewDescription ViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public VendorTreeNodeModel(VendorTreeNodeDescription description, List<VendorTreeNodeModel> children, List<VendorTreeNodeModel> parents) { }

	private int Comparison(VendorTreeNodeModel x, VendorTreeNodeModel y) { }

	[CompilerGenerated]
	public List<VendorTreeNodeModel> get_Children() { }

	[CompilerGenerated]
	public Vector2Int get_Coords() { }

	[CompilerGenerated]
	public VendorTreeNodeDescription get_Description() { }

	public bool get_IsRoot() { }

	[CompilerGenerated]
	public List<VendorTreeNodeModel> get_Parents() { }

	[CompilerGenerated]
	public VendorTreeQuadrant get_Quadrant() { }

	[CompilerGenerated]
	public VendorTreeNodeViewDescription get_ViewDescription() { }

	public void RecalculateGlobalCoordsRecursive(ref int posX, int posY) { }

	public void Resort() { }

	[CompilerGenerated]
	private void set_Coords(Vector2Int value) { }

	[CompilerGenerated]
	public void set_Quadrant(VendorTreeQuadrant value) { }

	[CompilerGenerated]
	public void set_ViewDescription(VendorTreeNodeViewDescription value) { }

}

