namespace Models.Models.LocationEventDataModel;

public interface IRobberLocationEventModels
{

	public IPrimitiveModel<LocationEventCargoSpawnPointDescription> CargoModel
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Int32> ContainerEntity
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<LocationEventDescription> EventModel
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Int64> StartTsModel
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<LocationEventCargoSpawnPointDescription> get_CargoModel() { }

	public IPrimitiveModel<Int32> get_ContainerEntity() { }

	public IPrimitiveModel<LocationEventDescription> get_EventModel() { }

	public IPrimitiveModel<Int64> get_StartTsModel() { }

	public bool IsActiveEventContainer(int entityId, long nowTs) { }

}

