namespace Tripolygon.UModelerX.Runtime;

public struct ComputeMesh
{
	public Vector3[] vertices; //Field offset: 0x0
	public Color32[] extra; //Field offset: 0x8
	public Int32[] triangles; //Field offset: 0x10

	public void Clear() { }

	public void SetExtra(Color32[] extra, int arraySize) { }

	public void SetTriangles(Int32[] triangles, int arraySize) { }

	public void SetVertices(Vector3[] vertices, int arraySize) { }

}

