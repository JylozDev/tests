namespace Models.Models.ReplicatedLookDirection;

public class ReplicatedLookDirectionModel
{
	private readonly IPrimitiveData<Vector3> _data; //Field offset: 0x10

	public Vector3 Value
	{
		 get { } //Length: 207
		 set { } //Length: 29
	}

	public ReplicatedLookDirectionModel(IPrimitiveData<Vector3> data) { }

	public Vector3 get_Value() { }

	public void set_Value(Vector3 value) { }

}

