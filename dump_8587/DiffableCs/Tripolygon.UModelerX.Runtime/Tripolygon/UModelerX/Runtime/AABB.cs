namespace Tripolygon.UModelerX.Runtime;

public struct AABB
{
	[SerializeField]
	private Vector3 min; //Field offset: 0x0
	[SerializeField]
	private Vector3 max; //Field offset: 0xC
	[SerializeField]
	private bool collected; //Field offset: 0x18

	public bool Collected
	{
		 get { } //Length: 5
	}

	public Vector3 Max
	{
		 get { } //Length: 104
	}

	public Vector3 Min
	{
		 get { } //Length: 103
	}

	public float radius
	{
		 get { } //Length: 336
	}

	public AABB(Vector3 inMin, Vector3 inMax) { }

	public void Add(Vector3 v) { }

	public void Add(AABB aabb) { }

	public AABB Clone() { }

	public bool Contains(Vector3 point, float space = 0) { }

	public bool Contains(AABB aabb) { }

	public bool Contains2D(Vector3 point, float space = 0) { }

	public AABB Expand(Vector3 v) { }

	public bool get_Collected() { }

	public Vector3 get_Max() { }

	public Vector3 get_Min() { }

	public float get_radius() { }

	public Vector3 GetCenter() { }

	public List<Vector3> GetMajorPoints() { }

	public Vector3 GetSize() { }

	public bool IsIntersectBox(AABB aabb) { }

	public bool IsIntersectBox2D(AABB aabb) { }

	public bool Rayhit(Ray ray, out float t) { }

	public void Reset() { }

}

