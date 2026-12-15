namespace Models.Messages.Vehicle.Car;

public class UnsetCarUpgradeMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _upgradeType; //Field offset: 0x28
	private readonly IPrimitiveData<Int32> _slotIndex; //Field offset: 0x30

	public int EntityId
	{
		 get { } //Length: 70
	}

	public int SlotIndex
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CarUpgradeType UpgradeType
	{
		 get { } //Length: 70
	}

	public UnsetCarUpgradeMessage(int entityId, CarUpgradeType upgradeType, int slotIndex) { }

	public UnsetCarUpgradeMessage() { }

	public int get_EntityId() { }

	public int get_SlotIndex() { }

	public virtual string get_Type() { }

	public CarUpgradeType get_UpgradeType() { }

}

