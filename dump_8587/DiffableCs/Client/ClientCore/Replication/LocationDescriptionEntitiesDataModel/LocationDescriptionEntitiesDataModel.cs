namespace ClientCore.Replication.LocationDescriptionEntitiesDataModel;

public class LocationDescriptionEntitiesDataModel : ILocationDescriptionEntitiesDataModel
{
	private readonly Dictionary<Int32, IDataModel> _entities; //Field offset: 0x10

	public override IReadOnlyDictionary<Int32, IDataModel> DataModels
	{
		 get { } //Length: 5
	}

	public LocationDescriptionEntitiesDataModel(LocationDescription locationDescription, BattleModeDescription battleModeDescription, IReadBinarySerializer fromSerializer, IReadBinarySerializer updateSerializer, IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream) { }

	public override IReadOnlyDictionary<Int32, IDataModel> get_DataModels() { }

	public override bool TryGet(int entityId, out IDataModel dataModel) { }

}

