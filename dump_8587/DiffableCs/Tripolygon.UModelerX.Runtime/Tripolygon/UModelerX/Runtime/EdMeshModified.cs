namespace Tripolygon.UModelerX.Runtime;

public class EdMeshModified : EdMeshBackup
{
	public int VertexSize; //Field offset: 0x170
	public int EdgeSize; //Field offset: 0x174
	public int LoopSize; //Field offset: 0x178
	public int FaceSize; //Field offset: 0x17C
	public int FaceHoleSize; //Field offset: 0x180
	public int UVSize; //Field offset: 0x184

	public EdMeshModified() { }

	public void RecordArrayCapacity(EdMesh edMesh) { }

	public bool ResetCapaticy(EdMesh edMesh) { }

	public void UpdateModified(EdMesh edMesh, EdBuildHint hint) { }

}

