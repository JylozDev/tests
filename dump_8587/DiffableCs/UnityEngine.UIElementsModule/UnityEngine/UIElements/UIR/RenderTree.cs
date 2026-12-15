namespace UnityEngine.UIElements.UIR;

internal class RenderTree
{
	[Flags]
	public enum AllowedClasses : int
	{
		Clipping = 1,
		Opacity = 2,
		Color = 4,
		TransformSize = 8,
		Visuals = 16,
		All = 31,
	}

	private static readonly ProfilerMarker k_MarkerClipProcessing; //Field offset: 0x0
	private static readonly ProfilerMarker k_MarkerOpacityProcessing; //Field offset: 0x8
	private static readonly ProfilerMarker k_MarkerColorsProcessing; //Field offset: 0x10
	private static readonly ProfilerMarker k_MarkerTransformProcessing; //Field offset: 0x18
	private static readonly ProfilerMarker k_MarkerVisualsProcessing; //Field offset: 0x20
	private RenderTreeManager m_RenderTreeManager; //Field offset: 0x10
	private DepthOrderedDirtyTracking m_DirtyTracker; //Field offset: 0x18
	private RenderChainCommand m_FirstCommand; //Field offset: 0x48
	private RenderData m_RootRenderData; //Field offset: 0x50
	public TextureId quadTextureId; //Field offset: 0x58
	public Rect quadRect; //Field offset: 0x5C
	public Rect quadUVRect; //Field offset: 0x6C
	public GCHandlePool m_GCHandlePool; //Field offset: 0x80
	internal RenderTree parent; //Field offset: 0x88
	internal RenderTree firstChild; //Field offset: 0x90
	internal RenderTree nextSibling; //Field offset: 0x98
	private AllowedClasses m_AllowedDirtyClasses; //Field offset: 0xA0

	internal DepthOrderedDirtyTracking dirtyTracker
	{
		internal get { } //Length: 7
	}

	internal RenderChainCommand firstCommand
	{
		internal get { } //Length: 7
	}

	internal RenderTreeManager renderTreeManager
	{
		internal get { } //Length: 5
	}

	internal RenderData rootRenderData
	{
		internal get { } //Length: 5
	}

	private static RenderTree() { }

	public RenderTree() { }

	internal void ChildWillBeRemoved(RenderData renderData) { }

	private void DepthFirstResetTextures(RenderData renderData) { }

	public void Dispose() { }

	internal DepthOrderedDirtyTracking get_dirtyTracker() { }

	internal RenderChainCommand get_firstCommand() { }

	internal RenderTreeManager get_renderTreeManager() { }

	internal RenderData get_rootRenderData() { }

	public void Init(RenderTreeManager renderTreeManager, RenderData rootRenderData) { }

	internal void OnRenderCommandAdded(RenderChainCommand command) { }

	internal void OnRenderCommandsRemoved(RenderChainCommand firstCommand, RenderChainCommand lastCommand) { }

	public void OnRenderDataOpacityChanged(RenderData renderData, bool hierarchical = false) { }

	public void OnRenderDataOpacityIdChanged(RenderData renderData) { }

	public void OnRenderDataTransformOrSizeChanged(RenderData renderData, bool transformChanged, bool clipRectSizeChanged) { }

	public void OnRenderDataVisualsChanged(RenderData renderData, bool hierarchical) { }

	public void ProcessChanges(ref ChainBuilderStats stats) { }

	public void Reset() { }

}

