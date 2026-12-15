namespace OccaSoftware.AutoExposure.Runtime;

internal sealed class AutoExposureComputeRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private struct <>c__DisplayClass27_0
	{
		public RTHandle source; //Field offset: 0x0
		public AutoExposureComputeRenderPass <>4__this; //Field offset: 0x8
		public RenderTextureDescriptor desc; //Field offset: 0x10
		public Camera camera; //Field offset: 0x48
		public bool xrRendering; //Field offset: 0x50
		public bool isSceneView; //Field offset: 0x51

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass27_1
	{
		public CommandBuffer cmd; //Field offset: 0x0

	}

	internal struct ConstantData
	{
		public float evMin; //Field offset: 0x0
		public float evMax; //Field offset: 0x4
		public float evCompensation; //Field offset: 0x8
		public int adaptationMode; //Field offset: 0xC
		public float darkToLightInterp; //Field offset: 0x10
		public float lightToDarkInterp; //Field offset: 0x14
		public float deltaTime; //Field offset: 0x18
		public uint screenSizeX; //Field offset: 0x1C
		public uint screenSizeY; //Field offset: 0x20
		public int isFirstFrame; //Field offset: 0x24
		public int meteringMaskMode; //Field offset: 0x28
		public float meteringProceduralFalloff; //Field offset: 0x2C

		public ConstantData(float evMin, float evMax, float evCompensation, int adaptationMode, float darkToLightInterp, float lightToDarkInterp, float deltaTime, uint screenSizeX, uint screenSizeY, int isFirstFrame, int meteringMaskMode, float meteringProceduralFalloff) { }

	}

	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal RenderTextureDescriptor renderTextureDescriptor; //Field offset: 0x20
		internal Camera camera; //Field offset: 0x58
		internal bool isSceneViewType; //Field offset: 0x60
		internal bool isXRRendering; //Field offset: 0x61

		public PassData() { }

	}

	internal static class ShaderParams
	{
		public static int MeteringMaskTexture; //Field offset: 0x0
		public static int Constants; //Field offset: 0x4
		public static int Data; //Field offset: 0x8
		public static int _AutoExposureTarget; //Field offset: 0xC
		public static int ExposureCompensationCurve; //Field offset: 0x10

		private static ShaderParams() { }

	}

	private const string profilerTag = "[Auto Exposure] Compute Pass"; //Field offset: 0x0
	private const string cmdBufferName = "AEPass"; //Field offset: 0x0
	private const string shaderName = "os-AutoExposureCompute"; //Field offset: 0x0
	private const string handleId = "AutoExposureHandle"; //Field offset: 0x0
	private ComputeShader computeShader; //Field offset: 0x60
	private ComputeBuffer constDataBuffer; //Field offset: 0x68
	private int mainKernel; //Field offset: 0x70
	private int updateKernel; //Field offset: 0x74
	private int rtKernel; //Field offset: 0x78
	private bool isFirst; //Field offset: 0x7C
	private uint threadGroupSizeX; //Field offset: 0x80
	private uint threadGroupSizeY; //Field offset: 0x84
	private RTHandle aeHandle; //Field offset: 0x88
	private Dictionary<Camera, ComputeBuffer> camBufferPairs; //Field offset: 0x90
	private AutoExposureOverride autoExposure; //Field offset: 0x98

	public AutoExposureComputeRenderPass() { }

	[CompilerGenerated]
	private void <ConfigurePass>g__SetupCameraBufferPair|23_0(Camera camera) { }

	[CompilerGenerated]
	private void <ConfigurePass>g__SetupKernel|23_2() { }

	[CompilerGenerated]
	private void <ConfigurePass>g__SetupRenderTexture|23_1(RenderTextureDescriptor descriptor) { }

	[CompilerGenerated]
	private void <ExecutePass>g__ExecuteComputeShader|27_0(CommandBuffer cmd, ref <>c__DisplayClass27_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static int <ExecutePass>g__GetGroupCount|27_1(int textureDimension, uint groupSize) { }

	[CompilerGenerated]
	private void <ExecutePass>g__SetupConstantData|27_2(ref <>c__DisplayClass27_0 unnamed_param_0, ref <>c__DisplayClass27_1 unnamed_param_1) { }

	public RenderTextureDescriptor ConfigurePass(RenderTextureDescriptor cameraTextureDescriptor, Camera camera) { }

	internal void Dispose() { }

	[Obsolete]
	public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	private void ExecutePass(PassData data, UnsafeGraphContext context) { }

	public void ExecutePass(CommandBuffer cmd, RTHandle source, RenderTextureDescriptor cameraTextureDescriptor, Camera camera, bool isSceneViewCamera, bool isXRRendering) { }

	public bool LoadComputeShader() { }

	private void OnAssemblyReload() { }

	public virtual void OnCameraCleanup(CommandBuffer cmd) { }

	[Obsolete]
	public virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void Setup(AutoExposureOverride autoExposure) { }

}

