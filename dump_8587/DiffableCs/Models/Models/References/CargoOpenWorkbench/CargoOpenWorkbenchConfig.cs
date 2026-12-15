namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchConfig
{
	[CompilerGenerated]
	private readonly int <BaseAvailableSlotsCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<CargoWorkbenchTypeDescription> <CommonTypeFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<CargoWorkbenchTypeDescription> <LaboratoryTypeFunc>k__BackingField; //Field offset: 0x20

	public int BaseAvailableSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public CargoWorkbenchTypeDescription CommonType
	{
		 get { } //Length: 37
	}

	public Func<CargoWorkbenchTypeDescription> CommonTypeFunc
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

	public CargoOpenWorkbenchConfig(int baseAvailableSlotsCount, Func<CargoWorkbenchTypeDescription> commonTypeFunc, Func<CargoWorkbenchTypeDescription> laboratoryTypeFunc) { }

	[CompilerGenerated]
	public int get_BaseAvailableSlotsCount() { }

	public CargoWorkbenchTypeDescription get_CommonType() { }

	[CompilerGenerated]
	public Func<CargoWorkbenchTypeDescription> get_CommonTypeFunc() { }

	public CargoWorkbenchTypeDescription get_LaboratoryType() { }

	[CompilerGenerated]
	public Func<CargoWorkbenchTypeDescription> get_LaboratoryTypeFunc() { }

}

