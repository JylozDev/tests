namespace UMX3rdParty.Clipper2Lib;

public struct Rect64
{
	public long left; //Field offset: 0x0
	public long top; //Field offset: 0x8
	public long right; //Field offset: 0x10
	public long bottom; //Field offset: 0x18

	public long Height
	{
		[IsReadOnly]
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public long Width
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Rect64(long l, long t, long r, long b) { }

	public Rect64(bool isValid) { }

	public Rect64(Rect64 rec) { }

	[IsReadOnly]
	[NullableContext(1)]
	public Path64 AsPath() { }

	[IsReadOnly]
	public bool Contains(Point64 pt) { }

	[IsReadOnly]
	public bool Contains(Rect64 rec) { }

	[IsReadOnly]
	public long get_Height() { }

	[IsReadOnly]
	public long get_Width() { }

	[IsReadOnly]
	public bool Intersects(Rect64 rec) { }

	[IsReadOnly]
	public bool IsEmpty() { }

	[IsReadOnly]
	public bool IsValid() { }

	[IsReadOnly]
	public Point64 MidPoint() { }

	public void set_Height(long value) { }

	public void set_Width(long value) { }

}

