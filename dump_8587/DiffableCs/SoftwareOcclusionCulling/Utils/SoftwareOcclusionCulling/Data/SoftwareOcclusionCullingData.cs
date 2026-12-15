namespace Utils.SoftwareOcclusionCulling.Data;

public class SoftwareOcclusionCullingData
{
	public float3[] MeshOccluderVertices; //Field offset: 0x10
	public int3[] MeshOccluderIndices; //Field offset: 0x18
	public Boolean[] MeshOccluderIndicesPerformBackFaceCulling; //Field offset: 0x20
	public int2[] MeshChunkIndexStartAndCount; //Field offset: 0x28
	public Bounds[] MeshChunkBounds; //Field offset: 0x30
	public List<OrientedBoundingBoxData> Occludees; //Field offset: 0x38
	public List<RendererOccludee> OccludeesRenderers; //Field offset: 0x40
	public List<OccludeeScreenSizeCullingMode> OccludeesScreenSizeCullingMode; //Field offset: 0x48
	public List<OrientedBoundingBoxData> OccludeesForShadow; //Field offset: 0x50
	public Bounds[] OccludeesBoundsForShadow; //Field offset: 0x58
	public List<Renderer> SceneParticleSystemsRenderer; //Field offset: 0x60
	public Light DirectionalLight; //Field offset: 0x68

	public SoftwareOcclusionCullingData() { }

}

