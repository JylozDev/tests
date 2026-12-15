namespace Models.Messages;

public class CheatSpawnHelicopterMessage : CheatSpawnVehicleMessage
{
	private readonly IPrimitiveData<HelicopterDescription> _description; //Field offset: 0x58

	public HelicopterDescription Description
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSpawnHelicopterMessage(HelicopterDescription description, in Vector3 position, in Quaternion orientation) { }

	public CheatSpawnHelicopterMessage() { }

	private void AddData() { }

	public HelicopterDescription get_Description() { }

	public virtual string get_Type() { }

}

