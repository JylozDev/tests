namespace Models.References.Cop;

[BinarySerializable]
public class CopPresetDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<PoliceBadgeDescription> <PriceBadgeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <PriceAmount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<CopCustomizeDescription> <CustomizeFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CopEquipDescription <Equip>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<CarDescription> <CarFunc>k__BackingField; //Field offset: 0x40

	public CarDescription Car
	{
		 get { } //Length: 37
	}

	public Func<CarDescription> CarFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CopCustomizeDescription Customize
	{
		 get { } //Length: 37
	}

	public Func<CopCustomizeDescription> CustomizeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CopEquipDescription Equip
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasPrice
	{
		 get { } //Length: 49
	}

	public int PriceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PoliceBadgeDescription PriceBadge
	{
		 get { } //Length: 37
	}

	public Func<PoliceBadgeDescription> PriceBadgeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CopPresetDescription(string id, int index, Func<PoliceBadgeDescription> priceBadgeFunc, int priceAmount, Func<CopCustomizeDescription> customizeFunc, CopEquipDescription equip, Func<CarDescription> carFunc) { }

	public CarDescription get_Car() { }

	[CompilerGenerated]
	public Func<CarDescription> get_CarFunc() { }

	public CopCustomizeDescription get_Customize() { }

	[CompilerGenerated]
	public Func<CopCustomizeDescription> get_CustomizeFunc() { }

	[CompilerGenerated]
	public CopEquipDescription get_Equip() { }

	public bool get_HasPrice() { }

	[CompilerGenerated]
	public int get_PriceAmount() { }

	public PoliceBadgeDescription get_PriceBadge() { }

	[CompilerGenerated]
	public Func<PoliceBadgeDescription> get_PriceBadgeFunc() { }

}

