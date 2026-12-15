namespace Models.Messages.Vehicle.Car;

public class SwapBetweenCarUpgradesMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _upgradeType; //Field offset: 0x28
	private readonly IPrimitiveData<Int32> _firstSlotIndex; //Field offset: 0x30
	private readonly IPrimitiveData<Int32> _secondSlotIndex; //Field offset: 0x38

	public int EntityId
	{
		 get { } //Length: 70
	}

	public int FirstSlotIndex
	{
		 get { } //Length: 70
	}

	public int SecondSlotIndex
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

	public SwapBetweenCarUpgradesMessage(int entityId, CarUpgradeType upgradeType, int firstSlotIndex, int secondSlotIndex) { }

	public SwapBetweenCarUpgradesMessage() { }

	public int get_EntityId() { }

	public int get_FirstSlotIndex() { }

	public int get_SecondSlotIndex() { }

	public virtual string get_Type() { }

	public CarUpgradeType get_UpgradeType() { }

}

