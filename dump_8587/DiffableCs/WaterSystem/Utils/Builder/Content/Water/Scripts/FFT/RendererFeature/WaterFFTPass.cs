namespace Utils.Builder.Content.Water.Scripts.FFT.RendererFeature;

public class WaterFFTPass : ScriptableRenderPass, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<InitialSpectrumWaterFFTPassData, ComputeGraphContext> <>9__23_0; //Field offset: 0x8
		public static BaseRenderFunc<WaterFFTPassData, ComputeGraphContext> <>9__23_1; //Field offset: 0x10
		public static BaseRenderFunc<GenerateWaterFFTMipMapsPassData, UnsafeGraphContext> <>9__23_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__23_0(InitialSpectrumWaterFFTPassData data, ComputeGraphContext context) { }

		internal void <RecordRenderGraph>b__23_1(WaterFFTPassData data, ComputeGraphContext context) { }

		internal void <RecordRenderGraph>b__23_2(GenerateWaterFFTMipMapsPassData data, UnsafeGraphContext context) { }

	}

	private class GenerateWaterFFTMipMapsPassData
	{
		public TextureHandle FFTInOutTextureHandle; //Field offset: 0x10

		public GenerateWaterFFTMipMapsPassData() { }

	}

	private class InitialSpectrumWaterFFTPassData
	{
		public BufferHandle SpectrumBuffer; //Field offset: 0x10
		public ComputeShader InitialSpectrumShader; //Field offset: 0x20
		public int InitialSpectrumKernel; //Field offset: 0x28
		public int ConjugateSpectrumKernel; //Field offset: 0x2C
		public int Resolution; //Field offset: 0x30
		public TextureHandle InitialSpectrumTextureHandle; //Field offset: 0x34
		public TextureHandle WavesDataTextureHandle; //Field offset: 0x44
		public TextureHandle WaterFFTInitializationBufferTextureHandle; //Field offset: 0x54
		public WaterFFTModuleSettings Settings; //Field offset: 0x68
		public WaterFFTRuntimeData RuntimeData; //Field offset: 0x70
		public Vector4 CutoffsLow; //Field offset: 0x78
		public Vector4 CutoffsHigh; //Field offset: 0x88

		public InitialSpectrumWaterFFTPassData() { }

	}

	private class WaterFFTPassData
	{
		public ComputeShader TimeDependentSpectrumShader; //Field offset: 0x10
		public ComputeShader FFTShader; //Field offset: 0x18
		public int CalculateAmplitudesKernel; //Field offset: 0x20
		public int FFTKernel; //Field offset: 0x24
		public int PostProcessKernel; //Field offset: 0x28
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Keyword", "Enabled"})]
		public ValueTuple<LocalKeyword, Boolean>[] FFTKeywordStates; //Field offset: 0x30
		public TextureHandle FFTInOutTextureHandle; //Field offset: 0x38
		public TextureHandle InitialSpectrumTextureHandle; //Field offset: 0x48
		public TextureHandle WavesDataTextureHandle; //Field offset: 0x58
		public TextureDesc FFTInOutTextureDesc; //Field offset: 0x68
		public WaterFFTModuleSettings Settings; //Field offset: 0xE8
		public WaterFFTRuntimeData RuntimeData; //Field offset: 0xF0

		public WaterFFTPassData() { }

	}

	private const GraphicsFormat _textureFormat = 48; //Field offset: 0x0
	private readonly int _resolution; //Field offset: 0x60
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Keyword", "Enabled"})]
	private readonly ValueTuple<LocalKeyword, Boolean>[] _fftKeywordStates; //Field offset: 0x68
	private readonly ComputeShader _initialSpectrumShader; //Field offset: 0x70
	private readonly ComputeShader _timeDependentSpectrumShader; //Field offset: 0x78
	private readonly ComputeShader _fftShader; //Field offset: 0x80
	private readonly int _initialSpectrumKernel; //Field offset: 0x88
	private readonly int _conjugateSpectrumKernel; //Field offset: 0x8C
	private readonly int _calculateAmplitudesKernel; //Field offset: 0x90
	private readonly int _fftKernel; //Field offset: 0x94
	private readonly int _postProcessKernel; //Field offset: 0x98
	private bool _spectrumIsInitialized; //Field offset: 0x9C
	private readonly WaterFFTModuleSettings _settings; //Field offset: 0xA0
	private readonly WaterFFTSpectrumParams[] _spectrum; //Field offset: 0xA8
	private readonly GraphicsBuffer _spectrumBuffer; //Field offset: 0xB0
	private readonly WaterFFTRuntimeData _runtimeData; //Field offset: 0xB8
	private RTHandle _initialSpectrumRTHandle; //Field offset: 0xC0
	private RTHandle _wavesDataRTHandle; //Field offset: 0xC8

	public WaterFFTPass(WaterFFTModuleSettings settings) { }

	public override void Dispose() { }

	private static void DoFFT(ComputeCommandBuffer cmd, ComputeShader computeShader, TextureHandle textureHandle, TextureDesc textureDesc, bool inverse, bool scale, bool permute, int fftKernel, int postProcessKernel) { }

	private static void ExecuteInitialSpectrumPass(InitialSpectrumWaterFFTPassData data, ComputeGraphContext context) { }

	private static void ExecuteMipMapsPass(GenerateWaterFFTMipMapsPassData data, UnsafeGraphContext context) { }

	private static void ExecuteWaterFFTPass(WaterFFTPassData data, ComputeGraphContext context) { }

	private static ValueTuple<LocalKeyword, Boolean>[] GetFFTKeywordStates(ComputeShader shader, int resolution) { }

	private static bool IsFFTVariantSupported(ComputeShader shader, int resolution) { }

	private static bool IsKernelSupported(ComputeShader shader, string kernelName, uint threadsX, uint threadsY) { }

	public static bool IsSupported(WaterFFTModuleSettings settings) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

