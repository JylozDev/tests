namespace Models.Models.MainBuildingModel;

public class MainBuildingModel : IMainBuildingModel
{
	[CompilerGenerated]
	private readonly DescriptionModel<LocationMainBuildingDescription> <DescriptionModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InitializeMainBuildingModel <InitializeModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DestroyMainBuildingModel <DestroyModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<CollectionTableDescription> <CollectionTableSlot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ICollectionTableModel <CollectionTableModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel`1<StorageDescription>> <StorageSlots>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> <Storages>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel`1<ShelvingDescription>> <ShelvingSlots>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> <Shelvings>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly PlotCarGarageModel <CarGarage>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IMoneyWorkbenchModel <MoneyWorkbench>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly List<PhysicsBodyId> <BlockingCollidersBodies>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly CollidersIdData <CollidersIdData>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly PlotBuildingKinematicEntitiesModel <BuildingKinematicEntitiesModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MainBuildingDoorSlotDescription, BuilderDoorModel> <Doors>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, WindowBlindsModel> <WindowBlinds>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotContainerDescription, PlotContainerModel> <PlotContainers>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneModel> <WaterZones>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <BlockingColliderFlagModel>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly DefenseBlockPublicModel <DefenseBlockPublicModel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel`1<FirstAidCabinetDescription>> <FirstAidCabinetSlots>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> <FirstAidCabinets>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly CargoWorkbenchesModel<CargoOpenWorkbenchModel> <CargoOpenWorkbenchesModel>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly CargoWorkbenchesModel<CargoExchangeWorkbenchModel> <CargoExchangeWorkbenchesModel>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly LaunderingCableModel <LaunderingCableModel>k__BackingField; //Field offset: 0xD0

	public override IPrimitiveModel<Boolean> BlockingColliderFlagModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override List<PhysicsBodyId> BlockingCollidersBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override PlotCarGarageModel CarGarage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ICollectionTableModel CollectionTableModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<CollectionTableDescription> CollectionTableSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CollidersIdData CollidersIdData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override DefenseBlockPublicModel DefenseBlockPublicModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override DescriptionModel<LocationMainBuildingDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override DestroyMainBuildingModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<MainBuildingDoorSlotDescription, BuilderDoorModel> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> FirstAidCabinets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel`1<FirstAidCabinetDescription>> FirstAidCabinetSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override InitializeMainBuildingModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override LaunderingCableModel LaunderingCableModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IMoneyWorkbenchModel MoneyWorkbench
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<PlotContainerDescription, PlotContainerModel> PlotContainers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> Shelvings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel`1<ShelvingDescription>> ShelvingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> Storages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel`1<StorageDescription>> StorageSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneModel> WaterZones
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, WindowBlindsModel> WindowBlinds
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MainBuildingModel(MainBuildingData data, PlotModel plotModel) { }

	[CompilerGenerated]
	public override IPrimitiveModel<Boolean> get_BlockingColliderFlagModel() { }

	[CompilerGenerated]
	public override List<PhysicsBodyId> get_BlockingCollidersBodies() { }

	[CompilerGenerated]
	public override PlotBuildingKinematicEntitiesModel get_BuildingKinematicEntitiesModel() { }

	[CompilerGenerated]
	public override PlotCarGarageModel get_CarGarage() { }

	[CompilerGenerated]
	public override CargoWorkbenchesModel<CargoExchangeWorkbenchModel> get_CargoExchangeWorkbenchesModel() { }

	[CompilerGenerated]
	public override CargoWorkbenchesModel<CargoOpenWorkbenchModel> get_CargoOpenWorkbenchesModel() { }

	[CompilerGenerated]
	public override ICollectionTableModel get_CollectionTableModel() { }

	[CompilerGenerated]
	public override IPrimitiveModel<CollectionTableDescription> get_CollectionTableSlot() { }

	[CompilerGenerated]
	public override CollidersIdData get_CollidersIdData() { }

	[CompilerGenerated]
	public override DefenseBlockPublicModel get_DefenseBlockPublicModel() { }

	[CompilerGenerated]
	public override DescriptionModel<LocationMainBuildingDescription> get_DescriptionModel() { }

	[CompilerGenerated]
	public override DestroyMainBuildingModel get_DestroyModel() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<MainBuildingDoorSlotDescription, BuilderDoorModel> get_Doors() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> get_FirstAidCabinets() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel`1<FirstAidCabinetDescription>> get_FirstAidCabinetSlots() { }

	[CompilerGenerated]
	public override InitializeMainBuildingModel get_InitializeModel() { }

	[CompilerGenerated]
	public override LaunderingCableModel get_LaunderingCableModel() { }

	[CompilerGenerated]
	public override IMoneyWorkbenchModel get_MoneyWorkbench() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<PlotContainerDescription, PlotContainerModel> get_PlotContainers() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> get_Shelvings() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel`1<ShelvingDescription>> get_ShelvingSlots() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> get_Storages() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel`1<StorageDescription>> get_StorageSlots() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneModel> get_WaterZones() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, WindowBlindsModel> get_WindowBlinds() { }

}

