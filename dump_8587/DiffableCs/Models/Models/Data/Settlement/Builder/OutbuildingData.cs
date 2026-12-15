namespace Models.Data.Settlement.Builder;

public class OutbuildingData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> <>9__1_0; //Field offset: 0x8
		public static Func<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> <>9__1_1; //Field offset: 0x10
		public static Func<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicData> <>9__1_2; //Field offset: 0x18
		public static Func<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> <>9__1_3; //Field offset: 0x20
		public static Func<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> <>9__1_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal CargoOpenWorkbenchData <BuildClient>b__1_0(PlotBuildingCargoWorkbenchSlotDescription _) { }

		internal CargoExchangeWorkbenchData <BuildClient>b__1_1(PlotBuildingCargoWorkbenchSlotDescription _) { }

		internal CryptoWorkbenchPublicData <BuildClient>b__1_2(PlotBuildingCryptoWorkbenchSlotDescription _) { }

		internal CargoProductionWorkbenchData <BuildClient>b__1_3(CargoProductionWorkbenchSlotDescription _) { }

		internal CargoChargeWorkbenchData <BuildClient>b__1_4(PlotBuildingCargoChargeWorkbenchSlotDescription _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public DatabaseOutbuildingData databaseData; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal CargoOpenWorkbenchData <BuildServer>b__0(PlotBuildingCargoWorkbenchSlotDescription description) { }

		internal CargoExchangeWorkbenchData <BuildServer>b__1(PlotBuildingCargoWorkbenchSlotDescription description) { }

		internal CryptoWorkbenchPublicData <BuildServer>b__2(PlotBuildingCryptoWorkbenchSlotDescription description) { }

		internal PlotCarData <BuildServer>b__3(PlotCarSlotDescription description) { }

		internal PlotHelicopterData <BuildServer>b__4(PlotHelicopterSlotDescription description) { }

		internal StorageBoxData <BuildServer>b__5(StorageSlotDescription description) { }

		internal ShelvingData <BuildServer>b__6(ShelvingSlotDescription description) { }

		internal BuilderDoorData <BuildServer>b__7(OutbuildingDoorSlotDescription doorSlotDescription) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public DatabaseOutbuildingData databaseData; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal PlotCarData <BuildClient>b__5(PlotCarSlotDescription description) { }

		internal PlotHelicopterData <BuildClient>b__6(PlotHelicopterSlotDescription description) { }

		internal StorageBoxData <BuildClient>b__7(StorageSlotDescription description) { }

		internal ShelvingData <BuildClient>b__8(ShelvingSlotDescription description) { }

		internal BuilderDoorData <BuildClient>b__9(OutbuildingDoorSlotDescription doorSlotDescription) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<CollectionTableDescription> <CollectionTableSlot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CollectionTableData <CollectionTable>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<PlotCarSlotDescription, PlotCarData> <CarSlots>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<PlotHelicopterSlotDescription, PlotHelicopterData> <HelicopterSlots>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ReferenceMapData<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> <StorageSlots>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ReferenceMapData<StorageSlotDescription, StorageBoxData> <Storages>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ReferenceMapData<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> <ShelvingSlots>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ReferenceMapData<ShelvingSlotDescription, ShelvingData> <Shelvings>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReferenceMapData<OutbuildingDoorSlotDescription, BuilderDoorData> <Doors>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsBlockingColliderActive>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly TimestampData <RaidLockTs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly BoolData <IsRaided>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> <FirstAidSlots>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> <CargoOpenWorkbenches>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> <CargoExchangeWorkbenches>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicData> <CryptoWorkbenches>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> <CargoProductionWorkbenches>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> <CargoChargeWorkbenches>k__BackingField; //Field offset: 0xA8

	public DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> CargoChargeWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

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

	public DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> CargoProductionWorkbenches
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

	public DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicData> CryptoWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<OutbuildingDoorSlotDescription, BuilderDoorData> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> FirstAidSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<PlotHelicopterSlotDescription, PlotHelicopterData> HelicopterSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsBlockingColliderActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BoolData IsRaided
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimestampData RaidLockTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	private OutbuildingData(IPrimitiveData<CollectionTableDescription> collectionTableSlot, CollectionTableData collectionTable, ReferenceMapData<PlotCarSlotDescription, PlotCarData> carSlots, ReferenceMapData<PlotHelicopterSlotDescription, PlotHelicopterData> helicopterSlots, ReferenceMapData<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> storageSlots, ReferenceMapData<StorageSlotDescription, StorageBoxData> storages, ReferenceMapData<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> shelvingSlots, ReferenceMapData<ShelvingSlotDescription, ShelvingData> shelvings, ReferenceMapData<OutbuildingDoorSlotDescription, BuilderDoorData> doors, TimestampData raidLockTs, BoolData isRaided, ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> firstAidSlots, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> cargoOpenWorkbenches, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> cargoExchangeWorkbenches, DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicData> cryptoWorkbenches, DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> cargoProductionWorkbenches, DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> cargoChargeWorkbenches) { }

	public static OutbuildingData BuildClient() { }

	public static OutbuildingData BuildServer(DatabaseOutbuildingData databaseData) { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> get_CargoChargeWorkbenches() { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> get_CargoExchangeWorkbenches() { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> get_CargoOpenWorkbenches() { }

	[CompilerGenerated]
	public DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> get_CargoProductionWorkbenches() { }

	[CompilerGenerated]
	public ReferenceMapData<PlotCarSlotDescription, PlotCarData> get_CarSlots() { }

	[CompilerGenerated]
	public CollectionTableData get_CollectionTable() { }

	[CompilerGenerated]
	public IPrimitiveData<CollectionTableDescription> get_CollectionTableSlot() { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicData> get_CryptoWorkbenches() { }

	[CompilerGenerated]
	public ReferenceMapData<OutbuildingDoorSlotDescription, BuilderDoorData> get_Doors() { }

	[CompilerGenerated]
	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> get_FirstAidSlots() { }

	[CompilerGenerated]
	public ReferenceMapData<PlotHelicopterSlotDescription, PlotHelicopterData> get_HelicopterSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsBlockingColliderActive() { }

	[CompilerGenerated]
	public BoolData get_IsRaided() { }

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

}

