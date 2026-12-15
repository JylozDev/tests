namespace Game.Rendering.CloudsShadow;

public class CloudsShadowRenderFeature : ScriptableRendererFeature
{
	internal class Settings
	{
		public Shader BlurShader; //Field offset: 0x10
		public ClampedFloatParameter BlurAmount; //Field offset: 0x18
		[Header("Camera Settings")]
		public LayerMask LayerMask; //Field offset: 0x20
		public float NearClip; //Field offset: 0x24
		public float FarClip; //Field offset: 0x28
		public int OrthographicSize; //Field offset: 0x2C
		public Vector3 CameraPosition; //Field offset: 0x30
		public Vector3 CameraRotation; //Field offset: 0x3C

		public Settings() { }

	}

	[SerializeField]
	private Settings _settings; //Field offset: 0x20
	private CloudsShadowRenderPass _cloudsShadowRenderPass; //Field offset: 0x28
	private Material _material; //Field offset: 0x30

	public CloudsShadowRenderFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

}

