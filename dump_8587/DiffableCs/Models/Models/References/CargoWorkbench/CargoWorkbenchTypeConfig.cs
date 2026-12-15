namespace Models.References.CargoWorkbench;

[BinarySerializable]
public class CargoWorkbenchTypeConfig
{
	[CompilerGenerated]
	private readonly Func<CargoWorkbenchTypeDescription> <CommonTypeFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<CargoWorkbenchTypeDescription> <LaboratoryTypeFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchTypeDescription> <GardenBedsTypeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchTypeDescription> <MethFreezerTypeFunc>k__BackingField; //Field offset: 0x28

	public CargoWorkbenchTypeDescription CommonType
	{
		 get { } //Length: 37
	}

	public Func<CargoWorkbenchTypeDescription> CommonTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchTypeDescription GardenBedsType
	{
		 get { } //Length: 37
	}

	public Func<CargoChargeWorkbenchTypeDescription> GardenBedsTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoWorkbenchTypeDescription LaboratoryType
	{
		 get { } //Length: 37
	}

	public Func<CargoWorkbenchTypeDescription> LaboratoryTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchTypeDescription MethFreezerType
	{
		 get { } //Length: 37
	}

	public Func<CargoChargeWorkbenchTypeDescription> MethFreezerTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoWorkbenchTypeConfig(Func<CargoWorkbenchTypeDescription> commonTypeFunc, Func<CargoWorkbenchTypeDescription> laboratoryTypeFunc, Func<CargoChargeWorkbenchTypeDescription> gardenBedsTypeFunc, Func<CargoChargeWorkbenchTypeDescription> methFreezerTypeFunc) { }

	public CargoWorkbenchTypeDescription get_CommonType() { }

	[CompilerGenerated]
	public Func<CargoWorkbenchTypeDescription> get_CommonTypeFunc() { }

	public CargoChargeWorkbenchTypeDescription get_GardenBedsType() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchTypeDescription> get_GardenBedsTypeFunc() { }

	public CargoWorkbenchTypeDescription get_LaboratoryType() { }

	[CompilerGenerated]
	public Func<CargoWorkbenchTypeDescription> get_LaboratoryTypeFunc() { }

	public CargoChargeWorkbenchTypeDescription get_MethFreezerType() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchTypeDescription> get_MethFreezerTypeFunc() { }

}

