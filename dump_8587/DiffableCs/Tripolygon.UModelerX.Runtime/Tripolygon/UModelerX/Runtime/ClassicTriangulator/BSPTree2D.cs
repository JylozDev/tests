namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator;

public class BSPTree2D
{
	private BSPTree2DNode root_; //Field offset: 0x10
	private PlaneEx plane_; //Field offset: 0x18

	public BSPTree2D() { }

	public void Build(List<Vector2> points, PlaneEx plane) { }

	private BSPTree2DNode Build(List<Edge> edges) { }

	public Partitions GetPartitions(Edge edge) { }

	public EIntersection HasIntersection(Edge edge) { }

	public bool IsInside(Edge edge) { }

	public bool IsInside(Vector3 pos) { }

	public static ESplitResult SplitEdge(PlaneEx plane, Edge edge, List<Edge> correspoinding_edges_to_this_line, out Edge outPositive, out Edge outNegative) { }

}

