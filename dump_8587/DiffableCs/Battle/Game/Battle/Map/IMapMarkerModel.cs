namespace Game.Battle.Map;

public interface IMapMarkerModel
{

	public MapMarkerType MarkerType
	{
		 get { } //Length: 0
	}

	public Vector3 Position
	{
		 get { } //Length: 0
	}

	public MapMarkerType get_MarkerType() { }

	public Vector3 get_Position() { }

}

