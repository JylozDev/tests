namespace Utils.MemoryDetailsTool;

public class MemoryReport
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<List`1<Component>, Int32> <>9__17_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <ExcludeReport>b__17_0(List<Component> list) { }

	}

	public int GameObjectCount; //Field offset: 0x10
	public long GameObjectsMemory; //Field offset: 0x18
	public HashSet<GameObject> UniqueGameObjects; //Field offset: 0x20
	public int TotalComponentCount; //Field offset: 0x28
	public long ComponentsMemory; //Field offset: 0x30
	public Dictionary<String, List`1<Component>> ComponentsByType; //Field offset: 0x38
	public Dictionary<String, Int64> ComponentMemoryByType; //Field offset: 0x40
	public long MeshesMemory; //Field offset: 0x48
	public Dictionary<Mesh, Int32> UniqueMeshes; //Field offset: 0x50
	public Dictionary<Mesh, Int64> MeshMemory; //Field offset: 0x58
	public long MaterialsMemory; //Field offset: 0x60
	public Dictionary<Material, Int32> UniqueMaterials; //Field offset: 0x68
	public Dictionary<Material, Int64> MaterialMemory; //Field offset: 0x70
	public long TexturesMemory; //Field offset: 0x78
	public Dictionary<Texture, Int32> UniqueTextures; //Field offset: 0x80
	public Dictionary<Texture, Int64> TextureMemory; //Field offset: 0x88

	public MemoryReport() { }

	public void ExcludeReport(MemoryReport other) { }

	public void RecalculateMemory() { }

}

