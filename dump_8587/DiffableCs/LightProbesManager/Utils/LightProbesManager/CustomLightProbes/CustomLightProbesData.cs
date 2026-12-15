namespace Utils.LightProbesManager.CustomLightProbes;

public class CustomLightProbesData : ScriptableObject
{
	public OrientedBoundingBoxData OrientedBoundingBoxData; //Field offset: 0x18
	public float3[] Vertices; //Field offset: 0x40
	public float3[] HullRays; //Field offset: 0x48
	public LightAndOcclusionProbeData[] LightAndOcclusionProbeDatas; //Field offset: 0x50
	public CustomLightProbesTetrahedron[] Tetrahedrons; //Field offset: 0x58
	public int DefaultTetrahedronIndex; //Field offset: 0x60

	public CustomLightProbesData() { }

}

