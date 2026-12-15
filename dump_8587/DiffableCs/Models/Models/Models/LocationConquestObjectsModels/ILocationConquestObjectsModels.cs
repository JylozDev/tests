namespace Models.Models.LocationConquestObjectsModels;

[DefaultMember("Item")]
public interface ILocationConquestObjectsModels
{

	public LocationConquestObjectsModel Item
	{
		 get { } //Length: 0
	}

	public LocationConquestObjectsModel get_Item(LocationDescription location) { }

}

