namespace Models.Data.Settlement.Builder;

public class MainBuildingData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> <>9__1_0; //Field offset: 0x8
		public static Func<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> <>9__1_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal CargoOpenWorkbenchData <BuildClient>b__1_0(PlotBuildingCargoWorkbenchSlotDescription _) { }

		internal CargoExchangeWorkbenchData <BuildClient>b__1_1(PlotBuildingCargoWorkbenchSlotDescription _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public DatabaseMainBuildingData data; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal CargoOpenWorkbenchData <BuildServer>b__0(PlotBuildingCargoWorkbenchSlotDescription description) { }

		internal CargoExchangeWorkbenchData <BuildServer>b__1(PlotBuildingCargoWorkbenchSlotDescription description) { }

		internal StorageBoxData <BuildServer>b__2(StorageSlotDescription description) { }

		internal ShelvingData <BuildServer>b__3(ShelvingSlotDescription description) { }

		internal PlotCarData <BuildServer>b__4(PlotCarSlotDescription description) { }

		internal BuilderDoorData <BuildServer>b__5(MainBuildingDoorSlotDescription doorSlotDescription) { }

		internal IPrimitiveData<Boolean> <BuildServer>b__6(MainBuildingWindowBlindsSlotDescription windowBlinds) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public DatabaseMainBuildingData databaseData; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal StorageBoxData <BuildClient>b__2(StorageSlotDescription description) { }

		internal ShelvingData <BuildClient>b__3(ShelvingSlotDescription description) { }

		internal PlotCarData <BuildClient>b__4(PlotCarSlotDescription description) { }

		internal BuilderDoorData <BuildClient>b__5(MainBuildingDoorSlotDescription doorSlotDescription) { }

		internal IPrimitiveData<Boolean> <BuildClient>b__6(MainBuildingWindowBlindsSlotDescription windowBlinds) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<CollectionTableDescription> <CollectionTableSlot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CollectionTableData <CollectionTable>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> <StorageSlots>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<StorageSlotDescription, StorageBoxData> <Storages>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ReferenceMapData<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> <ShelvingSlots>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ReferenceMapData<ShelvingSlotDescription, ShelvingData> <Shelvings>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ReferenceMapData<PlotCarSlotDescription, PlotCarData> <CarSlots>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ReferenceMapData<MainBuildingDoorSlotDescription, BuilderDoorData> <Doors>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReferenceMapData<MainBuildingWindowBlindsSlotDescription, IPrimitiveData`1<Boolean>> <WindowBlinds>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly DictionaryData<PlotContainerDescription, PlotContainerData> <PlotContainers>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly MoneyWorkbenchData <MoneyWorkbench>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsBlockingColliderActive>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TimestampData <RaidLockTs>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly BoolData <IsRaided>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> <FirstAidSlots>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> <CargoOpenWorkbenches>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> <CargoExchangeWorkbenches>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsLaunderingCableBroken>k__BackingField; //Field offset: 0xA8

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> CargoExchangeWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> CargoOpenWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<PlotCarSlotDescription, PlotCarData> CarSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionTableData CollectionTable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<CollectionTableDescription> CollectionTableSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<MainBuildingDoorSlotDescription, BuilderDoorData> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> FirstAidSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsBlockingColliderActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsLaunderingCableBroken
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BoolData IsRaided
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MoneyWorkbenchData MoneyWorkbench
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<PlotContainerDescription, PlotContainerData> PlotContainers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimestampData RaidLockTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<ShelvingSlotDescription, ShelvingData> Shelvings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> ShelvingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<StorageSlotDescription, StorageBoxData> Storages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> StorageSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<MainBuildingWindowBlindsSlotDescription, IPrimitiveData`1<Boolean>> WindowBlinds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private MainBuildingData(IPrimitiveData<CollectionTableDescription> collectionTableSlot, CollectionTableData collectionTable, ReferenceMapData<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> storageSlots, ReferenceMapData<StorageSlotDescription, StorageBoxData> storages, ReferenceMapData<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> shelvingSlots, ReferenceMapData<ShelvingSlotDescription, ShelvingData> shelvings, ReferenceMapData<PlotCarSlotDescription, PlotCarData> carSlots, ReferenceMapData<MainBuildingDoorSlotDescription, BuilderDoorData> doors, ReferenceMapData<MainBuildingWindowBlindsSlotDescription, IPrimitiveData`1<Boolean>> windowBlinds, DictionaryData<PlotContainerDescription, PlotContainerData> plotContainers, MoneyWorkbenchData moneyWorkbench, TimestampData raidLockTs, BoolData isRaided, ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> firstAidSlots, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> cargoOpenWorkbenches, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> cargoExchangeWorkbenches, IPrimitiveData<Boolean> isLaunderingCableBroken) { }

	public static MainBuildingData BuildClient() { }

	public static MainBuildingData BuildServer(DatabaseMainBuildingData data) { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> get_CargoExchangeWorkbenches() { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> get_CargoOpenWorkbenches() { }

	[CompilerGenerated]
	public ReferenceMapData<PlotCarSlotDescription, PlotCarData> get_CarSlots() { }

	[CompilerGenerated]
	public CollectionTableData get_CollectionTable() { }

	[CompilerGenerated]
	public IPrimitiveData<CollectionTableDescription> get_CollectionTableSlot() { }

	[CompilerGenerated]
	public ReferenceMapData<MainBuildingDoorSlotDescription, BuilderDoorData> get_Doors() { }

	[CompilerGenerated]
	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> get_FirstAidSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsBlockingColliderActive() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsLaunderingCableBroken() { }

	[CompilerGenerated]
	public BoolData get_IsRaided() { }

	[CompilerGenerated]
	public MoneyWorkbenchData get_MoneyWorkbench() { }

	[CompilerGenerated]
	public DictionaryData<PlotContainerDescription, PlotContainerData> get_PlotContainers() { }

	[CompilerGenerated]
	public TimestampData get_RaidLockTs() { }

	[CompilerGenerated]
	public ReferenceMapData<ShelvingSlotDescription, ShelvingData> get_Shelvings() { }

	[CompilerGenerated]
	public ReferenceMapData<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> get_ShelvingSlots() { }

	[CompilerGenerated]
	public ReferenceMapData<StorageSlotDescription, StorageBoxData> get_Storages() { }

	[CompilerGenerated]
	public ReferenceMapData<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> get_StorageSlots() { }

	[CompilerGenerated]
	public ReferenceMapData<MainBuildingWindowBlindsSlotDescription, IPrimitiveData`1<Boolean>> get_WindowBlinds() { }

}

