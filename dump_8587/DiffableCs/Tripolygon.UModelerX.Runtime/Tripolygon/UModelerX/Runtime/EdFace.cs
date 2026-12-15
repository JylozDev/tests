namespace Tripolygon.UModelerX.Runtime;

public struct EdFace
{
	public int entryLoop; //Field offset: 0x0
	public int entryHole; //Field offset: 0x4
	public EEdRenderableFlag renderableFlags; //Field offset: 0x8
	public int smoothingMask; //Field offset: 0xC
	public byte unwrappedChannel; //Field offset: 0x10
	public int matID; //Field offset: 0x14

	public void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual string ToString() { }

}

