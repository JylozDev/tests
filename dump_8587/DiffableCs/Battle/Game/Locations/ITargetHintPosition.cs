namespace Game.Locations;

public interface ITargetHintPosition
{

	public float MaxLenSqr
	{
		 get { } //Length: 0
	}

	public float get_MaxLenSqr() { }

	public Vector3 GetPosition() { }

}

