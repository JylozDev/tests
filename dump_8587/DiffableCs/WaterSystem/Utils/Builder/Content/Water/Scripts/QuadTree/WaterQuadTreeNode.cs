namespace Utils.Builder.Content.Water.Scripts.QuadTree;

public struct WaterQuadTreeNode : IEquatable<WaterQuadTreeNode>
{
	public byte Deepness; //Field offset: 0x0
	public int2 MinWorldPosition; //Field offset: 0x4
	public int2 MaxWorldPosition; //Field offset: 0xC
	public int Node0; //Field offset: 0x14
	public int Node1; //Field offset: 0x18
	public int Node2; //Field offset: 0x1C
	public int Node3; //Field offset: 0x20
	public byte Count; //Field offset: 0x24

	public WaterQuadTreeNode(byte deepness, int2 minWorldPosition, int2 maxWorldPosition, int node0 = -1, int node1 = -1, int node2 = -1, int node3 = -1) { }

	public void AddNodeId(int nodeId) { }

	public bool DontHaveChildren() { }

	public override bool Equals(WaterQuadTreeNode other) { }

	public virtual bool Equals(object obj) { }

	public Vector3 GetBoundsCenter() { }

	public Vector3 GetBoundsSize() { }

	public int2 GetCenter() { }

	public int GetChildrenNodeId(int index) { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public int2 GetSize() { }

}

