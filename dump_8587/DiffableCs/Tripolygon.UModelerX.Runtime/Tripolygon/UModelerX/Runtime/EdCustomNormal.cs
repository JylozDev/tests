namespace Tripolygon.UModelerX.Runtime;

public struct EdCustomNormal
{
	[SerializeField]
	public int loopID; //Field offset: 0x0
	[SerializeField]
	public Quaternion customNormal; //Field offset: 0x4

	public int linkedElementID
	{
		 get { } //Length: 3
	}

	internal void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

	public int get_linkedElementID() { }

}

