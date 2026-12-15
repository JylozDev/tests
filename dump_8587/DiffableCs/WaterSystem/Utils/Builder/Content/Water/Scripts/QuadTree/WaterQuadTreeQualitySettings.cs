namespace Utils.Builder.Content.Water.Scripts.QuadTree;

[CreateAssetMenu(fileName = "WaterQuadTreeQualitySettings", menuName = "ScriptableObjects/Water/QuadtreeQualitySettings", order = 0)]
public class WaterQuadTreeQualitySettings : ScriptableObject
{
	public Single[] NodeSwitchDistances; //Field offset: 0x18
	public Single[] NodeSwitchDistancesAboveTerrain; //Field offset: 0x20
	public float NodeSwitchDistanceMinHeight; //Field offset: 0x28
	public float NodeSwitchDistanceMaxHeight; //Field offset: 0x2C

	public WaterQuadTreeQualitySettings() { }

}

