namespace Utils.Builder.Content.Water.Scripts.QuadTree;

public class WaterQuadTreeMeshes : ScriptableObject
{
	public Mesh[] Meshes; //Field offset: 0x18
	public Vector3[] NodeScales; //Field offset: 0x20

	public WaterQuadTreeMeshes() { }

}

