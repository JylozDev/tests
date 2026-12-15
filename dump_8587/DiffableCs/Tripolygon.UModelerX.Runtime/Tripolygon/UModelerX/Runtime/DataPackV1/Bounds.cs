namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct Bounds
{
	[CompilerGenerated]
	private Vector3 <center>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3 <extents>k__BackingField; //Field offset: 0xC

	[Key(0)]
	public Vector3 center
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 18
		[CompilerGenerated]
		 set { } //Length: 9314
	}

	[IgnoreMember]
	public Vector3 extents
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	[Key(1)]
	public Vector3 size
	{
		 get { } //Length: 55
		 set { } //Length: 56
	}

	[SerializationConstructor]
	public Bounds(Vector3 center, Vector3 size) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_center() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_extents() { }

	public Vector3 get_size() { }

	[CompilerGenerated]
	public void set_center(Vector3 value) { }

	[CompilerGenerated]
	public void set_extents(Vector3 value) { }

	public void set_size(Vector3 value) { }

}

