namespace Models.Models.Bollard;

public class BollardModel
{
	private readonly IPrimitiveData<KinematicObjectMovementStateDescription> _state; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _cooldownTs; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LocationBollardDescription <Description>k__BackingField; //Field offset: 0x20

	public long CooldownTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public LocationBollardDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectMovementStateDescription State
	{
		 get { } //Length: 181
	}

	public BollardModel(BollardData data, LocationBollardDescription description) { }

	public long get_CooldownTs() { }

	[CompilerGenerated]
	public LocationBollardDescription get_Description() { }

	public KinematicObjectMovementStateDescription get_State() { }

	public void set_CooldownTs(long value) { }

}

