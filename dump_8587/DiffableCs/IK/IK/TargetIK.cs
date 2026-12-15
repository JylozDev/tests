namespace IK;

[Flags]
public enum TargetIK : int
{
	None = 0,
	LeftHand = 1,
	RightHand = 2,
	LeftWrist = 4,
	LeftFoot = 8,
	RightFoot = 16,
	Neck = 32,
	SpineAdaptation = 64,
	Armed = 128,
	LeftElbow = 256,
	RightWrist = 512,
	DroppedItemOverridePosition = 1024,
	HeadAdaptation = 2048,
	WeaponMagazine = 4096,
}

