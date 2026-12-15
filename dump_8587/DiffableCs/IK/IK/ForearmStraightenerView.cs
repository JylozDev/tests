namespace IK;

public class ForearmStraightenerView : ManualBehaviour
{
	[SerializeField]
	private Transform _elbow; //Field offset: 0x20
	[SerializeField]
	private Transform _ulna; //Field offset: 0x28
	[SerializeField]
	private Transform _wrist; //Field offset: 0x30
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <Weight>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <TwistDistribution>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private float <ArmTwistAngle>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private float <ArmTwistWeight>k__BackingField; //Field offset: 0x44

	public float ArmTwistAngle
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float ArmTwistWeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float TwistDistribution
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float Weight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public ForearmStraightenerView() { }

	[CompilerGenerated]
	public float get_ArmTwistAngle() { }

	[CompilerGenerated]
	public float get_ArmTwistWeight() { }

	[CompilerGenerated]
	public float get_TwistDistribution() { }

	[CompilerGenerated]
	public float get_Weight() { }

	public virtual void ManualUpdate() { }

	[CompilerGenerated]
	public void set_ArmTwistAngle(float value) { }

	[CompilerGenerated]
	public void set_ArmTwistWeight(float value) { }

	[CompilerGenerated]
	public void set_TwistDistribution(float value) { }

	[CompilerGenerated]
	public void set_Weight(float value) { }

}

