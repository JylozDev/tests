namespace Game.Battle.Map;

public interface IBuildingMapMarkerModel : IMapMarkerModel
{

	public MapBuildingDescription BuildingDescription
	{
		 get { } //Length: 0
	}

	public BuildingOwner BuildingOwner
	{
		 get { } //Length: 0
	}

	public BuildingProtector BuildingProtector
	{
		 get { } //Length: 0
	}

	public Vector3 PlayerOwnMarkerPosition
	{
		 get { } //Length: 0
	}

	public MapBuildingDescription get_BuildingDescription() { }

	public BuildingOwner get_BuildingOwner() { }

	public BuildingProtector get_BuildingProtector() { }

	public Vector3 get_PlayerOwnMarkerPosition() { }

}

