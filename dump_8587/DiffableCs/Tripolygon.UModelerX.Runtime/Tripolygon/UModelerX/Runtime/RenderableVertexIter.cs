namespace Tripolygon.UModelerX.Runtime;

public class RenderableVertexIter : ElemIter
{
	private EEdRenderableFlag filterFlag; //Field offset: 0x20
	private EdVertexPool vertexPool; //Field offset: 0x28

	public RenderableVertexIter(EdMesh inMesh, EEdRenderableFlag inFilterFlag) { }

	public virtual bool MoveNext() { }

}

