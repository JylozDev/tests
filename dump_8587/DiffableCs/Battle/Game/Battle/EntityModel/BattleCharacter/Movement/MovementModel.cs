namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class MovementModel : IMovementModel, IPositionModel
{
	private readonly ITransformModel _transform; //Field offset: 0x10
	private readonly CharacterVelocityModel _velocity; //Field offset: 0x18

	public override float Vx
	{
		 get { } //Length: 28
	}

	public override float Vz
	{
		 get { } //Length: 28
	}

	public override float X
	{
		 get { } //Length: 70
	}

	public override float Y
	{
		 get { } //Length: 73
	}

	public override float Z
	{
		 get { } //Length: 73
	}

	public MovementModel(ITransformModel transform, CharacterVelocityModel velocity) { }

	public override float get_Vx() { }

	public override float get_Vz() { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

}

