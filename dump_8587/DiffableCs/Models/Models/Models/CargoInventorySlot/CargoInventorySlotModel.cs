namespace Models.Models.CargoInventorySlot;

public class CargoInventorySlotModel
{
	private readonly CargoData _cargo; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoInventorySlotDescription <Description>k__BackingField; //Field offset: 0x18

	public CargoDescription Cargo
	{
		 get { } //Length: 79
	}

	public int CumulativePoints
	{
		 get { } //Length: 79
		 set { } //Length: 85
	}

	public CargoInventorySlotDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsEmpty
	{
		 get { } //Length: 92
	}

	public CargoInventorySlotModel(CargoInventorySlotDescription description, CargoData cargo) { }

	public ValueTuple<CargoDescription, Int32> Get() { }

	public CargoDescription get_Cargo() { }

	public int get_CumulativePoints() { }

	[CompilerGenerated]
	public CargoInventorySlotDescription get_Description() { }

	public bool get_IsEmpty() { }

	public void Set(CargoDescription cargo, int cumulativePoints) { }

	public void set_CumulativePoints(int value) { }

	public void Unset() { }

}

