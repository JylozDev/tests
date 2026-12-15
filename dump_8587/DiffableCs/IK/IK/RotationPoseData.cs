namespace IK;

public struct RotationPoseData
{
	[SerializeField]
	public Quaternion Rotation; //Field offset: 0x0
	[Range(0, 1)]
	[SerializeField]
	public float Weight; //Field offset: 0x10

}

