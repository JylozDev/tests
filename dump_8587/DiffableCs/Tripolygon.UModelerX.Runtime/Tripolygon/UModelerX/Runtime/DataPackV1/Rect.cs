namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct Rect
{
	[CompilerGenerated]
	private float <x>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private float <y>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private float <width>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private float <height>k__BackingField; //Field offset: 0xC

	[Key(3)]
	public float height
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[Key(2)]
	public float width
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[Key(0)]
	public float x
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 523
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[Key(1)]
	public float y
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[SerializationConstructor]
	public Rect(float x, float y, float width, float height) { }

	public Rect(Vector2 position, Vector2 size) { }

	public Rect(Rect source) { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_height() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_width() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_x() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_y() { }

	[CompilerGenerated]
	public void set_height(float value) { }

	[CompilerGenerated]
	public void set_width(float value) { }

	[CompilerGenerated]
	public void set_x(float value) { }

	[CompilerGenerated]
	public void set_y(float value) { }

}

