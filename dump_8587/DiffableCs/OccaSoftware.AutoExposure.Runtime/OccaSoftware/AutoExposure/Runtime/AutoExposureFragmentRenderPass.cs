namespace OccaSoftware.AutoExposure.Runtime;

internal sealed class AutoExposureFragmentRenderPass : ScriptableRenderPass
{
	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal Camera camera; //Field offset: 0x20
		internal bool isSceneViewType; //Field offset: 0x28

		public PassData() { }

	}

	private static class ShaderParams
	{
		public static int _SampleCount; //Field offset: 0x0
		public static int _Response; //Field offset: 0x4
		public static int _ClampingEnabled; //Field offset: 0x8
		public static int _ClampingBracket; //Field offset: 0xC
		public static int _AnimateSamplePositions; //Field offset: 0x10
		public static int _IsFirstFrame; //Field offset: 0x14
		public static int _MeteringMaskMode; //Field offset: 0x18
		public static int _MeteringMaskTexture; //Field offset: 0x1C
		public static int _MeteringProceduralFalloff; //Field offset: 0x20
		public static int _AdaptationMode; //Field offset: 0x24
		public static int _FixedCompensation; //Field offset: 0x28
		public static int _DarkToLightSpeed; //Field offset: 0x2C
		public static int _LightToDarkSpeed; //Field offset: 0x30
		public static int _EvMin; //Field offset: 0x34
		public static int _EvMax; //Field offset: 0x38
		public static int _ExposureCompensationCurve; //Field offset: 0x3C

		private static ShaderParams() { }

	}

	private const string profilerTag = "[Auto Exposure] Fragment Pass"; //Field offset: 0x0
	private const string outputId = "_AutoExposureResults"; //Field offset: 0x0
	private const string persistentDataId = "_AutoExposureDataPrevious"; //Field offset: 0x0
	private const string sourceID = "_Source"; //Field offset: 0x0
	private const string blitScreenPath = "OccaSoftware/AutoExposure/BlitScreen"; //Field offset: 0x0
	private const string blitDataPath = "OccaSoftware/AutoExposure/FragmentBlitData"; //Field offset: 0x0
	private const string perFrameDataId = "_AutoExposureData"; //Field offset: 0x0
	private const string calculateExposurePath = "OccaSoftware/AutoExposure/FragmentCalculateExposure"; //Field offset: 0x0
	private const string applyExposurePath = "OccaSoftware/AutoExposure/FragmentApply"; //Field offset: 0x0
	private const string cmdBufferName = "AEPass"; //Field offset: 0x0
	private const string downscaleId = "_DownscaleResults"; //Field offset: 0x0
	private RTHandle target; //Field offset: 0x60
	private RTHandle[] downscaledSource; //Field offset: 0x68
	private RTHandle perFrameDataRt; //Field offset: 0x70
	private Material calculateExposure; //Field offset: 0x78
	private Material applyExposure; //Field offset: 0x80
	private Material blitData; //Field offset: 0x88
	private Material blitScreen; //Field offset: 0x90
	private Dictionary<Camera, RenderTexture> cameraTextureMapping; //Field offset: 0x98
	private AutoExposureOverride autoExposure; //Field offset: 0xA0
	private bool isFirst; //Field offset: 0xA8

	public AutoExposureFragmentRenderPass() { }

	[CompilerGenerated]
	private void <RecordRenderGraph>b__27_0(PassData data, UnsafeGraphContext context) { }

	private void ClearRenderTexture(RenderTexture renderTexture) { }

	public void ConfigurePass(RenderTextureDescriptor cameraTextureDescriptor, Camera camera) { }

	internal void Dispose() { }

	[Obsolete]
	public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	private void ExecutePass(PassData data, UnsafeGraphContext context) { }

	public void ExecutePass(CommandBuffer cmd, RTHandle source, Camera camera, bool isSceneViewCamera) { }

	private void GetShaderAndSetupMaterial(string path, ref Material material) { }

	public virtual void OnCameraCleanup(CommandBuffer cmd) { }

	[Obsolete]
	public virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void Setup(AutoExposureOverride autoExposure) { }

	private void SetupMaterials() { }

	private void WriteShaderParams(ref CommandBuffer cmd, bool isSceneView) { }

}

