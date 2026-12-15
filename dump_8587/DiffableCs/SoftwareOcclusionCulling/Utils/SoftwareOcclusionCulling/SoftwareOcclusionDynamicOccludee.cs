namespace Utils.SoftwareOcclusionCulling;

public class SoftwareOcclusionDynamicOccludee : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private OrientedBoundingBoxData <OrientedBoundingBoxData>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private MonoBehaviour _rendererProvider; //Field offset: 0x48
	private RendererOccludee _rendererOccludee; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsVisible>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsShadowVisible>k__BackingField; //Field offset: 0x59
	private bool _initialized; //Field offset: 0x5A

	public private bool IsShadowVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private OrientedBoundingBoxData OrientedBoundingBoxData
	{
		[CompilerGenerated]
		 get { } //Length: 29
		[CompilerGenerated]
		private set { } //Length: 26
	}

	public SoftwareOcclusionDynamicOccludee() { }

	internal void ApplyRendererState() { }

	[CompilerGenerated]
	public bool get_IsShadowVisible() { }

	[CompilerGenerated]
	public bool get_IsVisible() { }

	[CompilerGenerated]
	public OrientedBoundingBoxData get_OrientedBoundingBoxData() { }

	private void Initialize(ISharedRendererProvider provider) { }

	[Conditional("SOFTWARE_OCCLUSION")]
	private void OnDisable() { }

	[Conditional("SOFTWARE_OCCLUSION")]
	private void OnEnable() { }

	internal void ResetVisibility() { }

	[CompilerGenerated]
	private void set_IsShadowVisible(bool value) { }

	[CompilerGenerated]
	private void set_IsVisible(bool value) { }

	[CompilerGenerated]
	private void set_OrientedBoundingBoxData(OrientedBoundingBoxData value) { }

	internal void SetShadowVisibility(bool isVisible) { }

	internal void SetVisibility(bool isVisible) { }

}

