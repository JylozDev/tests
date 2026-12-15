namespace Tripolygon.UModelerX.Runtime;

public class EdMeshRebuilder
{
	public EdMesh edMesh; //Field offset: 0x10
	public Dictionary<Int32, Int32> RebuildVertexIndices; //Field offset: 0x18
	public Dictionary<Int32, Int32> RebuildEdgeIndices; //Field offset: 0x20
	public Dictionary<Int32, Int32> RebuildLoopIndices; //Field offset: 0x28
	public Dictionary<Int32, Int32> RebuildFaceIndices; //Field offset: 0x30
	public Dictionary<Int32, Int32> RebuildFaceHoleIndices; //Field offset: 0x38
	public Dictionary<Int32, Int32> RebuildUVIndices; //Field offset: 0x40

	public EdMeshRebuilder(EdMesh edMesh) { }

}

