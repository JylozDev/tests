namespace UnityEngine.UIElements.UIR;

internal class RenderTreeCompositor : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DrawOperation> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal DrawOperation <.ctor>b__15_0() { }

	}

	private class DrawOperation
	{
		private DrawOperationType m_Type; //Field offset: 0x10
		private VisualElement m_VisualElement; //Field offset: 0x18
		private RenderTree m_RenderTree; //Field offset: 0x20
		private PostProcessingPass m_FilterPass; //Field offset: 0x28
		private int m_FilterPassIndex; //Field offset: 0x80
		private FilterFunction m_Filter; //Field offset: 0x88
		public RectInt bounds; //Field offset: 0xF8
		public RectInt drawSourceBounds; //Field offset: 0x108
		public Vector4 drawSourceTexOffsets; //Field offset: 0x118
		public Vector2 pixelsPerPoint; //Field offset: 0x128
		private PostProcessingMargins m_ReadMargins; //Field offset: 0x130
		private PostProcessingMargins m_WriteMargins; //Field offset: 0x140
		private bool m_HasMargins; //Field offset: 0x150
		public Nullable<Rect> visibleRect; //Field offset: 0x154
		public bool hasVisibleRect; //Field offset: 0x168
		public Vector4 chainMargins; //Field offset: 0x16C
		public int chainPassCount; //Field offset: 0x17C
		public bool hasChainMargins; //Field offset: 0x180
		public AtlasBlock dstAtlasBlock; //Field offset: 0x188
		public TextureId dstTextureId; //Field offset: 0x1B8
		public DrawOperation parent; //Field offset: 0x1C0
		public DrawOperation firstChild; //Field offset: 0x1C8
		public DrawOperation lastChild; //Field offset: 0x1D0
		public DrawOperation prevSibling; //Field offset: 0x1D8
		public DrawOperation nextSibling; //Field offset: 0x1E0

		public FilterFunction filter
		{
			 get { } //Length: 80
		}

		public PostProcessingPass FilterPass
		{
			 get { } //Length: 53
		}

		public int FilterPassIndex
		{
			 get { } //Length: 7
		}

		public PostProcessingMargins readMargins
		{
			 get { } //Length: 56
		}

		public RenderTree renderTree
		{
			 get { } //Length: 5
		}

		public DrawOperationType type
		{
			 get { } //Length: 95
		}

		public VisualElement visualElement
		{
			 get { } //Length: 5
		}

		public PostProcessingMargins writeMargins
		{
			 get { } //Length: 56
		}

		public DrawOperation() { }

		public void AddChild(DrawOperation op) { }

		private void EnsureMargins() { }

		public FilterFunction get_filter() { }

		public PostProcessingPass get_FilterPass() { }

		public int get_FilterPassIndex() { }

		public PostProcessingMargins get_readMargins() { }

		public RenderTree get_renderTree() { }

		public DrawOperationType get_type() { }

		public VisualElement get_visualElement() { }

		public PostProcessingMargins get_writeMargins() { }

		public void Init(VisualElement ve, in PostProcessingPass filterPass, int filterPassIndex, FilterFunction filter) { }

		public void Init(RenderTree renderTree) { }

		private void InitPointers() { }

		public void Reset() { }

	}

	private enum DrawOperationType : int
	{
		Undefined = 0,
		RenderTree = 1,
		Effect = 2,
	}

	private const float k_PixelSnapTolerance = 0,01; //Field offset: 0x0
	private const float k_VisibleBoundsGrid = 32; //Field offset: 0x0
	private static Vector4[] s_UVRects; //Field offset: 0x0
	private readonly RenderTreeManager m_RenderTreeManager; //Field offset: 0x10
	private DrawOperation m_RootOperation; //Field offset: 0x18
	private List<RenderTexture> m_AllocatedTextures; //Field offset: 0x20
	private MaterialPropertyBlock m_Block; //Field offset: 0x28
	private ObjectPool<DrawOperation> m_DrawOperationPool; //Field offset: 0x30
	private int m_MaxBlockWidth; //Field offset: 0x38
	private int m_MaxBlockHeight; //Field offset: 0x3C
	private float m_PixelsPerPoint; //Field offset: 0x40
	private Vector2 m_PanelPixelSize; //Field offset: 0x44
	private Rect m_PanelRect; //Field offset: 0x4C
	private bool m_PanelIsFlat; //Field offset: 0x5C
	private bool m_HasScreenClip; //Field offset: 0x5D
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposed>k__BackingField; //Field offset: 0x5E

	protected private bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static RenderTreeCompositor() { }

	public RenderTreeCompositor(RenderTreeManager owner) { }

	private void AddChildrenOperations_DepthFirst(DrawOperation parentOperation, RenderTree renderTree) { }

	private void ApplyEffectParameters(PostProcessingPass effect, FilterFunction filter, VisualElement source, bool readsGamma) { }

	private void AssignTextureIds_DepthFirst(DrawOperation op) { }

	private void BuildDrawOperationTree(RenderTree rootRenderTree) { }

	private void CleanupOperation_PostOrder(DrawOperation op) { }

	private void CleanupOperationTree() { }

	private Vector2 ComputePixelsPerPoint(DrawOperation op, Nullable<Rect> pointBounds, bool clippedToVisible) { }

	public override void Dispose() { }

	protected void Dispose(bool disposing) { }

	private void EnsureChainMargins(DrawOperation op) { }

	private void ExecuteDrawOperation_PostOrder(DrawOperation op) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	private static PostProcessingMargins GetReadMargins(PostProcessingPass effect, FilterFunction func) { }

	private Nullable<Rect> GetVisibleRect(DrawOperation treeOp) { }

	private static PostProcessingMargins GetWriteMargins(PostProcessingPass effect, FilterFunction func) { }

	private static Rect InflateBy(Rect r, Vector4 margins) { }

	private static Rect InflateByMargins(Rect r, PostProcessingMargins margins, Vector2 scale) { }

	private static Nullable<Rect> Intersect(Rect a, Rect b) { }

	private static Rect PixelsToPoints(RectInt r, Vector2 pixelsPerPoint) { }

	public void RenderNestedPasses() { }

	private static Rect ScaleRect(Rect r, Vector2 scale) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	private static int SnapMaxOutward(int snappedMin, float max, float extent) { }

	internal static RectInt SnapOutwardToPixels(Rect r) { }

	private bool TryGetVisibleBounds(DrawOperation op, out Rect visible) { }

	private static bool TryInvertFlat(in Matrix4x4 m, out Matrix4x4 inverse) { }

	public void Update(RenderTree rootRenderTree) { }

	private void UpdateDrawBounds_PostOrder(DrawOperation op) { }

}

