namespace Tripolygon.UModelerX.Runtime;

public struct EdFaceColor
{
	[SerializeField]
	public int faceID; //Field offset: 0x0
	[SerializeField]
	public Color32 color32; //Field offset: 0x4

	public int linkedElementID
	{
		 get { } //Length: 3
	}

	internal void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

	public int get_linkedElementID() { }

}

