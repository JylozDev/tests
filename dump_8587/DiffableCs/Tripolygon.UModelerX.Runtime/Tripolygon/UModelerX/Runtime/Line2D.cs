namespace Tripolygon.UModelerX.Runtime;

public class Line2D
{
	private Vector2 lineV0; //Field offset: 0x10
	private Vector2 lineV1; //Field offset: 0x18
	private Vector2 direction; //Field offset: 0x20
	private Vector2 normal; //Field offset: 0x28
	private float distance; //Field offset: 0x30

	public float Distance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Vector2 LineV0
	{
		 get { } //Length: 19
	}

	public Vector2 LineV1
	{
		 get { } //Length: 19
	}

	public Vector2 Normal
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public Line2D(Vector2 v0, Vector2 v1) { }

	public float get_Distance() { }

	public Vector2 get_LineV0() { }

	public Vector2 get_LineV1() { }

	public Vector2 get_Normal() { }

	public float GetDistance(Vector2 pos) { }

	public bool Intersect(Line2D line, out Vector2 intersection) { }

	public bool Ray2DIntersect(Ray2D ray, out Vector2 intersection, out float intersectDistance, out float t) { }

	public bool Ray2DIntersectAllowReverseRay(Ray2D ray, out Vector2 intersection, out float intersectDistance, out float t) { }

	public bool Raycast(Ray ray, out Vector2 pos, out float t) { }

	public bool RayHit(Vector2 origin, Vector2 direction, out Vector2 pos, out float t) { }

	public void Set(ref Vector2 v0, ref Vector2 v1) { }

	public void set_Distance(float value) { }

	public void set_Normal(Vector2 value) { }

}

