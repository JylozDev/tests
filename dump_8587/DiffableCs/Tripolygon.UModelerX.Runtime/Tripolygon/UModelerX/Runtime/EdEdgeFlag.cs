namespace Tripolygon.UModelerX.Runtime;

public struct EdEdgeFlag
{
	[SerializeField]
	public int edgeID; //Field offset: 0x0
	[SerializeField]
	public EdgeFlag edgeFlag; //Field offset: 0x4

	public int linkedElementID
	{
		 get { } //Length: 3
	}

	internal void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

	public int get_linkedElementID() { }

}

