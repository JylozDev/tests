namespace Models.Messages.Vehicle;

public class CheatSetVehicleDrownedMessage : Message
{
	private readonly BattleEntityIdData _vehicleEntityId; //Field offset: 0x20
	private readonly IPrimitiveData<Boolean> _drownedState; //Field offset: 0x28

	public bool DrownedState
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public int VehicleEntityId
	{
		 get { } //Length: 60
	}

	public CheatSetVehicleDrownedMessage(int vehicleEntityId, bool drownedState) { }

	public CheatSetVehicleDrownedMessage() { }

	public bool get_DrownedState() { }

	public virtual string get_Type() { }

	public int get_VehicleEntityId() { }

}

