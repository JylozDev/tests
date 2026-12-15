namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator;

public class BSPTree2DNode
{
	private PlaneEx plane_; //Field offset: 0x10
	private List<Edge> coEdges_; //Field offset: 0xC0
	public BSPTree2DNode negative; //Field offset: 0xC8
	public BSPTree2DNode positive; //Field offset: 0xD0

	public List<Edge> coedges
	{
		 get { } //Length: 8
	}

	public PlaneEx plane
	{
		 get { } //Length: 124
		 set { } //Length: 121
	}

	public BSPTree2DNode() { }

	public void AddCoEdge(Edge edge) { }

	public List<Edge> get_coedges() { }

	public PlaneEx get_plane() { }

	private void GetNegativePartitions(Edge edge, Partitions outPartitions) { }

	public void GetPartitions(Edge edge, Partitions outPartitions) { }

	private void GetPositivePartitions(Edge edge, Partitions outPartitions) { }

	private void HandleCoEdge(Edge edge, Partitions outPartitions) { }

	public EIntersection HasIntersection(Edge edge) { }

	public bool IsInside(Vector3 pos) { }

	public void set_plane(PlaneEx value) { }

}

