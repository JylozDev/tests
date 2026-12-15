namespace Tripolygon.UModelerX.Runtime;

public class SubdivideModifierCache
{
	public int openSubdivID; //Field offset: 0x10
	public int openSubdivVerticesSize; //Field offset: 0x14
	public int openSubdivUVsSize; //Field offset: 0x18
	public EdMesh edMesh; //Field offset: 0x20
	public Vector3[] openSubdivVertices; //Field offset: 0x28
	public Vector2[] openSubdivUVs; //Field offset: 0x30

	public SubdivideModifierCache() { }

	public void Destroy() { }

	protected virtual void Finalize() { }

}

