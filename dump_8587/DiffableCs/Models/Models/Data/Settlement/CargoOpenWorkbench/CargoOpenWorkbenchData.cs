namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotPublicData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal CargoOpenWorkbenchSlotPublicData <.ctor>b__0_0(CargoOpenWorkbenchSlotDescription description) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public CargoOpenWorkbenchDatabaseData cargoOpenWorkbenchDatabaseData; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal CargoOpenWorkbenchSlotPublicData <.ctor>b__0(CargoOpenWorkbenchSlotDescription description) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<CargoOpenWorkbenchDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotPublicData> <Slots>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CargoOpenWorkbenchUpgradesData <UpgradesData>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<CargoOpenWorkbenchDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotPublicData> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchUpgradesData UpgradesData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchData() { }

	public CargoOpenWorkbenchData(CargoOpenWorkbenchDatabaseData cargoOpenWorkbenchDatabaseData) { }

	[CompilerGenerated]
	public IPrimitiveData<CargoOpenWorkbenchDescription> get_Description() { }

	[CompilerGenerated]
	public ReferenceMapData<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotPublicData> get_Slots() { }

	[CompilerGenerated]
	public CargoOpenWorkbenchUpgradesData get_UpgradesData() { }

}

