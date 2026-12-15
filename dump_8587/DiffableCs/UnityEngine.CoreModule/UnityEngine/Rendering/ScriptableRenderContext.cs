namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableDrawRenderersUtility.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderContext.bindings.h")]
[NativeHeader("Modules/UI/Canvas.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
[NativeHeader("Modules/UI/CanvasManager.h")]
[NativeType("Runtime/Graphics/ScriptableRenderLoop/ScriptableRenderContext.h")]
public struct ScriptableRenderContext : IEquatable<ScriptableRenderContext>
{
	private struct CullShadowCastersContext
	{
		public IntPtr cullResults; //Field offset: 0x0
		public ShadowSplitData* splitBuffer; //Field offset: 0x8
		public int splitBufferLength; //Field offset: 0x10
		public LightShadowCasterCullingInfo* perLightInfos; //Field offset: 0x18
		public int perLightInfoCount; //Field offset: 0x20

	}

	private static readonly ShaderTagId kRenderTypeTag; //Field offset: 0x0
	private IntPtr m_Ptr; //Field offset: 0x0

	private static ScriptableRenderContext() { }

	internal ScriptableRenderContext(IntPtr ptr) { }

	public RendererList CreateGizmoRendererList(Camera camera, GizmoSubset gizmoSubset) { }

	private RendererList CreateGizmoRendererList_Internal(Camera camera, GizmoSubset gizmoSubset) { }

	private static void CreateGizmoRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr camera, GizmoSubset gizmoSubset, out RendererList ret) { }

	public RendererList CreateRendererList(ref RendererListParams param) { }

	private RendererList CreateRendererList_Internal(IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount) { }

	private static void CreateRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, in ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount, out RendererList ret) { }

	public RendererList CreateShadowRendererList(ref ShadowDrawingSettings settings) { }

	private RendererList CreateShadowRendererList_Internal(IntPtr shadowDrawinSettings) { }

	private static void CreateShadowRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr shadowDrawinSettings, out RendererList ret) { }

	public RendererList CreateSkyboxRendererList(Camera camera) { }

	public RendererList CreateSkyboxRendererList(Camera camera, Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix) { }

	public RendererList CreateSkyboxRendererList(Camera camera, Matrix4x4 projectionMatrixL, Matrix4x4 viewMatrixL, Matrix4x4 projectionMatrixR, Matrix4x4 viewMatrixR) { }

	private RendererList CreateSkyboxRendererList_Internal(Camera camera, int mode, Matrix4x4 proj, Matrix4x4 view, Matrix4x4 projR, Matrix4x4 viewR) { }

	private static void CreateSkyboxRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr camera, int mode, in Matrix4x4 proj, in Matrix4x4 view, in Matrix4x4 projR, in Matrix4x4 viewR, out RendererList ret) { }

	public RendererList CreateUIOverlayRendererList(Camera camera, UISubset uiSubset) { }

	private RendererList CreateUIOverlayRendererList_Internal(Camera camera, UISubset uiSubset) { }

	private static void CreateUIOverlayRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr camera, UISubset uiSubset, out RendererList ret) { }

	public RendererList CreateWireOverlayRendererList(Camera camera) { }

	private RendererList CreateWireOverlayRendererList_Internal(Camera camera) { }

	private static void CreateWireOverlayRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr camera, out RendererList ret) { }

	public CullingResults Cull(ref ScriptableCullingParameters parameters) { }

	public void CullShadowCasters(CullingResults cullingResults, ShadowCastersCullingInfos infos) { }

	[Obsolete("DrawRenderers is obsolete and replaced with the RendererList API: construct a RendererList using ScriptableRenderContext.CreateRendererList and execture it using CommandBuffer.DrawRendererList.", False)]
	public void DrawRenderers(CullingResults cullingResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref RenderStateBlock stateBlock) { }

	[Obsolete("DrawRenderers is obsolete and replaced with the RendererList API: construct a RendererList using ScriptableRenderContext.CreateRendererList and execture it using CommandBuffer.DrawRendererList.", False)]
	public void DrawRenderers(CullingResults cullingResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings) { }

	private void DrawRenderers_Internal(IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount) { }

	private static void DrawRenderers_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, in ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount) { }

	[FreeFunction("PlayerEmitCanvasGeometryForCamera")]
	public static void EmitGeometryForCamera(Camera camera) { }

	private static void EmitGeometryForCamera_Injected(IntPtr camera) { }

	public override bool Equals(ScriptableRenderContext other) { }

	public virtual bool Equals(object obj) { }

	public void ExecuteCommandBuffer(CommandBuffer commandBuffer) { }

	[NativeThrows]
	private void ExecuteCommandBuffer_Internal(CommandBuffer commandBuffer) { }

	private static void ExecuteCommandBuffer_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr commandBuffer) { }

	public void ExecuteCommandBufferAsync(CommandBuffer commandBuffer, ComputeQueueType queueType) { }

	[NativeThrows]
	private void ExecuteCommandBufferAsync_Internal(CommandBuffer commandBuffer, ComputeQueueType queueType) { }

	private static void ExecuteCommandBufferAsync_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr commandBuffer, ComputeQueueType queueType) { }

	internal void GetCameras(List<Camera> results) { }

	private void GetCameras_Internal(Type listType, object resultList) { }

	public virtual int GetHashCode() { }

	public bool HasInvokeOnRenderObjectCallbacks() { }

	[FreeFunction("ScriptableRenderContext::HasInvokeOnRenderObjectCallbacks")]
	private static bool HasInvokeOnRenderObjectCallbacks_Internal() { }

	[FreeFunction("InitializeSortSettings")]
	internal static void InitializeSortSettings(Camera camera, out SortingSettings sortingSettings) { }

	private static void InitializeSortSettings_Injected(IntPtr camera, out SortingSettings sortingSettings) { }

	[FreeFunction("ScriptableRenderPipeline_Bindings::Internal_Cull")]
	private static void Internal_Cull(ref ScriptableCullingParameters parameters, ScriptableRenderContext renderLoop, IntPtr results) { }

	private static void Internal_Cull_Injected(ref ScriptableCullingParameters parameters, in ScriptableRenderContext renderLoop, IntPtr results) { }

	[FreeFunction("ScriptableRenderPipeline_Bindings::Internal_CullShadowCasters")]
	private static void Internal_CullShadowCasters(ScriptableRenderContext renderLoop, IntPtr context) { }

	private static void Internal_CullShadowCasters_Injected(in ScriptableRenderContext renderLoop, IntPtr context) { }

	internal IntPtr Internal_GetPtr() { }

	public void PrepareRendererListsAsync(List<RendererList> rendererLists) { }

	private void PrepareRendererListsAsync_Internal(object rendererLists) { }

	public RendererListStatus QueryRendererListStatus(RendererList rendererList) { }

	private RendererListStatus QueryRendererListStatus_Internal(RendererList handle) { }

	private static RendererListStatus QueryRendererListStatus_Internal_Injected(ref ScriptableRenderContext _unity_self, in RendererList handle) { }

	public void Submit() { }

	private void Submit_Internal() { }

}

