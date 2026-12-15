namespace UnityEngine.Rendering.Universal;

public class XRDepthMotionPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public XRDepthMotionPass <>4__this; //Field offset: 0x10
		public PassData passData; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		internal void <Render>b__0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal RendererListHandle objMotionRendererList; //Field offset: 0x10
		internal Matrix4x4[] previousViewProjectionStereo; //Field offset: 0x20
		internal Matrix4x4[] viewProjectionStereo; //Field offset: 0x28
		internal Material xrMotionVector; //Field offset: 0x30

		public PassData() { }

	}

	public const string k_MotionOnlyShaderTagIdName = "XRMotionVectors"; //Field offset: 0x0
	private static readonly ShaderTagId k_MotionOnlyShaderTagId; //Field offset: 0x0
	private const int k_XRViewCountPerPass = 2; //Field offset: 0x0
	private const int k_XRViewCount = 4; //Field offset: 0x0
	private static readonly int k_SpaceWarpNDCModifier; //Field offset: 0x4
	private RTHandle m_XRMotionVectorColor; //Field offset: 0x60
	private TextureHandle xrMotionVectorColor; //Field offset: 0x68
	private RTHandle m_XRMotionVectorDepth; //Field offset: 0x78
	private TextureHandle xrMotionVectorDepth; //Field offset: 0x80
	private bool m_XRSpaceWarpRightHandedNDC; //Field offset: 0x90
	private Matrix4x4[] m_StagingMatrixArray; //Field offset: 0x98
	private Matrix4x4[] m_PreviousStagingMatrixArray; //Field offset: 0xA0
	private Matrix4x4[] m_ViewProjection; //Field offset: 0xA8
	private Matrix4x4[] m_PreviousViewProjection; //Field offset: 0xB0
	private int m_LastFrameIndex; //Field offset: 0xB8
	private Material m_XRMotionVectorMaterial; //Field offset: 0xC0

	private static XRDepthMotionPass() { }

	public XRDepthMotionPass(RenderPassEvent evt, Shader xrMotionVector) { }

	public void Dispose() { }

	private static DrawingSettings GetObjectMotionDrawingSettings(Camera camera) { }

	private void ImportXRMotionColorAndDepth(RenderGraph renderGraph, UniversalCameraData cameraData) { }

	private void InitObjectMotionRendererLists(ref PassData passData, ref CullingResults cullResults, RenderGraph renderGraph, Camera camera) { }

	private void InitPassData(ref PassData passData, UniversalCameraData cameraData) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData) { }

	private void ResetMotionData() { }

	public void Update(ref UniversalCameraData cameraData) { }

}

