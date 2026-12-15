namespace Utils.MemoryDetailsTool;

public static class MemoryDetailsTool
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<List`1<Component>, Int32> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <AnalyzeComponents>b__1_0(List<Component> list) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Renderer renderer; //Field offset: 0x10
		public Predicate<Renderer> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal bool <CalculateExcludedLodRenderers>b__0(Renderer r) { }

	}


	private static void AddTextureToCollection(MemoryReport memoryReport, Texture texture) { }

	private static void AnalyzeComponents(MemoryReport memoryReport, Transform[] allTransforms) { }

	private static void AnalyzeMaterialsAndTextures(MemoryReport memoryReport, GameObject obj, HashSet<Renderer> excludedRenderers) { }

	private static void AnalyzeMeshes(MemoryReport memoryReport, GameObject obj, HashSet<Renderer> excludedRenderers) { }

	public static void CalculateExcludedLodRenderers(LODGroup[] lodGroups, Dictionary<Int32, Boolean> lodLevels, HashSet<Renderer> excludedRenderers) { }

	public static LODGroup[] CollectLODGroups(GameObject obj, Dictionary<Int32, Boolean> levels) { }

	private static void CollectTexturesFromMaterial(MemoryReport memoryReport, Material material) { }

	public static MemoryReport GetMemoryReport(GameObject obj, HashSet<Renderer> excludedRenderers = null) { }

}

