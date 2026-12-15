namespace UnityEngine.UIElements;

internal class ATGTextJobSystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ManagedJobData <.cctor>b__26_0() { }

		internal void <.cctor>b__26_1(ManagedJobData inst) { }

		internal Dictionary<Int32, HashSet`1<UInt32>> <.cctor>b__26_2() { }

		internal void <.cctor>b__26_3(Dictionary<Int32, HashSet`1<UInt32>> dict) { }

	}

	private struct ConvertToUIRVertexJobData : IJobFor
	{
		public GCHandle managedJobDataHandle; //Field offset: 0x0
		[ReadOnly]
		public TempMeshAllocator alloc; //Field offset: 0x8

		public override void Execute(int index) { }

	}

	private struct GenerateTextJobData : IJobFor
	{
		public GCHandle managedJobDataHandle; //Field offset: 0x0
		[ReadOnly]
		public TempMeshAllocator alloc; //Field offset: 0x8

		public override void Execute(int index) { }

	}

	private class ManagedJobData
	{
		public TextElement textElement; //Field offset: 0x10
		public MeshGenerationNode node; //Field offset: 0x18
		public NativeTextInfo textInfo; //Field offset: 0x20
		public bool success; //Field offset: 0x38
		public List<Texture2D> atlases; //Field offset: 0x40
		public List<Single> sdfScales; //Field offset: 0x48
		public List<NativeSlice`1<Vertex>> vertices; //Field offset: 0x50
		public List<NativeSlice`1<UInt16>> indices; //Field offset: 0x58
		public List<GlyphRenderMode> renderModes; //Field offset: 0x60
		public List<List`1<List`1<Int32>>> textElementIndicesByMesh; //Field offset: 0x68
		public List<Boolean> hasMultipleColorsByMesh; //Field offset: 0x70
		public Dictionary<Int32, HashSet`1<UInt32>> missingGlyphsPerFontAsset; //Field offset: 0x78
		public bool hasMissingGlyphs; //Field offset: 0x80

		public ManagedJobData() { }

		public void Clear() { }

	}

	private struct PrepareShapingJob : IJobFor
	{
		public GCHandle managedJobDataHandle; //Field offset: 0x0

		public override void Execute(int index) { }

	}

	private static readonly ObjectPool<ManagedJobData> s_JobDataPool; //Field offset: 0x0
	private static ObjectPool<Dictionary`2<Int32, HashSet`1<UInt32>>> s_AggregatedMissingGlyphsPool; //Field offset: 0x8
	private static readonly ProfilerMarker k_GenerateTextMarker; //Field offset: 0x10
	private static readonly ProfilerMarker k_ATGTextJobMarker; //Field offset: 0x18
	private static readonly ProfilerMarker k_PrepareShapingMarker; //Field offset: 0x20
	private static readonly bool k_IsMultiThreaded; //Field offset: 0x28
	private static List<UInt32> s_GlyphsToAddBuffer; //Field offset: 0x30
	private GCHandle textJobDatasHandle; //Field offset: 0x10
	private List<ManagedJobData> textJobDatas; //Field offset: 0x18
	private bool hasPendingTextWork; //Field offset: 0x20
	internal MeshGenerationCallback m_GenerateTextJobifiedCallback; //Field offset: 0x28
	internal MeshGenerationCallback m_PopulateGlyphsCallback; //Field offset: 0x30
	internal MeshGenerationCallback m_AddDrawEntriesCallback; //Field offset: 0x38
	private List<TextElement> m_PrepareShapingDataList; //Field offset: 0x40

	private static ATGTextJobSystem() { }

	public ATGTextJobSystem() { }

	private void AddDrawEntries(MeshGenerationContext mgc, object _) { }

	private static void ConvertMeshInfoToUIRVertex(Span<ATGMeshInfo> meshInfos, TempMeshAllocator alloc, TextElement visualElement, List<List`1<List`1<Int32>>> textElementIndicesByMesh, List<Boolean> hasMultipleColorsByMesh, ref List<Texture2D>& atlases, ref List<NativeSlice`1<Vertex>>& verticesArray, ref List<NativeSlice`1<UInt16>>& indicesArray, ref List<GlyphRenderMode>& renderModes, ref List<Single>& sdfScales) { }

	public void GenerateText(MeshGenerationContext mgc, TextElement textElement) { }

	private void GenerateTextJobified(MeshGenerationContext mgc, object _) { }

	private void PopulateGlyphs(MeshGenerationContext mgc, object _) { }

	internal void PrepareShapingBeforeLayout(BaseVisualElementPanel panel) { }

	private static bool PrepareTextElementForJobsOnMainThread(TextElement textElement) { }

}

