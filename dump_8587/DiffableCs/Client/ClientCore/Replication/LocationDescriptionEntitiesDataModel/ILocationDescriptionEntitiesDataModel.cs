namespace ClientCore.Replication.LocationDescriptionEntitiesDataModel;

public interface ILocationDescriptionEntitiesDataModel
{

	public IReadOnlyDictionary<Int32, IDataModel> DataModels
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<Int32, IDataModel> get_DataModels() { }

	public bool TryGet(int entityId, out IDataModel dataModel) { }

}

