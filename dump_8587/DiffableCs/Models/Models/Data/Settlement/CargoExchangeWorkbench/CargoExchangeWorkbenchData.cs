namespace Models.Data.Settlement.CargoExchangeWorkbench;

public class CargoExchangeWorkbenchData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotData> <>9__0_0; //Field offset: 0x8
		public static Func<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CargoExchangeWorkbenchSpeedupUpgradeDescription>> <>9__0_1; //Field offset: 0x10
		public static Func<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData`1<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal CargoExchangeWorkbenchSlotData <.ctor>b__0_0(CargoExchangeWorkbenchSlotDescription _) { }

		internal IPrimitiveData<CargoExchangeWorkbenchSpeedupUpgradeDescription> <.ctor>b__0_1(CargoExchangeWorkbenchSpeedupUpgradeSlotDescription _) { }

		internal IPrimitiveData<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> <.ctor>b__0_2(CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<CargoExchangeWorkbenchDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotData> <Slots>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CargoExchangeWorkbenchSpeedupUpgradeDescription>> <SpeedupUpgradeSlots>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData`1<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> <AdditionalSlotUpgradeSlots>k__BackingField; //Field offset: 0x38

	public ReferenceMapData<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData`1<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlotUpgradeSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<CargoExchangeWorkbenchDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotData> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CargoExchangeWorkbenchSpeedupUpgradeDescription>> SpeedupUpgradeSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchData() { }

	public CargoExchangeWorkbenchData(CargoExchangeWorkbenchData data) { }

	[CompilerGenerated]
	public ReferenceMapData<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData`1<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> get_AdditionalSlotUpgradeSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<CargoExchangeWorkbenchDescription> get_Description() { }

	[CompilerGenerated]
	public ReferenceMapData<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotData> get_Slots() { }

	[CompilerGenerated]
	public ReferenceMapData<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CargoExchangeWorkbenchSpeedupUpgradeDescription>> get_SpeedupUpgradeSlots() { }

}

