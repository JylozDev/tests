namespace Models.Data;

public class KinematicObjectsControllerData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<KinematicObjectMovementStateDescription> <State>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <StateChangeOverTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <StateChangeCooldownOverTs>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<KinematicObjectMovementStateDescription> State
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> StateChangeCooldownOverTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> StateChangeOverTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectsControllerData(KinematicObjectsControllerDescription description) { }

	public KinematicObjectsControllerData(KinematicObjectsControllerDescription description, IPrimitiveData<KinematicObjectMovementStateDescription> state) { }

	[CompilerGenerated]
	public IPrimitiveData<KinematicObjectMovementStateDescription> get_State() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_StateChangeCooldownOverTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_StateChangeOverTs() { }

}

