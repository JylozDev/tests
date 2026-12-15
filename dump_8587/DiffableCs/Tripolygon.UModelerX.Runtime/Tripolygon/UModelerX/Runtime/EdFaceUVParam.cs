namespace Tripolygon.UModelerX.Runtime;

public struct EdFaceUVParam
{
	[SerializeField]
	public int faceID; //Field offset: 0x0
	[SerializeField]
	public List<FaceUVParam> uvParams; //Field offset: 0x8

	public int linkedElementID
	{
		 get { } //Length: 3
	}

	internal void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

	public int get_linkedElementID() { }

}

