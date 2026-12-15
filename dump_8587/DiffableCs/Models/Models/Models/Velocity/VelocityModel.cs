namespace Models.Models.Velocity;

public class VelocityModel
{
	private const float _movingEps = 1E-05; //Field offset: 0x0
	private readonly IPrimitiveData<Vector3> _data; //Field offset: 0x10

	public bool IsMoving
	{
		 get { } //Length: 237
	}

	public Vector3 Value
	{
		 get { } //Length: 207
	}

	public VelocityModel(IPrimitiveData<Vector3> data) { }

	public bool get_IsMoving() { }

	public Vector3 get_Value() { }

	public void Set(in Vector3 value, float eps) { }

}

