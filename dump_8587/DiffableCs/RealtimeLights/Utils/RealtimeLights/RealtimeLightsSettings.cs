namespace Utils.RealtimeLights;

[CreateAssetMenu(fileName = "RealtimeLightsSettings", menuName = "ScriptableObjects/Light/RealtimeLightsSettings", order = 0)]
public class RealtimeLightsSettings : ScriptableObject
{
	public float DisableDistance; //Field offset: 0x18
	public float FalloffStartDistance; //Field offset: 0x1C
	public float DisableShadowDistance; //Field offset: 0x20
	public float FalloffShadowStartDistance; //Field offset: 0x24

	public RealtimeLightsSettings() { }

	public RealtimeLightsSettingsData ToData() { }

}

