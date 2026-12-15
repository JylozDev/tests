namespace Models.Data.Vehicle;

public class MapVehicleData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <X>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Z>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BattleEntityIdData <EntityId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<VehicleTypeDescription> <VehicleSpawnedType>k__BackingField; //Field offset: 0x38

	public BattleEntityIdData EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<VehicleTypeDescription> VehicleSpawnedType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> X
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Z
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MapVehicleData(LocationBoundsModel locationBoundsModel) { }

	[CompilerGenerated]
	public BattleEntityIdData get_EntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<VehicleTypeDescription> get_VehicleSpawnedType() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_X() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Z() { }

}

