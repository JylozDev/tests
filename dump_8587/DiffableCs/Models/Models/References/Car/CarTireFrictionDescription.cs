namespace Models.References.Car;

[BinarySerializable]
public class CarTireFrictionDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Curve <FwLongFrictionCurve>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Curve <FwLatFrictionCurve>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <FwFrictionStiffness>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <FwBlockFrictionStiffness>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly Curve <BwLongFrictionCurve>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Curve <BwLatFrictionCurve>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <BwFrictionStiffness>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly float <BwBlockFrictionStiffness>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly float <MaxSlipRatio>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly float <SlipRatioSlippingThreshold>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly float <FrictionForceApplyOffsetYAlongLinkDirection>k__BackingField; //Field offset: 0x58

	public float BwBlockFrictionStiffness
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float BwFrictionStiffness
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Curve BwLatFrictionCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Curve BwLongFrictionCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float FrictionForceApplyOffsetYAlongLinkDirection
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float FwBlockFrictionStiffness
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float FwFrictionStiffness
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Curve FwLatFrictionCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Curve FwLongFrictionCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float MaxSlipRatio
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SlipRatioSlippingThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CarTireFrictionDescription(string id, int index, float fwFrictionStiffness, float bwFrictionStiffness, Curve fwLongFrictionCurve, Curve bwLongFrictionCurve, Curve fwLatFrictionCurve, Curve bwLatFrictionCurve, float frictionForceApplyOffsetYAlongLinkDirection, float maxSlipRatio, float slipRatioSlippingThreshold, float fwBlockFrictionStiffness, float bwBlockFrictionStiffness) { }

	[CompilerGenerated]
	public float get_BwBlockFrictionStiffness() { }

	[CompilerGenerated]
	public float get_BwFrictionStiffness() { }

	[CompilerGenerated]
	public Curve get_BwLatFrictionCurve() { }

	[CompilerGenerated]
	public Curve get_BwLongFrictionCurve() { }

	[CompilerGenerated]
	public float get_FrictionForceApplyOffsetYAlongLinkDirection() { }

	[CompilerGenerated]
	public float get_FwBlockFrictionStiffness() { }

	[CompilerGenerated]
	public float get_FwFrictionStiffness() { }

	[CompilerGenerated]
	public Curve get_FwLatFrictionCurve() { }

	[CompilerGenerated]
	public Curve get_FwLongFrictionCurve() { }

	[CompilerGenerated]
	public float get_MaxSlipRatio() { }

	[CompilerGenerated]
	public float get_SlipRatioSlippingThreshold() { }

}

