namespace Utils.LensFlareCullingSystem;

[RequireComponent(typeof(LensFlareComponentSRP))]
public class LensFlareCullingView : MonoBehaviour
{
	[SerializeField]
	private LensFlareCullingSettings _cullingSettings; //Field offset: 0x20
	private float _defaultIntensity; //Field offset: 0x28
	[CompilerGenerated]
	private LensFlareComponentSRP <LensFlareComponent>k__BackingField; //Field offset: 0x30

	public float DefaultIntensity
	{
		 get { } //Length: 6
		 set { } //Length: 269
	}

	public private LensFlareComponentSRP LensFlareComponent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LensFlareCullingView() { }

	private void Awake() { }

	public float get_DefaultIntensity() { }

	[CompilerGenerated]
	public LensFlareComponentSRP get_LensFlareComponent() { }

	public LensFlareSettingsData GetSettingsData(LensFlareCullingSettings defaultCullingSettings) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_DefaultIntensity(float value) { }

	[CompilerGenerated]
	private void set_LensFlareComponent(LensFlareComponentSRP value) { }

}

