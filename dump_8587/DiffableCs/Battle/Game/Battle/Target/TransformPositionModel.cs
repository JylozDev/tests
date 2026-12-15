namespace Game.Battle.Target;

public class TransformPositionModel : IPositionModel
{
	private readonly Transform _transform; //Field offset: 0x10

	public override float X
	{
		 get { } //Length: 40
	}

	public override float Y
	{
		 get { } //Length: 41
	}

	public override float Z
	{
		 get { } //Length: 41
	}

	public TransformPositionModel(Transform transform) { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

}

