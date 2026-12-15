namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchSlotPublicData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<CargoDescription> <Cargo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CumulativePoints>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <EndTs>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<CargoDescription> Cargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> CumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchSlotPublicData() { }

	public CargoOpenWorkbenchSlotPublicData(CargoOpenWorkbenchSlotDatabaseData slotDatabaseData) { }

	[CompilerGenerated]
	public IPrimitiveData<CargoDescription> get_Cargo() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CumulativePoints() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_EndTs() { }

}

