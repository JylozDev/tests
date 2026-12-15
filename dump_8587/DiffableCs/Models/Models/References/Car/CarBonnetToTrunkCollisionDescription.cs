namespace Models.References.Car;

[BinarySerializable]
public class CarBonnetToTrunkCollisionDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <CanTurnAnotherCarWheels>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <WheelsCanBeTurned>k__BackingField; //Field offset: 0x21

	public bool CanTurnAnotherCarWheels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool WheelsCanBeTurned
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarBonnetToTrunkCollisionDescription(string id, int index, bool canTurnAnotherCarWheels, bool wheelsCanBeTurned) { }

	[CompilerGenerated]
	public bool get_CanTurnAnotherCarWheels() { }

	[CompilerGenerated]
	public bool get_WheelsCanBeTurned() { }

}

