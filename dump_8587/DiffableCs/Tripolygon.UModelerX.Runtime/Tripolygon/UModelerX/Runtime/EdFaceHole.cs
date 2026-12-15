namespace Tripolygon.UModelerX.Runtime;

public struct EdFaceHole
{
	public int face; //Field offset: 0x0
	public int entryLoop; //Field offset: 0x4
	public int nextHole; //Field offset: 0x8
	public int prevHole; //Field offset: 0xC

	public void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual string ToString() { }

}

