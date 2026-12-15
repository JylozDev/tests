namespace Game.Global.Character;

public class LerpPositionModel : IPositionModel
{
	private const float MoveSpeed = 3; //Field offset: 0x0
	private const float MaxSpeed = 50; //Field offset: 0x0
	private Vector3 _pos; //Field offset: 0x10

	public override float X
	{
		 get { } //Length: 6
	}

	public override float Y
	{
		 get { } //Length: 6
	}

	public override float Z
	{
		 get { } //Length: 6
	}

	public LerpPositionModel() { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

	public void SetPosition(Vector3 pos) { }

	public void SetPositionLerp(Vector3 newPos) { }

}

