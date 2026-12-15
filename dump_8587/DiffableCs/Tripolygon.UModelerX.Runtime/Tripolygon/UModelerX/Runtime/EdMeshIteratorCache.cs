namespace Tripolygon.UModelerX.Runtime;

public class EdMeshIteratorCache
{
	private EdMesh edMesh; //Field offset: 0x10
	private EdIteratorCache vertexUVIter; //Field offset: 0x18
	private EdIteratorCache vertexEdgeIter; //Field offset: 0x20
	private EdIteratorCache vertexLoopIter; //Field offset: 0x28
	private EdIteratorCache edgeLoopIter; //Field offset: 0x30
	private EdIteratorCache faceLoopIter; //Field offset: 0x38
	private EdIteratorCache faceFaceHoleIter; //Field offset: 0x40
	private EdIteratorCache faceHoleLoopIter; //Field offset: 0x48
	private EdIteratorCache uvLoopIter; //Field offset: 0x50

	public EdMeshIteratorCache() { }

	public void Clear() { }

	public void ResetCache() { }

	public void SetEdMesh(EdMesh edMesh) { }

	public List<Int32> VertexLoopCollect(int vertexID) { }

}

