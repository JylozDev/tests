namespace UMX3rdParty.Clipper2Lib;

public struct RectD
{
	public double left; //Field offset: 0x0
	public double top; //Field offset: 0x8
	public double right; //Field offset: 0x10
	public double bottom; //Field offset: 0x18

	public double Height
	{
		[IsReadOnly]
		 get { } //Length: 11
		 set { } //Length: 11
	}

	public double Width
	{
		[IsReadOnly]
		 get { } //Length: 10
		 set { } //Length: 10
	}

	public RectD(double l, double t, double r, double b) { }

	public RectD(RectD rec) { }

	public RectD(bool isValid) { }

	[IsReadOnly]
	[NullableContext(1)]
	public PathD AsPath() { }

	[IsReadOnly]
	public bool Contains(PointD pt) { }

	[IsReadOnly]
	public bool Contains(RectD rec) { }

	[IsReadOnly]
	public double get_Height() { }

	[IsReadOnly]
	public double get_Width() { }

	[IsReadOnly]
	public bool Intersects(RectD rec) { }

	[IsReadOnly]
	public bool IsEmpty() { }

	[IsReadOnly]
	public PointD MidPoint() { }

	public void set_Height(double value) { }

	public void set_Width(double value) { }

}

