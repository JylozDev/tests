namespace Models.Models.LookDirection;

public class LookDirectionModel
{
	private Vector3 _value; //Field offset: 0x10
	private float _yaw; //Field offset: 0x1C
	private float _pitch; //Field offset: 0x20

	public float Pitch
	{
		 get { } //Length: 6
	}

	public Vector3 Value
	{
		 get { } //Length: 19
	}

	public float Yaw
	{
		 get { } //Length: 6
	}

	public LookDirectionModel() { }

	public float get_Pitch() { }

	public Vector3 get_Value() { }

	public float get_Yaw() { }

	public void Set(in Vector3 value, float yaw, float pitch) { }

}

