namespace OccaSoftware.MotionBlur.Runtime;

public class MotionBlurRendererFeature : ScriptableRendererFeature
{
	internal class Settings
	{
		public RenderPassEvent maskPassEvent; //Field offset: 0x10
		public RenderPassEvent blurPassEvent; //Field offset: 0x14

		public Settings() { }

	}

	private const string shaderName = "MotionBlurCompute"; //Field offset: 0x0
	public Settings settings; //Field offset: 0x20
	private MotionBlurRenderPass motionBlurPass; //Field offset: 0x28
	private MotionBlurMaskRenderPass motionBlurMaskPass; //Field offset: 0x30
	private ComputeShader shader; //Field offset: 0x38
	private bool warnedNoComputeSupport; //Field offset: 0x40
	private bool warnedXRUnsupported; //Field offset: 0x41
	private BetterMotionBlur motionBlur; //Field offset: 0x48

	public MotionBlurRendererFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	private bool DeviceSupportsComputeShaders() { }

	protected virtual void Dispose(bool disposing) { }

	private bool IsExcludedCameraType(CameraType type) { }

	public bool LoadComputeShader() { }

	internal bool RegisterMotionBlurStackComponent() { }

}

