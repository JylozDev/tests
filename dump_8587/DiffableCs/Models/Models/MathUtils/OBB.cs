namespace Models.MathUtils;

[BinarySerializable]
[IsReadOnly]
public struct OBB
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <HalfSize>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly Quaternion <Rotation>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <AxisX>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <AxisY>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly Vector3 <AxisZ>k__BackingField; //Field offset: 0x40

	public Vector3 AxisX
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 AxisY
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 AxisZ
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 HalfSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 18
	}

	public Quaternion Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public OBB(Vector3 position, Vector3 halfSize, Quaternion rotation) { }

	public bool Contains(Vector3 point) { }

	[CompilerGenerated]
	public Vector3 get_AxisX() { }

	[CompilerGenerated]
	public Vector3 get_AxisY() { }

	[CompilerGenerated]
	public Vector3 get_AxisZ() { }

	[CompilerGenerated]
	public Vector3 get_HalfSize() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Quaternion get_Rotation() { }

}

