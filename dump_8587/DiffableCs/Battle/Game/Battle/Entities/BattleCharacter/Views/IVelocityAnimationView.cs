namespace Game.Battle.Entities.BattleCharacter.Views;

public interface IVelocityAnimationView
{

	public float VelocityChangeAcceleration
	{
		 get { } //Length: 0
	}

	public float VelocityChangeSpeed
	{
		 get { } //Length: 0
	}

	public float VelocitySmoothTime
	{
		 get { } //Length: 0
	}

	public void ApplyVelocity(float speed, float vx, float vy) { }

	public float get_VelocityChangeAcceleration() { }

	public float get_VelocityChangeSpeed() { }

	public float get_VelocitySmoothTime() { }

}

