namespace Utils.Builder.Content.Water.Scripts.QuadTree;

[CreateAssetMenu(fileName = "WaterQuadtreeSettings", menuName = "ScriptableObjects/Water/QuadtreeSettings", order = 0)]
public class WaterQuadTreeSettings : ScriptableObject
{
	public int SmallestMeshVerticesPerSide; //Field offset: 0x18
	public int SmallestMeshSize; //Field offset: 0x1C
	public int QuadTreeDeepness; //Field offset: 0x20
	public int QuadTreeRootNodesPerSideCount; //Field offset: 0x24
	public int QuadTreeDeepnessSimpleQuadsMeshesLast; //Field offset: 0x28
	public int2 Offset; //Field offset: 0x2C
	[Tooltip("Ноды разделяются на дополнительные ноды только если расстояние до берега меньше либо равно NearShoreDistance.")]
	public float NearShoreDistance; //Field offset: 0x34
	[Tooltip("Ноды не создаются если расстояние в глубь терренйна больше FarFromShoreDistance.")]
	public float FarFromShoreDistance; //Field offset: 0x38
	[Tooltip("Высота террейна с которой ноды не создаются под ним.")]
	public float TerrainHeightToHideWater; //Field offset: 0x3C

	public WaterQuadTreeSettings() { }

}

