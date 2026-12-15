namespace Models.References.CargoSeller;

[BinarySerializable]
public class CargoSellerDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CargoDescription> <CargoDescriptionFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Price>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsSelfSettlementLocked>k__BackingField; //Field offset: 0x2C

	public CargoDescription CargoDescription
	{
		 get { } //Length: 37
	}

	public Func<CargoDescription> CargoDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsSelfSettlementLocked
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Price
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CargoSellerDescription(string id, int index, Func<CargoDescription> cargoDescriptionFunc, int price, bool isSelfSettlementLocked) { }

	public CargoDescription get_CargoDescription() { }

	[CompilerGenerated]
	public Func<CargoDescription> get_CargoDescriptionFunc() { }

	[CompilerGenerated]
	public bool get_IsSelfSettlementLocked() { }

	[CompilerGenerated]
	public int get_Price() { }

}

