namespace Models.Models.MainBuildingModel;

public interface IMainBuildingModel
{

	public IPrimitiveModel<Boolean> BlockingColliderFlagModel
	{
		 get { } //Length: 0
	}

	public List<PhysicsBodyId> BlockingCollidersBodies
	{
		 get { } //Length: 0
	}

	public PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel
	{
		 get { } //Length: 0
	}

	public PlotCarGarageModel CarGarage
	{
		 get { } //Length: 0
	}

	public CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel
	{
		 get { } //Length: 0
	}

	public CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel
	{
		 get { } //Length: 0
	}

	public ICollectionTableModel CollectionTableModel
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<CollectionTableDescription> CollectionTableSlot
	{
		 get { } //Length: 0
	}

	public CollidersIdData CollidersIdData
	{
		 get { } //Length: 0
	}

	public DefenseBlockPublicModel DefenseBlockPublicModel
	{
		 get { } //Length: 0
	}

	public DescriptionModel<LocationMainBuildingDescription> DescriptionModel
	{
		 get { } //Length: 0
	}

	public DestroyMainBuildingModel DestroyModel
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, BuilderDoorModel> Doors
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> FirstAidCabinets
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel`1<FirstAidCabinetDescription>> FirstAidCabinetSlots
	{
		 get { } //Length: 0
	}

	public InitializeMainBuildingModel InitializeModel
	{
		 get { } //Length: 0
	}

	public LaunderingCableModel LaunderingCableModel
	{
		 get { } //Length: 0
	}

	public IMoneyWorkbenchModel MoneyWorkbench
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<PlotContainerDescription, PlotContainerModel> PlotContainers
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> Shelvings
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel`1<ShelvingDescription>> ShelvingSlots
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> Storages
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel`1<StorageDescription>> StorageSlots
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneModel> WaterZones
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, WindowBlindsModel> WindowBlinds
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Boolean> get_BlockingColliderFlagModel() { }

	public List<PhysicsBodyId> get_BlockingCollidersBodies() { }

	public PlotBuildingKinematicEntitiesModel get_BuildingKinematicEntitiesModel() { }

	public PlotCarGarageModel get_CarGarage() { }

	public CargoWorkbenchesModel<CargoExchangeWorkbenchModel> get_CargoExchangeWorkbenchesModel() { }

	public CargoWorkbenchesModel<CargoOpenWorkbenchModel> get_CargoOpenWorkbenchesModel() { }

	public ICollectionTableModel get_CollectionTableModel() { }

	public IPrimitiveModel<CollectionTableDescription> get_CollectionTableSlot() { }

	public CollidersIdData get_CollidersIdData() { }

	public DefenseBlockPublicModel get_DefenseBlockPublicModel() { }

	public DescriptionModel<LocationMainBuildingDescription> get_DescriptionModel() { }

	public DestroyMainBuildingModel get_DestroyModel() { }

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, BuilderDoorModel> get_Doors() { }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> get_FirstAidCabinets() { }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel`1<FirstAidCabinetDescription>> get_FirstAidCabinetSlots() { }

	public InitializeMainBuildingModel get_InitializeModel() { }

	public LaunderingCableModel get_LaunderingCableModel() { }

	public IMoneyWorkbenchModel get_MoneyWorkbench() { }

	public IReadOnlyDictionary<PlotContainerDescription, PlotContainerModel> get_PlotContainers() { }

	public IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> get_Shelvings() { }

	public IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel`1<ShelvingDescription>> get_ShelvingSlots() { }

	public IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> get_Storages() { }

	public IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel`1<StorageDescription>> get_StorageSlots() { }

	public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneModel> get_WaterZones() { }

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, WindowBlindsModel> get_WindowBlinds() { }

}

