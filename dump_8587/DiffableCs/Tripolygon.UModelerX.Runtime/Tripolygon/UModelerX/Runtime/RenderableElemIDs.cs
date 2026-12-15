namespace Tripolygon.UModelerX.Runtime;

public class RenderableElemIDs
{
	[SerializeField]
	public readonly List<Int32> vertexIDs; //Field offset: 0x10
	[SerializeField]
	public readonly List<Int32> edgeIDs; //Field offset: 0x18
	[SerializeField]
	public readonly List<Int32> faceIDs; //Field offset: 0x20
	[SerializeField]
	public readonly List<Int32> softVertexIDs; //Field offset: 0x28
	[SerializeField]
	public readonly List<Single> softVertexWeights; //Field offset: 0x30

	public RenderableElemIDs() { }

	public RenderableElemIDs(IEnumerable<Int32> inVertexIDs, IEnumerable<Int32> inEdgeIDs, IEnumerable<Int32> inFaceIDs, IEnumerable<Int32> inSoftVertexIDs = null, IEnumerable<Single> inSoftVertexWeights = null) { }

	public void Empty() { }

}

