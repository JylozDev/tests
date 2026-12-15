namespace OccaSoftware.AutoExposure.Runtime;

public class AutoExposureRenderFeature : ScriptableRendererFeature
{
	private enum PassType : int
	{
		Compute = 0,
		Fragment = 1,
		None = 2,
	}

	internal class Settings
	{
		public RenderPassEvent renderPassEvent; //Field offset: 0x10

		public Settings() { }

	}

	public Settings settings; //Field offset: 0x20
	private AutoExposureOverride autoExposure; //Field offset: 0x28
	private AutoExposureComputeRenderPass computeRenderPass; //Field offset: 0x30
	private AutoExposureFragmentRenderPass fragmentRenderPass; //Field offset: 0x38
	private bool warningReported; //Field offset: 0x40
	private PassType passType; //Field offset: 0x44

	public AutoExposureRenderFeature() { }

	[CompilerGenerated]
	internal static bool <AddRenderPasses>g__IsExcludedCameraType|19_0(CameraType type) { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	private bool DeviceHasXRSinglePassInstancedRenderingEnabled() { }

	private bool DeviceSupportsComputeShaders() { }

	protected virtual void Dispose(bool disposing) { }

	private void InitializeCompute() { }

	private void InitializeFragment() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Recreate(Scene current, Scene next) { }

	internal bool RegisterAutoExposureStackComponent() { }

	internal void Setup() { }

	public virtual void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData) { }

}

