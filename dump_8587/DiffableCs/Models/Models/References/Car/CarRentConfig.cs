namespace Models.References.Car;

[BinarySerializable]
public class CarRentConfig
{
	[CompilerGenerated]
	private readonly Func<CarSlotDescription> <CarSlotForRentFunc>k__BackingField; //Field offset: 0x10

	public CarSlotDescription CarSlotForRent
	{
		 get { } //Length: 37
	}

	public Func<CarSlotDescription> CarSlotForRentFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarRentConfig(Func<CarSlotDescription> carSlotForRentFunc) { }

	public CarSlotDescription get_CarSlotForRent() { }

	[CompilerGenerated]
	public Func<CarSlotDescription> get_CarSlotForRentFunc() { }

}

