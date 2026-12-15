namespace Models.Messages;

public class CheatSpawnCarMessage : CheatSpawnVehicleMessage
{
	private readonly IPrimitiveData<CarDescription> _description; //Field offset: 0x58
	private readonly CarUpgradesSlotsData _upgradesSlots; //Field offset: 0x60

	public CarDescription Description
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CarUpgradesInfo UpgradesInfo
	{
		 get { } //Length: 11
	}

	public CheatSpawnCarMessage(CarDescription description, in Vector3 position, in Quaternion orientation, CarUpgradesInfo upgradesInfo) { }

	public CheatSpawnCarMessage() { }

	private void AddData() { }

	public CarDescription get_Description() { }

	public virtual string get_Type() { }

	public CarUpgradesInfo get_UpgradesInfo() { }

}

