namespace IK;

public struct OffsetRotationData
{
	internal enum OffsetMode : int
	{
		TakeFromTargetTransform = 0,
		TakeFromAppliedTransform = 1,
		TakeFromRootTransform = 2,
	}

	[Range(0, 1)]
	[SerializeField]
	public float Weight; //Field offset: 0x0
	[SerializeField]
	public Quaternion RotationOffset; //Field offset: 0x4
	[SerializeField]
	public OffsetMode Mode; //Field offset: 0x14

}

