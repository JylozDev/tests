namespace UnityEngine.Rendering.Universal;

[ExcludeFromPreset]
public abstract class ScriptableRendererFeature : ScriptableObject, IDisposable
{
	[Obsolete("This enum is not used. #from(6000.3)", False)]
	internal enum IntermediateTextureUsage : int
	{
		Unknown = 0,
		Required = 1,
		NotRequired = 2,
	}

	[HideInInspector]
	[SerializeField]
	private bool m_Active; //Field offset: 0x18

	public bool isActive
	{
		 get { } //Length: 5
	}

	[Obsolete("This property is not used. #from(6000.3)", False)]
	protected override IntermediateTextureUsage useIntermediateTextures
	{
		 get { } //Length: 3
	}

	protected ScriptableRendererFeature() { }

	public abstract void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public abstract void Create() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	public bool get_isActive() { }

	protected override IntermediateTextureUsage get_useIntermediateTextures() { }

	public override void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData) { }

	private void OnEnable() { }

	private void OnValidate() { }

	internal override bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out Event atEvent, out MaskSize maskSize) { }

	public void SetActive(bool active) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData) { }

}

