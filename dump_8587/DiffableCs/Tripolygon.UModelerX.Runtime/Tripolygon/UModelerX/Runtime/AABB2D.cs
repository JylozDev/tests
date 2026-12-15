namespace Tripolygon.UModelerX.Runtime;

public struct AABB2D
{
	[SerializeField]
	private Vector2Long min; //Field offset: 0x0
	[SerializeField]
	private Vector2Long max; //Field offset: 0x10
	[SerializeField]
	private bool collected; //Field offset: 0x20

	public bool Collected
	{
		 get { } //Length: 5
	}

	public Vector2Long Max
	{
		 get { } //Length: 129
	}

	public Vector2Long Min
	{
		 get { } //Length: 128
	}

	public float radius
	{
		 get { } //Length: 270
	}

	public AABB2D(Vector2Long inMin, Vector2Long inMax) { }

	public void Add(Vector2Long v) { }

	public void Add(AABB2D AABB2D) { }

	public AABB2D Clone() { }

	public bool Contains(Vector2Long point, float space = 0) { }

	public bool Contains(AABB2D AABB2D) { }

	public AABB2D Expand(Vector2Long v) { }

	public bool get_Collected() { }

	public Vector2Long get_Max() { }

	public Vector2Long get_Min() { }

	public float get_radius() { }

	public Vector2Long GetCenter() { }

	public Vector2Long GetSize() { }

	public bool IsIntersectRect(AABB2D AABB2D) { }

	public void Reset() { }

}

