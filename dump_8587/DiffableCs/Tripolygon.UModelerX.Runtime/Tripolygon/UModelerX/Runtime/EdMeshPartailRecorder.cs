namespace Tripolygon.UModelerX.Runtime;

public class EdMeshPartailRecorder
{
	public EdMesh edMesh; //Field offset: 0x10
	public HashSet<Int32> RecordVertexIndices; //Field offset: 0x18
	public HashSet<Int32> RecordEdgeIndices; //Field offset: 0x20
	public HashSet<Int32> RecordLoopIndices; //Field offset: 0x28
	public HashSet<Int32> RecordFaceIndices; //Field offset: 0x30
	public HashSet<Int32> RecordFaceHoleIndices; //Field offset: 0x38
	public HashSet<Int32> RecordUVIndices; //Field offset: 0x40

	public EdMeshPartailRecorder(EdMesh edMesh) { }

	public void ExpandBackup() { }

	public void SetEdge(int edgeID) { }

	public void SetFace(int faceID) { }

	public void SetFaceHole(int faceHoleID) { }

	public void SetLoop(int loopID) { }

	public void SetUV(int uvID) { }

	public void SetVertex(int vertexID) { }

}

