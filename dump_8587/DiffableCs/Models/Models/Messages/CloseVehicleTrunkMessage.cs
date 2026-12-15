namespace Models.Messages;

public class CloseVehicleTrunkMessage : Message
{
	private readonly BattleEntityIdData _entityId; //Field offset: 0x20

	public int EntityId
	{
		 get { } //Length: 60
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CloseVehicleTrunkMessage(int entityId) { }

	public CloseVehicleTrunkMessage() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

