namespace Utils.Builder.Content.Water.Scripts.QuadTree;

[PreferBinarySerialization]
public class WaterQuadTreeData : ScriptableObject
{
	public Int32[] RootNodeIds; //Field offset: 0x18
	public WaterQuadTreeNode[] Nodes; //Field offset: 0x20

	public WaterQuadTreeData() { }

}

