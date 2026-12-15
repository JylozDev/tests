namespace UnityEngine.UIElements;

public class Painter2D : IDisposable
{
	private struct Painter2DJob : IJobParallelFor
	{
		[NativeDisableUnsafePtrRestriction]
		public IntPtr painterHandle; //Field offset: 0x0
		[ReadOnly]
		public TempMeshAllocator allocator; //Field offset: 0x8
		[ReadOnly]
		public NativeSlice<Painter2DJobData> jobParameters; //Field offset: 0x10

		public override void Execute(int i) { }

	}

	private struct Painter2DJobData
	{
		public UnsafeMeshGenerationNode node; //Field offset: 0x0
		public int snapshotIndex; //Field offset: 0x8
		public IntPtr vectorImagePtr; //Field offset: 0x10
		public IntPtr texturePtr; //Field offset: 0x18

	}

	private static readonly MemoryLabel k_MemoryLabel; //Field offset: 0x0
	private const float k_DashPatternEpsilon = 0,001; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static bool <isPainterActive>k__BackingField; //Field offset: 0x10
	private static readonly ProfilerMarker s_StrokeMarker; //Field offset: 0x18
	private static readonly ProfilerMarker s_FillMarker; //Field offset: 0x20
	private static readonly ProfilerMarker s_ClipMarker; //Field offset: 0x28
	private MeshGenerationContext m_Ctx; //Field offset: 0x10
	internal DetachedAllocator m_DetachedAllocator; //Field offset: 0x18
	internal SafeHandleAccess m_Handle; //Field offset: 0x20
	private FillGradient m_CachedFillGradient; //Field offset: 0x28
	private Texture2D m_CachedFillTexture; //Field offset: 0x60
	private FillGradient m_CachedStrokeFillGradient; //Field offset: 0x68
	private List<Single> m_CachedDashPattern; //Field offset: 0xA0
	private List<Painter2DJobData> m_JobSnapshots; //Field offset: 0xA8
	private List<VectorImage> m_VectorImageToRelease; //Field offset: 0xB0
	private NativeArray<Painter2DJobData> m_JobParameters; //Field offset: 0xB8
	private bool m_Disposed; //Field offset: 0xC8
	private MeshGenerationCallback m_OnMeshGenerationDelegate; //Field offset: 0xD0

	internal static bool isPainterActive
	{
		[CompilerGenerated]
		internal set { } //Length: 84
	}

	private static Painter2D() { }

	internal Painter2D(MeshGenerationContext ctx) { }

	public Painter2D() { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

	private void OnMeshGeneration(MeshGenerationContext ctx, object data) { }

	internal void Reset() { }

	internal void ScheduleJobs(MeshGenerationContext mgc) { }

	[CompilerGenerated]
	internal static void set_isPainterActive(bool value) { }

}

