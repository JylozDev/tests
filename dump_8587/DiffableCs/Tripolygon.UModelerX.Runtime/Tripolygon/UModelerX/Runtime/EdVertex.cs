namespace Tripolygon.UModelerX.Runtime;

public struct EdVertex
{
	public int edge; //Field offset: 0x0
	public EEdRenderableFlag renderableFlags; //Field offset: 0x4

	public void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual string ToString() { }

}

