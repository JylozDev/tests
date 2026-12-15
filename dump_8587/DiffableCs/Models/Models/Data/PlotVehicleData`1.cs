namespace Models.Data;

public abstract class PlotVehicleData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsVehicleSpawned>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveData<T> <Description>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsTrunkOpened>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsTrunkEmpty>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasFreeCargoSlot>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasCargo>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly BreachEntityData <TrunkBreachData>k__BackingField; //Field offset: 0x0

	public IPrimitiveData<T> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> HasCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> HasFreeCargoSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsTrunkEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsTrunkOpened
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsVehicleSpawned
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreachEntityData TrunkBreachData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected PlotVehicleData`1(DatabaseVehicleSlotData<T> data) { }

	[CompilerGenerated]
	public IPrimitiveData<T> get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasCargo() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasFreeCargoSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsTrunkEmpty() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsTrunkOpened() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsVehicleSpawned() { }

	[CompilerGenerated]
	public BreachEntityData get_TrunkBreachData() { }

}

