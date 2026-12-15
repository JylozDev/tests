namespace UnityEngine.Rendering.Universal;

internal interface IEdgeStore
{

	public NativeArray<ShadowEdge> GetOutsideEdges(NativeArray<Vector3> vertices, NativeArray<Int32> indices) { }

}

