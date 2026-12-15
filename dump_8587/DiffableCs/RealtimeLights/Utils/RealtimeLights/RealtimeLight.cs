namespace Utils.RealtimeLights;

[RequireComponent(typeof(Light))]
public class RealtimeLight : MonoBehaviour
{
	private float _defaultIntensity; //Field offset: 0x20
	[CompilerGenerated]
	private Light <Light>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <DontDisableWhenDisabledInSettings>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private RealtimeLightsSettings _settings; //Field offset: 0x38

	public float DefaultIntensity
	{
		 get { } //Length: 6
		 set { } //Length: 131
	}

	public private bool DontDisableWhenDisabledInSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Light Light
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealtimeLight() { }

	private void Awake() { }

	public float get_DefaultIntensity() { }

	[CompilerGenerated]
	public bool get_DontDisableWhenDisabledInSettings() { }

	[CompilerGenerated]
	public Light get_Light() { }

	public RealtimeLightsSettingsData GetSettingsData(RealtimeLightsSettings defaultSettings) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_DefaultIntensity(float value) { }

	[CompilerGenerated]
	private void set_DontDisableWhenDisabledInSettings(bool value) { }

	[CompilerGenerated]
	private void set_Light(Light value) { }

}

