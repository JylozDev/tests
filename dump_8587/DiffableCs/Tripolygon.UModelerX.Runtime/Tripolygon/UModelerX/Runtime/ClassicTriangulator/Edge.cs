namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator;

[DefaultMember("Item")]
public class Edge
{
	public Vector3 p0; //Field offset: 0x10
	public Vector3 p1; //Field offset: 0x1C

	public AABB aabb
	{
		 get { } //Length: 120
	}

	public Vector3 Item
	{
		 get { } //Length: 43
		 set { } //Length: 33
	}

	public float length
	{
		 get { } //Length: 227
	}

	public override Vector2 uv0
	{
		 get { } //Length: 68
		 set { } //Length: 3
	}

	public override Vector2 uv1
	{
		 get { } //Length: 68
		 set { } //Length: 3
	}

	public Edge(Edge edge) { }

	public Edge(Vector3 _p0, Vector3 _p1) { }

	public Edge() { }

	public EDistanceToEdgeDesc CalculateSquaredDistance(Vector3 pos, out float distance) { }

	public override Edge Clone() { }

	public bool Contains(Vector3 pos) { }

	public override bool ContainsUVs() { }

	public bool FindClosestPos(Vector3 pos, out Vector3 closest_pos, out bool between_edge) { }

	public Edge FindInterectedEdge(Edge e) { }

	public EdgeProjectionResult FindProjectedEdges(Vector3 projected_dir) { }

	public Vector3 Get(int idx) { }

	public AABB get_aabb() { }

	public Vector3 get_Item(int index) { }

	public float get_length() { }

	public override Vector2 get_uv0() { }

	public override Vector2 get_uv1() { }

	public Vector3 GetCenter() { }

	public Vector3 GetDir() { }

	public Vector2 GetUV(int index) { }

	public override Edge Invert() { }

	public bool IsConnected(Edge edge) { }

	public bool IsEquivalent(Edge rhs) { }

	public bool IsPoint() { }

	public bool IsSameDir(Edge e) { }

	public bool Raycast(Ray ray, out float t, float hit_width = 0,02) { }

	public bool RayHit(Vector3 origin, Vector3 dir, out float t, float hit_width = 0,02) { }

	public void set_Item(int index, Vector3 value) { }

	public override void set_uv0(Vector2 value) { }

	public override void set_uv1(Vector2 value) { }

	public List<Edge> SubtractEdge(Edge e) { }

	public void Swap(ref T value0, ref T value1) { }

}

