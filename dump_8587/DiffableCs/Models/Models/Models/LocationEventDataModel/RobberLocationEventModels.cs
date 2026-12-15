namespace Models.Models.LocationEventDataModel;

public class RobberLocationEventModels : IRobberLocationEventModels
{
	[CompilerGenerated]
	private readonly IPrimitiveModel<LocationEventDescription> <EventModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <StartTsModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<LocationEventCargoSpawnPointDescription> <CargoModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <ContainerEntity>k__BackingField; //Field offset: 0x28

	public override IPrimitiveModel<LocationEventCargoSpawnPointDescription> CargoModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<Int32> ContainerEntity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<LocationEventDescription> EventModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<Int64> StartTsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RobberLocationEventModels(LocationEventData data) { }

	[CompilerGenerated]
	public override IPrimitiveModel<LocationEventCargoSpawnPointDescription> get_CargoModel() { }

	[CompilerGenerated]
	public override IPrimitiveModel<Int32> get_ContainerEntity() { }

	[CompilerGenerated]
	public override IPrimitiveModel<LocationEventDescription> get_EventModel() { }

	[CompilerGenerated]
	public override IPrimitiveModel<Int64> get_StartTsModel() { }

	public override bool IsActiveEventContainer(int entityId, long nowTs) { }

}

