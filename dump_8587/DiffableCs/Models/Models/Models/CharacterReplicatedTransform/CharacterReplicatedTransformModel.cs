namespace Models.Models.CharacterReplicatedTransform;

public class CharacterReplicatedTransformModel
{
	private const float _eps = 1E-08; //Field offset: 0x0
	private readonly IPrimitiveData<Vector3> _position; //Field offset: 0x10
	private readonly IPrimitiveData<Single> _rx; //Field offset: 0x18
	private readonly IPrimitiveData<Single> _ry; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _rz; //Field offset: 0x28

	public Vector3 Position
	{
		 get { } //Length: 207
		 set { } //Length: 29
	}

	public float Rx
	{
		 get { } //Length: 70
	}

	public float Ry
	{
		 get { } //Length: 70
	}

	public float Rz
	{
		 get { } //Length: 70
	}

	public CharacterReplicatedTransformModel(IPrimitiveData<Vector3> position, IPrimitiveData<Single> rx, IPrimitiveData<Single> ry, IPrimitiveData<Single> rz) { }

	public Vector3 get_Position() { }

	public float get_Rx() { }

	public float get_Ry() { }

	public float get_Rz() { }

	public void set_Position(Vector3 value) { }

	public void SetRotation(float rx, float ry, float rz) { }

}

