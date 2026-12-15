namespace Models.Data.Bollard;

public class BollardData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<KinematicObjectMovementStateDescription> <State>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CooldownTs>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int64> CooldownTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<KinematicObjectMovementStateDescription> State
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BollardData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CooldownTs() { }

	[CompilerGenerated]
	public IPrimitiveData<KinematicObjectMovementStateDescription> get_State() { }

}

