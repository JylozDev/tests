namespace IK;

[IsReadOnly]
internal struct TransformBuffer
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly ModifiedSpace <ModifiedSpace>k__BackingField; //Field offset: 0x1C

	public ModifiedSpace ModifiedSpace
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 18
		[CompilerGenerated]
		 set { } //Length: 9314
	}

	[CompilerGenerated]
	public ModifiedSpace get_ModifiedSpace() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public void set_ModifiedSpace(ModifiedSpace value) { }

	[CompilerGenerated]
	public void set_Orientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

}

