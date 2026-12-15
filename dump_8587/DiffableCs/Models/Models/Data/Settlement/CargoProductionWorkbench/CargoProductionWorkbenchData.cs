namespace Models.Data.Settlement.CargoProductionWorkbench;

public class CargoProductionWorkbenchData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CargoProductionWorkbenchResultCargoSlotDescription, IPrimitiveData`1<CargoDescription>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<CargoDescription> <.ctor>b__0_0(CargoProductionWorkbenchResultCargoSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<CargoProductionWorkbenchDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<CargoProductionWorkbenchRecipeDescription> <Recipe>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <EndTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ResultCountLeft>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchUpgradesData <Upgrades>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ReferenceMapData<CargoProductionWorkbenchResultCargoSlotDescription, IPrimitiveData`1<CargoDescription>> <ResultCargoSlots>k__BackingField; //Field offset: 0x48

	public IPrimitiveData<CargoProductionWorkbenchDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<CargoProductionWorkbenchRecipeDescription> Recipe
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CargoProductionWorkbenchResultCargoSlotDescription, IPrimitiveData`1<CargoDescription>> ResultCargoSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> ResultCountLeft
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchUpgradesData Upgrades
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchData() { }

	[CompilerGenerated]
	public IPrimitiveData<CargoProductionWorkbenchDescription> get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_EndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<CargoProductionWorkbenchRecipeDescription> get_Recipe() { }

	[CompilerGenerated]
	public ReferenceMapData<CargoProductionWorkbenchResultCargoSlotDescription, IPrimitiveData`1<CargoDescription>> get_ResultCargoSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ResultCountLeft() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchUpgradesData get_Upgrades() { }

}

