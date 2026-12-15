namespace Game.Battle.Target;

public class BoxColliderPositionModel : IPositionModel
{
	private readonly BoxCollider _interactCenterCollider; //Field offset: 0x10

	public override float X
	{
		 get { } //Length: 39
	}

	public override float Y
	{
		 get { } //Length: 41
	}

	public override float Z
	{
		 get { } //Length: 41
	}

	public BoxColliderPositionModel(BoxCollider interactCenterCollider) { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

}

