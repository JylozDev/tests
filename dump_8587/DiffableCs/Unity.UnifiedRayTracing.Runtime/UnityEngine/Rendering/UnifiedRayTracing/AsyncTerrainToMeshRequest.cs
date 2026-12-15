namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct AsyncTerrainToMeshRequest
{
	private JobHandle m_JobHandle; //Field offset: 0x0
	private ComputeTerrainMeshJob m_Job; //Field offset: 0x10

	public bool done
	{
		 get { } //Length: 7
	}

	internal AsyncTerrainToMeshRequest(ComputeTerrainMeshJob job, JobHandle jobHandle) { }

	public bool get_done() { }

	public Mesh GetMesh() { }

	private List<Int32> TriangleIndicesWithoutHoles() { }

	public void WaitForCompletion() { }

}

