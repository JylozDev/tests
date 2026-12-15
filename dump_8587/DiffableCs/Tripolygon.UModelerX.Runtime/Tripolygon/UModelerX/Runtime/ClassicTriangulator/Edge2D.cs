namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator;

[DefaultMember("Item")]
public struct Edge2D
{
	public Vector2 p0; //Field offset: 0x0
	public Vector2 p1; //Field offset: 0x8

	public Vector3 Item
	{
		 get { } //Length: 56
		 set { } //Length: 49
	}

	public Edge2D(Vector2 _p0, Vector2 _p1) { }

	public bool Contains(Vector2 pos) { }

	public bool FindIntersection(Edge2D edge, out Vector2 out_intersection) { }

	public Vector3 get_Item(int index) { }

	public bool IsInside(Vector2 pos) { }

	public void set_Item(int index, Vector3 value) { }

	public float SquaredDistanceToPoint(Vector2 point) { }

}

