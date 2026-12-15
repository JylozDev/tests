namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
public struct PhysicsJoint : IEquatable<PhysicsJoint>
{
	internal enum JointType : int
	{
		DistanceJoint = 0,
		IgnoreJoint = 1,
		RelativeJoint = 2,
		SliderJoint = 3,
		HingeJoint = 4,
		FixedJoint = 5,
		WheelJoint = 6,
	}

	private readonly int index1; //Field offset: 0x0
	private readonly ushort world0; //Field offset: 0x4
	private readonly ushort generation; //Field offset: 0x6

	public override object callbackTarget
	{
		 get { } //Length: 55
	}

	public override bool isValid
	{
		 get { } //Length: 55
	}

	public override JointType jointType
	{
		 get { } //Length: 55
	}

	public virtual bool Equals(object obj) { }

	public override bool Equals(PhysicsJoint other) { }

	public override object get_callbackTarget() { }

	public override bool get_isValid() { }

	public override JointType get_jointType() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

