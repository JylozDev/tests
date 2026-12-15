namespace Models.Data.Settlement.Vehicle;

public abstract class DatabaseVehicleSlotData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsVehicleSpawned>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveData<T> <Description>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly VehicleTrunkData <TrunkData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly BreachEntityData <TrunkBreachData>k__BackingField; //Field offset: 0x0

	public IPrimitiveData<T> Description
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

	public VehicleTrunkData TrunkData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected DatabaseVehicleSlotData`1(ReadOnlyEnum<T> enum) { }

	[CompilerGenerated]
	public IPrimitiveData<T> get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsVehicleSpawned() { }

	[CompilerGenerated]
	public BreachEntityData get_TrunkBreachData() { }

	[CompilerGenerated]
	public VehicleTrunkData get_TrunkData() { }

}

