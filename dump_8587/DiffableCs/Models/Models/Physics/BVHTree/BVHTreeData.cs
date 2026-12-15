namespace Models.Physics.BVHTree;

public class BVHTreeData
{
	public BVHTreeNode[] Nodes; //Field offset: 0x10
	public int Root; //Field offset: 0x18
	public int FreeNodes; //Field offset: 0x1C

	public BVHTreeData() { }

}

