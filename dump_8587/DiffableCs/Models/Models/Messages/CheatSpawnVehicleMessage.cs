namespace Models.Messages;

public abstract class CheatSpawnVehicleMessage : Message
{
	private readonly IPrimitiveData<Single> _positionX; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _positionY; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _positionZ; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _orientationX; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _orientationY; //Field offset: 0x40
	private readonly IPrimitiveData<Single> _orientationZ; //Field offset: 0x48
	private readonly IPrimitiveData<Single> _orientationW; //Field offset: 0x50

	public Quaternion Orientation
	{
		 get { } //Length: 244
	}

	public Vector3 Position
	{
		 get { } //Length: 188
	}

	protected CheatSpawnVehicleMessage(in Vector3 position, in Quaternion orientation) { }

	protected CheatSpawnVehicleMessage() { }

	public Quaternion get_Orientation() { }

	public Vector3 get_Position() { }

}

