namespace Models.Data.Settlement.Builder;

public class DatabaseOutbuildingData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlotCarSlotDescription, DatabaseCarSlotData> <>9__0_0; //Field offset: 0x8
		public static Func<PlotHelicopterSlotDescription, DatabaseHelicopterSlotData> <>9__0_1; //Field offset: 0x10
		public static Func<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> <>9__0_2; //Field offset: 0x18
		public static Func<StorageSlotDescription, DatabaseStorageBoxData> <>9__0_3; //Field offset: 0x20
		public static Func<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> <>9__0_4; //Field offset: 0x28
		public static Func<ShelvingSlotDescription, DatabaseShelvingData> <>9__0_5; //Field offset: 0x30
		public static Func<OutbuildingDoorSlotDescription, DatabaseDoorData> <>9__0_6; //Field offset: 0x38
		public static Func<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> <>9__0_7; //Field offset: 0x40
		public static Func<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDatabaseData> <>9__0_8; //Field offset: 0x48
		public static Func<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> <>9__0_9; //Field offset: 0x50
		public static Func<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchDatabaseData> <>9__0_10; //Field offset: 0x58
		public static Func<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> <>9__0_11; //Field offset: 0x60
		public static Func<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> <>9__0_12; //Field offset: 0x68

		private static <>c() { }

		public <>c() { }

		internal DatabaseCarSlotData <.ctor>b__0_0(PlotCarSlotDescription _) { }

		internal DatabaseHelicopterSlotData <.ctor>b__0_1(PlotHelicopterSlotDescription _) { }

		internal CryptoWorkbenchDatabaseData <.ctor>b__0_10(PlotBuildingCryptoWorkbenchSlotDescription description) { }

		internal CargoProductionWorkbenchData <.ctor>b__0_11(CargoProductionWorkbenchSlotDescription _) { }

		internal CargoChargeWorkbenchData <.ctor>b__0_12(PlotBuildingCargoChargeWorkbenchSlotDescription description) { }

		internal IPrimitiveData<StorageDescription> <.ctor>b__0_2(StorageSlotDescription _) { }

		internal DatabaseStorageBoxData <.ctor>b__0_3(StorageSlotDescription _) { }

		internal IPrimitiveData<ShelvingDescription> <.ctor>b__0_4(ShelvingSlotDescription _) { }

		internal DatabaseShelvingData <.ctor>b__0_5(ShelvingSlotDescription _) { }

		internal DatabaseDoorData <.ctor>b__0_6(OutbuildingDoorSlotDescription _) { }

		internal IPrimitiveData<FirstAidCabinetDescription> <.ctor>b__0_7(FirstAidCabinetSlotDescription _) { }

		internal CargoOpenWorkbenchDatabaseData <.ctor>b__0_8(PlotBuildingCargoWorkbenchSlotDescription description) { }

		internal CargoExchangeWorkbenchData <.ctor>b__0_9(PlotBuildingCargoWorkbenchSlotDescription description) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<CollectionTableDescription> <CollectionTableSlot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CollectionTableData <CollectionTable>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<PlotCarSlotDescription, DatabaseCarSlotData> <CarSlots>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<PlotHelicopterSlotDescription, DatabaseHelicopterSlotData> <HelicopterSlots>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ReferenceMapData<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> <StorageSlots>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ReferenceMapData<StorageSlotDescription, DatabaseStorageBoxData> <Storages>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ReferenceMapData<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> <ShelvingSlots>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ReferenceMapData<ShelvingSlotDescription, DatabaseShelvingData> <Shelvings>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReferenceMapData<OutbuildingDoorSlotDescription, DatabaseDoorData> <Doors>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly DefenseBlockDatabaseData <DefenseBlock>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> <FirstAidSlots>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDatabaseData> <CargoOpenWorkbenches>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> <CargoExchangeWorkbenches>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchDatabaseData> <CryptoWorkbenches>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> <CargoProductionWorkbenches>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> <CargoChargeWorkbenches>k__BackingField; //Field offset: 0x98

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

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDatabaseData> CargoOpenWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> CargoProductionWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<PlotCarSlotDescription, DatabaseCarSlotData> CarSlots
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

	public DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchDatabaseData> CryptoWorkbenches
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DefenseBlockDatabaseData DefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<OutbuildingDoorSlotDescription, DatabaseDoorData> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> FirstAidSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<PlotHelicopterSlotDescription, DatabaseHelicopterSlotData> HelicopterSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<ShelvingSlotDescription, DatabaseShelvingData> Shelvings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> ShelvingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<StorageSlotDescription, DatabaseStorageBoxData> Storages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> StorageSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DatabaseOutbuildingData() { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> get_CargoChargeWorkbenches() { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> get_CargoExchangeWorkbenches() { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDatabaseData> get_CargoOpenWorkbenches() { }

	[CompilerGenerated]
	public DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> get_CargoProductionWorkbenches() { }

	[CompilerGenerated]
	public ReferenceMapData<PlotCarSlotDescription, DatabaseCarSlotData> get_CarSlots() { }

	[CompilerGenerated]
	public CollectionTableData get_CollectionTable() { }

	[CompilerGenerated]
	public IPrimitiveData<CollectionTableDescription> get_CollectionTableSlot() { }

	[CompilerGenerated]
	public DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchDatabaseData> get_CryptoWorkbenches() { }

	[CompilerGenerated]
	public DefenseBlockDatabaseData get_DefenseBlock() { }

	[CompilerGenerated]
	public ReferenceMapData<OutbuildingDoorSlotDescription, DatabaseDoorData> get_Doors() { }

	[CompilerGenerated]
	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData`1<FirstAidCabinetDescription>> get_FirstAidSlots() { }

	[CompilerGenerated]
	public ReferenceMapData<PlotHelicopterSlotDescription, DatabaseHelicopterSlotData> get_HelicopterSlots() { }

	[CompilerGenerated]
	public ReferenceMapData<ShelvingSlotDescription, DatabaseShelvingData> get_Shelvings() { }

	[CompilerGenerated]
	public ReferenceMapData<ShelvingSlotDescription, IPrimitiveData`1<ShelvingDescription>> get_ShelvingSlots() { }

	[CompilerGenerated]
	public ReferenceMapData<StorageSlotDescription, DatabaseStorageBoxData> get_Storages() { }

	[CompilerGenerated]
	public ReferenceMapData<StorageSlotDescription, IPrimitiveData`1<StorageDescription>> get_StorageSlots() { }

}

