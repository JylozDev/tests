namespace Game.Global.Character;

public interface IRotationModel
{

	public float Pitch
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float Roll
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float Yaw
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float get_Pitch() { }

	public float get_Roll() { }

	public float get_Yaw() { }

	public void set_Pitch(float value) { }

	public void set_Roll(float value) { }

	public void set_Yaw(float value) { }

}

