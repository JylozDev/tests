namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public interface IMovementModel : IPositionModel
{

	public float Vx
	{
		 get { } //Length: 0
	}

	public float Vz
	{
		 get { } //Length: 0
	}

	public float get_Vx() { }

	public float get_Vz() { }

}

