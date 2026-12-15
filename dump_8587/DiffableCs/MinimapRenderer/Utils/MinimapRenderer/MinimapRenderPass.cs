namespace Utils.MinimapRenderer;

public class MinimapRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Renderer> <>9__10_0; //Field offset: 0x8
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__13_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <Initialize>b__10_0(Renderer renderer) { }

		internal void <RecordRenderGraph>b__13_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		public Matrix4x4 WorldToCameraMatrix; //Field offset: 0x10
		public Matrix4x4 ProjectionMatrix; //Field offset: 0x50
		public Color ClearColor; //Field offset: 0x90
		public List<Renderer> MapMeshes; //Field offset: 0xA0
		public HashSet<Renderer> Renderers; //Field offset: 0xA8
		public HashSet<Renderer> RenderersOnBorder; //Field offset: 0xB0
		public List<Renderer> VisibleMarkersInCameraFrustumReused; //Field offset: 0xB8
		public Rect MinimapBorderRect; //Field offset: 0xC0
		public Comparison<Renderer> FrontToBackComparision; //Field offset: 0xD0
		public Plane[] CameraPlanesCache; //Field offset: 0xD8

		public PassData() { }

	}

	private readonly Comparison<Renderer> _frontToBackComparison; //Field offset: 0x60
	private readonly Color _minimapBackgroundColor; //Field offset: 0x68
	private readonly Plane[] _cameraPlanesCache; //Field offset: 0x78
	private readonly List<Renderer> _visibleMarkersInCameraFrustum; //Field offset: 0x80
	private Rect _minimapBorderRect; //Field offset: 0x88
	private Camera _minimapCamera; //Field offset: 0x98
	private List<Renderer> _mapMeshes; //Field offset: 0xA0
	private MinimapRenderersModel _minimapRenderersModel; //Field offset: 0xA8
	private RTHandle _minimapRTHandle; //Field offset: 0xB0

	public MinimapRenderPass() { }

	public void Dispose() { }

	private static void DrawRendererList(HashSet<Renderer> rendererList, List<Renderer> visibleMarkersInCameraFrustumReused, Plane[] cameraPlanesCache, Comparison<Renderer> frontToBackComparision, RasterCommandBuffer commandBuffer) { }

	private static void ExecutePass(PassData data, RasterGraphContext context) { }

	private static int FrontToBackComparison(Renderer renderer0, Renderer renderer1) { }

	public void Initialize(RenderTexture minimapRenderTexture, Camera minimapCamera, Renderer[] mapMeshes, MinimapRenderersModel minimapRenderersModel, Rect minimapBorderRect) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

