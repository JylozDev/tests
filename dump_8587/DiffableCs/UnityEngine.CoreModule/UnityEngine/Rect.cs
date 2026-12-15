namespace UnityEngine;

[NativeClass("Rectf", "template<typename T> class RectT; typedef RectT<float> Rectf;")]
[NativeHeader("Runtime/Math/Rect.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct Rect : IEquatable<Rect>, IFormattable
{
	private static readonly Rect kZero; //Field offset: 0x0
	[NativeName("x")]
	private float m_XMin; //Field offset: 0x0
	[NativeName("y")]
	private float m_YMin; //Field offset: 0x4
	[NativeName("width")]
	private float m_Width; //Field offset: 0x8
	[NativeName("height")]
	private float m_Height; //Field offset: 0xC

	public Vector2 center
	{
		[IsReadOnly]
		 get { } //Length: 44
	}

	public float height
	{
		[IsReadOnly]
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Vector2 max
	{
		[IsReadOnly]
		 get { } //Length: 91
		 set { } //Length: 100
	}

	public Vector2 min
	{
		[IsReadOnly]
		 get { } //Length: 18
		 set { } //Length: 225
	}

	public Vector2 position
	{
		[IsReadOnly]
		 get { } //Length: 18
		 set { } //Length: 27
	}

	public Vector2 size
	{
		[IsReadOnly]
		 get { } //Length: 19
		 set { } //Length: 28
	}

	public float width
	{
		[IsReadOnly]
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float x
	{
		[IsReadOnly]
		 get { } //Length: 523
		 set { } //Length: 5
	}

	public float xMax
	{
		[IsReadOnly]
		 get { } //Length: 10
		 set { } //Length: 10
	}

	public float xMin
	{
		[IsReadOnly]
		 get { } //Length: 523
		 set { } //Length: 99
	}

	public float y
	{
		[IsReadOnly]
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float yMax
	{
		[IsReadOnly]
		 get { } //Length: 11
		 set { } //Length: 11
	}

	public float yMin
	{
		[IsReadOnly]
		 get { } //Length: 6
		 set { } //Length: 101
	}

	public static Rect zero
	{
		 get { } //Length: 90
	}

	private static Rect() { }

	public Rect(Rect source) { }

	public Rect(float x, float y, float width, float height) { }

	public Rect(Vector2 position, Vector2 size) { }

	[IsReadOnly]
	public bool Contains(Vector2 point) { }

	[IsReadOnly]
	public bool Contains(Vector3 point) { }

	[IsReadOnly]
	public bool Equals(in Rect other) { }

	[IsReadOnly]
	public override bool Equals(Rect other) { }

	[IsReadOnly]
	public virtual bool Equals(object other) { }

	[IsReadOnly]
	public Vector2 get_center() { }

	[IsReadOnly]
	public float get_height() { }

	[IsReadOnly]
	public Vector2 get_max() { }

	[IsReadOnly]
	public Vector2 get_min() { }

	[IsReadOnly]
	public Vector2 get_position() { }

	[IsReadOnly]
	public Vector2 get_size() { }

	[IsReadOnly]
	public float get_width() { }

	[IsReadOnly]
	public float get_x() { }

	[IsReadOnly]
	public float get_xMax() { }

	[IsReadOnly]
	public float get_xMin() { }

	[IsReadOnly]
	public float get_y() { }

	[IsReadOnly]
	public float get_yMax() { }

	[IsReadOnly]
	public float get_yMin() { }

	public static Rect get_zero() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Rect MinMaxRect(float xmin, float ymin, float xmax, float ymax) { }

	public static bool op_Equality(Rect lhs, Rect rhs) { }

	public static bool op_Inequality(Rect lhs, Rect rhs) { }

	private static Rect OrderMinMax(in Rect rect) { }

	[IsReadOnly]
	public bool Overlaps(Rect other) { }

	[IsReadOnly]
	public bool Overlaps(Rect other, bool allowInverse) { }

	[IsReadOnly]
	public bool Overlaps(in Rect other) { }

	public void set_height(float value) { }

	public void set_max(Vector2 value) { }

	public void set_min(Vector2 value) { }

	public void set_position(Vector2 value) { }

	public void set_size(Vector2 value) { }

	public void set_width(float value) { }

	public void set_x(float value) { }

	public void set_xMax(float value) { }

	public void set_xMin(float value) { }

	public void set_y(float value) { }

	public void set_yMax(float value) { }

	public void set_yMin(float value) { }

	[IsReadOnly]
	public virtual string ToString() { }

	[IsReadOnly]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

