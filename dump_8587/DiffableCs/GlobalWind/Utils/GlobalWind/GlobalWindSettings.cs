namespace Utils.GlobalWind;

[CreateAssetMenu(fileName = "GlobalWindSettings", menuName = "ScriptableObjects/GlobalWind/Settings")]
public class GlobalWindSettings : ScriptableObject
{
	public WindModeSettings[] WindModesSettings; //Field offset: 0x18

	public GlobalWindSettings() { }

}

