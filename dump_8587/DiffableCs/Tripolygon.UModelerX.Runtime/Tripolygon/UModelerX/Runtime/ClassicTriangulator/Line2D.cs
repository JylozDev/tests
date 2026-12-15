namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator;

public class Line2D
{
	private Vector2 normal_; //Field offset: 0x10
	private float distance_; //Field offset: 0x18

	public float distance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Vector2 normal
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public Line2D(Edge2D edge) { }

	public Line2D(Vector2 v0, Vector2 v1) { }

	public float Distance(Vector2 pos) { }

	public float get_distance() { }

	public Vector2 get_normal() { }

	public bool Intersect(Line2D line, out Vector2 intersection) { }

	public bool IsEquivalent(Line2D line) { }

	public Vector2 MirrorPos(Vector2 pos) { }

	public HitResult Raycast(Ray ray) { }

	public HitResult RayHit(Vector2 origin, Vector2 direction) { }

	public void Set(ref Vector2 v0, ref Vector2 v1) { }

	public void set_distance(float value) { }

	public void set_normal(Vector2 value) { }

	public ESplitResult SplitEdge(PlaneEx plane, Edge edge, List<Edge> correspoinding_edges_to_this_line, out Edge outPositive, out Edge outNegative) { }

}

