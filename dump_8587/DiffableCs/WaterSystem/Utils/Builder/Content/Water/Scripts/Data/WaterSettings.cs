namespace Utils.Builder.Content.Water.Scripts.Data;

[CreateAssetMenu(fileName = "WaterSettings", menuName = "ScriptableObjects/Water/Settings", order = 0)]
public class WaterSettings : ScriptableObject
{
	public Gradient AbsorptionRamp; //Field offset: 0x18
	public Gradient AbsorptionRampObjects; //Field offset: 0x20
	public Gradient AbsorptionRampWhereGeometryNotVisible; //Field offset: 0x28
	public Gradient ScatterRamp; //Field offset: 0x30
	public Texture2D FoamRamp; //Field offset: 0x38
	public Gradient DeepWaterRamp; //Field offset: 0x40
	public List<Wave> Waves; //Field offset: 0x48
	public int RandomSeed; //Field offset: 0x50
	public BasicWaves BasicWaveSettings; //Field offset: 0x58
	public FoamSettings FoamSettings; //Field offset: 0x60
	public bool Init; //Field offset: 0x68

	public WaterSettings() { }

}

