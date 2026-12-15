namespace Game.Battle.Entities.Car.CarSkidding.WheelSkidding;

public class CarWheelSkiddingModel
{
	[CompilerGenerated]
	private float <SlipRatio>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsSlipRatioSkidding>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <IsSlipAngleSkidding>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private bool <IsBurnoutSkidding>k__BackingField; //Field offset: 0x16
	[CompilerGenerated]
	private bool <IsSkidding>k__BackingField; //Field offset: 0x17
	[CompilerGenerated]
	private bool <IsDusting>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <VelocityLength>k__BackingField; //Field offset: 0x1C
	public IDisposableContent<SkidTrail> CurrentSkidTrail; //Field offset: 0x20
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"carWheelClientData", "vfx"})]
	public ValueTuple<CarWheelClientData, BurnoutSmokeVfx> CurrentBurnoutSmokeVfx; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"carWheelClientData", "vfx"})]
	public ValueTuple<CarWheelClientData, BurnoutSmokeVfx> CurrentDustSmokeVfx; //Field offset: 0x38
	public byte CurrentSkiddingSurfaceType; //Field offset: 0x48
	public byte CurrentDustingSurfaceType; //Field offset: 0x49
	public bool IsCurrentSkidding; //Field offset: 0x4A
	public bool IsCurrentDusting; //Field offset: 0x4B

	public bool IsBurnoutSkidding
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsDusting
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSkidding
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSlipAngleSkidding
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSlipRatioSkidding
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float SlipRatio
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float VelocityLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public CarWheelSkiddingModel() { }

	[CompilerGenerated]
	public bool get_IsBurnoutSkidding() { }

	[CompilerGenerated]
	public bool get_IsDusting() { }

	[CompilerGenerated]
	public bool get_IsSkidding() { }

	[CompilerGenerated]
	public bool get_IsSlipAngleSkidding() { }

	[CompilerGenerated]
	public bool get_IsSlipRatioSkidding() { }

	[CompilerGenerated]
	public float get_SlipRatio() { }

	[CompilerGenerated]
	public float get_VelocityLength() { }

	[CompilerGenerated]
	public void set_IsBurnoutSkidding(bool value) { }

	[CompilerGenerated]
	public void set_IsDusting(bool value) { }

	[CompilerGenerated]
	public void set_IsSkidding(bool value) { }

	[CompilerGenerated]
	public void set_IsSlipAngleSkidding(bool value) { }

	[CompilerGenerated]
	public void set_IsSlipRatioSkidding(bool value) { }

	[CompilerGenerated]
	public void set_SlipRatio(float value) { }

	[CompilerGenerated]
	public void set_VelocityLength(float value) { }

}

