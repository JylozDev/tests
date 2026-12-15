namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchUpgradesData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> <>9__0_0; //Field offset: 0x8
		public static Func<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CargoOpenWorkbenchSpeedupUpgradeDescription>> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> <.ctor>b__0_0(CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription _) { }

		internal IPrimitiveData<CargoOpenWorkbenchSpeedupUpgradeDescription> <.ctor>b__0_1(CargoOpenWorkbenchSpeedupUpgradeSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly ReferenceMapData<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> <AdditionalCargoSlots>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CargoOpenWorkbenchSpeedupUpgradeDescription>> <SpeedupSlots>k__BackingField; //Field offset: 0x28

	public ReferenceMapData<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> AdditionalCargoSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CargoOpenWorkbenchSpeedupUpgradeDescription>> SpeedupSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchUpgradesData() { }

	[CompilerGenerated]
	public ReferenceMapData<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> get_AdditionalCargoSlots() { }

	[CompilerGenerated]
	public ReferenceMapData<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CargoOpenWorkbenchSpeedupUpgradeDescription>> get_SpeedupSlots() { }

}

