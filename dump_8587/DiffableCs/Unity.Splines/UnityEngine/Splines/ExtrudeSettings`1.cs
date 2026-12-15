namespace UnityEngine.Splines;

public struct ExtrudeSettings
{
	private const int k_SegmentsMin = 2; //Field offset: 0x0
	private const int k_SegmentsMax = 4096; //Field offset: 0x0
	private const float k_RadiusMin = 1E-05; //Field offset: 0x0
	private const float k_RadiusMax = 10000; //Field offset: 0x0
	[SerializeField]
	private T m_Shape; //Field offset: 0x0
	[SerializeField]
	private bool m_CapEnds; //Field offset: 0x0
	[SerializeField]
	private bool m_FlipNormals; //Field offset: 0x0
	[SerializeField]
	private int m_SegmentCount; //Field offset: 0x0
	[SerializeField]
	private float m_Radius; //Field offset: 0x0
	[SerializeField]
	private Vector2 m_Range; //Field offset: 0x0

	public bool CapEnds
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool FlipNormals
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public float Radius
	{
		 get { } //Length: 6
		 set { } //Length: 71
	}

	public float2 Range
	{
		 get { } //Length: 25
		 set { } //Length: 169
	}

	public int SegmentCount
	{
		 get { } //Length: 4
		 set { } //Length: 26
	}

	public T Shape
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	internal int sides
	{
		internal get { } //Length: 364
	}

	internal bool wrapped
	{
		internal get { } //Length: 267
	}

	public ExtrudeSettings`1(int segments, bool capped, float2 range, float radius, T shape) { }

	public ExtrudeSettings`1(T shape) { }

	internal bool DoCapEnds(K spline) { }

	internal bool DoCloseSpline(K spline) { }

	public bool get_CapEnds() { }

	public bool get_FlipNormals() { }

	public float get_Radius() { }

	public float2 get_Range() { }

	public int get_SegmentCount() { }

	public T get_Shape() { }

	internal int get_sides() { }

	internal bool get_wrapped() { }

	public void set_CapEnds(bool value) { }

	public void set_FlipNormals(bool value) { }

	public void set_Radius(float value) { }

	public void set_Range(float2 value) { }

	public void set_SegmentCount(int value) { }

	public void set_Shape(T value) { }

}

