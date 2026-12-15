namespace Models.References.Inventory;

[BinarySerializable]
public class CumulativeCargoDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <MaxPointsAmount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CargoDescription> <CargoForConversionFunc>k__BackingField; //Field offset: 0x28

	public CargoDescription CargoForConversion
	{
		 get { } //Length: 37
	}

	public Func<CargoDescription> CargoForConversionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxPointsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CumulativeCargoDescription(string id, int index, int maxPointsAmount, Func<CargoDescription> cargoForConversionFunc) { }

	public CargoDescription get_CargoForConversion() { }

	[CompilerGenerated]
	public Func<CargoDescription> get_CargoForConversionFunc() { }

	[CompilerGenerated]
	public int get_MaxPointsAmount() { }

}

