namespace Game.Locations.BuildingDifficulty;

public class LocationMapBuildingView
{
	[SerializeField]
	private int _id; //Field offset: 0x10
	[SerializeField]
	private MapBuildingView _view; //Field offset: 0x18

	public int Id
	{
		 get { } //Length: 95
	}

	public MapBuildingView View
	{
		 get { } //Length: 5
	}

	public LocationMapBuildingView(int id, MapBuildingView view) { }

	public int get_Id() { }

	public MapBuildingView get_View() { }

}

