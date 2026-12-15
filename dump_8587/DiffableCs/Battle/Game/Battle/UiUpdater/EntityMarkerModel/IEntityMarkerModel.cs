namespace Game.Battle.UiUpdater.EntityMarkerModel;

public interface IEntityMarkerModel
{

	public bool IsVisible
	{
		 get { } //Length: 0
	}

	public IPositionModel Position
	{
		 get { } //Length: 0
	}

	public IRotationModel Rotation
	{
		 get { } //Length: 0
	}

	public bool get_IsVisible() { }

	public IPositionModel get_Position() { }

	public IRotationModel get_Rotation() { }

	public void UpdateTransform() { }

}

