namespace Tripolygon.UModelerX.Runtime;

public struct EdLoop
{
	public int vertex; //Field offset: 0x0
	public int edge; //Field offset: 0x4
	public int face; //Field offset: 0x8
	public int uv; //Field offset: 0xC
	public int faceHole; //Field offset: 0x10
	public int radialPrev; //Field offset: 0x14
	public int radialNext; //Field offset: 0x18
	public int loopPrev; //Field offset: 0x1C
	public int loopNext; //Field offset: 0x20

	public void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual string ToString() { }

}

