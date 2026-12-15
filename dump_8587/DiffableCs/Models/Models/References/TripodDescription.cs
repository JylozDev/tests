namespace Models.References;

[BinarySerializable]
[IsReadOnly]
public struct TripodDescription
{
	[CompilerGenerated]
	private readonly float <Height>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <ShoulderOffset>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly float <Hand>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <Distance>k__BackingField; //Field offset: 0x14

	public float Distance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Hand
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Height
	{
		[CompilerGenerated]
		 get { } //Length: 523
	}

	public Vector3 ShoulderOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public TripodDescription(float height, Vector3 shoulderOffset, float hand, float distance = 0) { }

	[CompilerGenerated]
	public float get_Distance() { }

	[CompilerGenerated]
	public float get_Hand() { }

	[CompilerGenerated]
	public float get_Height() { }

	[CompilerGenerated]
	public Vector3 get_ShoulderOffset() { }

	public Vector3 GetOffset(in Vector3 direction, bool isLeftShoulderView, out Vector3 handPosition) { }

	public Vector3 GetOffset(in Quaternion orientation, bool isLeftShoulderView, out Vector3 handPosition) { }

	public static TripodDescription Lerp(in TripodDescription from, in TripodDescription to, float t) { }

	public TripodDescription With(float distance) { }

}

