namespace Models.Models.LocationConquestObjectsModels;

[DefaultMember("Item")]
public class LocationConquestObjectsModels : ILocationConquestObjectsModels
{
	private readonly Dictionary<LocationDescription, LocationConquestObjectsModel> _models; //Field offset: 0x10

	public override LocationConquestObjectsModel Item
	{
		 get { } //Length: 83
	}

	public LocationConquestObjectsModels(ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> objectsData) { }

	public override LocationConquestObjectsModel get_Item(LocationDescription location) { }

}

