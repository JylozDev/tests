namespace OccaSoftware.AutoExposure.Runtime;

internal static class AutoExposureExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <SetRenderFunc>b__6_0(PassData data, UnsafeGraphContext context) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass7_0
	{
		public PassData data; //Field offset: 0x0
		public bool xrRendering; //Field offset: 0x8
		public bool isSceneView; //Field offset: 0x9

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass7_1
	{
		public CommandBuffer cmd; //Field offset: 0x0

	}

	internal class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal TextureHandle destination; //Field offset: 0x20
		internal int width; //Field offset: 0x30
		internal int height; //Field offset: 0x34
		internal bool isSceneViewType; //Field offset: 0x38
		internal bool isXRRendering; //Field offset: 0x39
		internal RTHandle aeHandle; //Field offset: 0x40
		internal uint threadGroupSizeX; //Field offset: 0x48
		internal uint threadGroupSizeY; //Field offset: 0x4C
		internal Texture meteringMaskTexture; //Field offset: 0x50
		internal ComputeShader computeShader; //Field offset: 0x58
		internal int mainKernel; //Field offset: 0x60
		internal ComputeBuffer constDataBuffer; //Field offset: 0x68
		internal ComputeBuffer camBuffer; //Field offset: 0x70
		internal Texture2D compensationCurveParameter; //Field offset: 0x78
		internal int updateKernel; //Field offset: 0x80
		internal int rtKernel; //Field offset: 0x84
		internal AutoExposureAdaptationMode adaptationMode; //Field offset: 0x88
		internal float evMin; //Field offset: 0x8C
		internal float evMax; //Field offset: 0x90
		internal float evCompensation; //Field offset: 0x94
		internal float darkToLightSpeed; //Field offset: 0x98
		internal float lightToDarkSpeed; //Field offset: 0x9C
		internal bool isFirst; //Field offset: 0xA0
		internal int meteringMaskMode; //Field offset: 0xA4
		internal float meteringProceduralFalloff; //Field offset: 0xA8

		public PassData() { }

	}

	private static readonly ConstantData[] _data; //Field offset: 0x0

	private static AutoExposureExtensions() { }

	[CompilerGenerated]
	internal static void <ExecutePass>g__ExecuteComputeShader|7_0(CommandBuffer cmd, ref <>c__DisplayClass7_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static int <ExecutePass>g__GetGroupCount|7_1(int textureDimension, uint groupSize) { }

	[CompilerGenerated]
	internal static void <ExecutePass>g__SetupConstantData|7_2(ref <>c__DisplayClass7_0 unnamed_param_0, ref <>c__DisplayClass7_1 unnamed_param_1) { }

	public static TextureHandle CreateDestinationTexture(RenderGraph renderGraph, UniversalResourceData resourceData) { }

	private static void ExecutePass(PassData data, UnsafeGraphContext context) { }

	public static PassData GetPassData(PassData passData, UniversalResourceData resourceData, TextureHandle destination, RenderTextureDescriptor aeDescriptor, UniversalCameraData cameraData, RTHandle aeHandle, uint threadGroupSizeX, uint threadGroupSizeY, AutoExposureOverride autoExposure, ComputeShader computeShader, int mainKernel, ComputeBuffer constDataBuffer, ComputeBuffer camBuffer, int updateKernel, int rtKernel, bool isFirst) { }

	public static void SetRenderFunc(IUnsafeRenderGraphBuilder builder, UniversalResourceData resourceData, TextureHandle destination) { }

	public static void UseTextures(IUnsafeRenderGraphBuilder builder, TextureHandle source, TextureHandle destination) { }

	public static ConstantData[] WrapInArray(ConstantData value) { }

}

