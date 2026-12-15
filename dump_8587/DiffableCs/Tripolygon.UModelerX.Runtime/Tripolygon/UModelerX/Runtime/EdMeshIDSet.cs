namespace Tripolygon.UModelerX.Runtime;

public class EdMeshIDSet : ISerializationCallbackReceiver
{
	public HashSet<Int32> VertexIDSet; //Field offset: 0x10
	public HashSet<Int32> EdgeIDSet; //Field offset: 0x18
	public HashSet<Int32> LoopIDSet; //Field offset: 0x20
	public HashSet<Int32> FaceIDSet; //Field offset: 0x28
	public HashSet<Int32> FaceHoleIDSet; //Field offset: 0x30
	public HashSet<Int32> UVIDSet; //Field offset: 0x38
	private EdMesh edMesh; //Field offset: 0x40
	public Int32[] serializedVertexIDSet; //Field offset: 0x48
	public Int32[] serializedEdgeIDSet; //Field offset: 0x50
	public Int32[] serializedLoopIDSet; //Field offset: 0x58
	public Int32[] serializedFaceIDSet; //Field offset: 0x60
	public Int32[] serializedFaceHoleIDSet; //Field offset: 0x68
	public Int32[] serializedUVIDSet; //Field offset: 0x70

	public bool HasID
	{
		 get { } //Length: 147
	}

	public EdMeshIDSet() { }

	public void Clear() { }

	public bool get_HasID() { }

	private void KillEdges(IEnumerable<Int32> inEdgeIDs) { }

	public void KillElement(EdMesh edMesh) { }

	private void KillFaces(IEnumerable<Int32> inFaceIDs) { }

	private void KillHolesInFace(IEnumerable<Int32> inFaceHoleIDs) { }

	private void KillLoops(IEnumerable<Int32> inLoopIDs) { }

	private void KillUVs(IEnumerable<Int32> inUVIDs) { }

	private void KillVertices(IEnumerable<Int32> inVertexIDs) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

