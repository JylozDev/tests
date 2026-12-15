namespace Tripolygon.UModelerX.Runtime;

public class RenderableEdgeIter : ElemIter
{
	private EEdRenderableFlag filterFlag; //Field offset: 0x20
	private EdEdgePool edgePool; //Field offset: 0x28

	public RenderableEdgeIter(EdMesh inMesh, EEdRenderableFlag inFilterFlag) { }

	public virtual bool MoveNext() { }

}

