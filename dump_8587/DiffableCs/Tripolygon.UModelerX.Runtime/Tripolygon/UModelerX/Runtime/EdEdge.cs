namespace Tripolygon.UModelerX.Runtime;

public struct EdEdge
{
	public int v0; //Field offset: 0x0
	public int v1; //Field offset: 0x4
	public int loop; //Field offset: 0x8
	public int v0DLPrevEdge; //Field offset: 0xC
	public int v0DLNextEdge; //Field offset: 0x10
	public int v1DLPrevEdge; //Field offset: 0x14
	public int v1DLNextEdge; //Field offset: 0x18
	public EEdRenderableFlag renderableFlags; //Field offset: 0x1C

	public void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual string ToString() { }

}

