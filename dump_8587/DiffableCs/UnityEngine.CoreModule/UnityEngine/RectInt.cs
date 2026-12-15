namespace UnityEngine;

[UsedByNativeCode]
public struct RectInt : IEquatable<RectInt>, IFormattable
{
	private static readonly RectInt kZero; //Field offset: 0x0
	private int m_XMin; //Field offset: 0x0
	private int m_YMin; //Field offset: 0x4
	private int m_Width; //Field offset: 0x8
	private int m_Height; //Field offset: 0xC

	public int height
	{
		[IsReadOnly]
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int width
	{
		[IsReadOnly]
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int x
	{
		[IsReadOnly]
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public int xMax
	{
		[IsReadOnly]
		 get { } //Length: 17
	}

	public int xMin
	{
		[IsReadOnly]
		 get { } //Length: 17
	}

	public int y
	{
		[IsReadOnly]
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int yMax
	{
		[IsReadOnly]
		 get { } //Length: 18
	}

	public int yMin
	{
		[IsReadOnly]
		 get { } //Length: 18
	}

	public static RectInt zero
	{
		 get { } //Length: 90
	}

	private static RectInt() { }

	public RectInt(int xMin, int yMin, int width, int height) { }

	[IsReadOnly]
	public override bool Equals(RectInt other) { }

	[IsReadOnly]
	public virtual bool Equals(object other) { }

	[IsReadOnly]
	public bool Equals(in RectInt other) { }

	[IsReadOnly]
	public int get_height() { }

	[IsReadOnly]
	public int get_width() { }

	[IsReadOnly]
	public int get_x() { }

	[IsReadOnly]
	public int get_xMax() { }

	[IsReadOnly]
	public int get_xMin() { }

	[IsReadOnly]
	public int get_y() { }

	[IsReadOnly]
	public int get_yMax() { }

	[IsReadOnly]
	public int get_yMin() { }

	public static RectInt get_zero() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	[IsReadOnly]
	public bool Overlaps(RectInt other) { }

	public void set_height(int value) { }

	public void set_width(int value) { }

	public void set_x(int value) { }

	public void set_y(int value) { }

	[IsReadOnly]
	public virtual string ToString() { }

	[IsReadOnly]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

