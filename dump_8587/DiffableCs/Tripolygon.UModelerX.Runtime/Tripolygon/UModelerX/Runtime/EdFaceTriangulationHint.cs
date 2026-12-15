namespace Tripolygon.UModelerX.Runtime;

public struct EdFaceTriangulationHint
{
	[SerializeField]
	public int faceID; //Field offset: 0x0
	[SerializeField]
	public List<TriangulationHint> triangulationHints; //Field offset: 0x8

	internal void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

}

