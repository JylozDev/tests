namespace Game.Battle.Map;

public interface IMovableMapMarkerModel : IMapMarkerModel
{

	public bool IsRad
	{
		 get { } //Length: 0
	}

	public IRotationModel RotationModel
	{
		 get { } //Length: 0
	}

	public bool get_IsRad() { }

	public IRotationModel get_RotationModel() { }

}

