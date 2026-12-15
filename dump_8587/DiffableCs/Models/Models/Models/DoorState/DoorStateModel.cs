namespace Models.Models.DoorState;

public class DoorStateModel
{
	private readonly IPrimitiveData<DoorStateDescription> _state; //Field offset: 0x10

	public DoorStateDescription Value
	{
		 get { } //Length: 70
		 set { } //Length: 194
	}

	public DoorStateModel(IPrimitiveData<DoorStateDescription> state) { }

	public DoorStateDescription get_Value() { }

	public bool IsClosed() { }

	public bool IsOpened() { }

	public void set_Value(DoorStateDescription value) { }

}

