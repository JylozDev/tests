namespace Game.Battle.Builder;

public class BuilderSlotsModel
{
	[CompilerGenerated]
	private readonly LocalizedString <Header>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<ValueTuple`2<String, BuilderSlotModel[]>> <Groups>k__BackingField; //Field offset: 0x18

	public List<ValueTuple`2<String, BuilderSlotModel[]>> Groups
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocalizedString Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private BuilderSlotsModel(LocalizedString header, List<ValueTuple`2<String, BuilderSlotModel[]>> groups) { }

	private static void AddCargoChargeWorkbenches(CargoChargeWorkbenchesModel cargoChargeWorkbenchesModel, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoChargeWorkbenchTypeDescription>> workbenchSlots, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, Int32> entityIds, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> cargoWorkbenchGardenBeds, CargoChargeWorkbenchTypeViewDescriptions cargoChargeWorkbenchTypeViewDescriptions) { }

	private static void AddCargoProductionWorkbenches(IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> workbenchSlots, IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, Int32> entityIds, Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> workbenches, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderSlots, BuilderSlotViewDescription builderSlotViewDescription) { }

	private static void AddCargoWorkbenches(CargoWorkbenchesModel<CargoOpenWorkbenchModel> cargoOpenWorkbenchesModel, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> cargoExchangeWorkbenchesModel, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, Int32> entityIds, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple`2<OrientedPoint, CargoWorkbenchTypeDescription>> cargoWorkbenchPoints, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderModels, CargoWorkbenchTypeViewDescriptions cargoWorkbenchTypeViewDescriptions) { }

	private static void AddCollectionTable(IPrimitiveModel<CollectionTableDescription> collectionTableDescription, int collectionTableSlotId, ICollectionTableModel collectionTableModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, List<BuilderSlotModel> builderModels, BuilderSlotViewDescription builderSlotViewDescription) { }

	private static void AddFirstAidCabinets(IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple`2<OrientedPoint, Boolean>> firstAidCabinetPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, Int32> entityIds, IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel`1<FirstAidCabinetDescription>> slots, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderModels, BuilderSlotViewDescription builderSlotViewDescription) { }

	private static void AddShelves(IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> shelvingSlots, IReadOnlyDictionary<ShelvingSlotDescription, Int32> entityIds, IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel`1<ShelvingDescription>> slots, IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> shelvings, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderSlots, BuilderSlotViewDescription builderSlotViewDescription) { }

	private static void AddStorages(IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> storageSlots, IReadOnlyDictionary<StorageSlotDescription, Int32> entityIds, IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel`1<StorageDescription>> slots, IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> storages, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderSlots, BuilderSlotViewDescription builderSlotViewDescription) { }

	[CompilerGenerated]
	public List<ValueTuple`2<String, BuilderSlotModel[]>> get_Groups() { }

	[CompilerGenerated]
	public LocalizedString get_Header() { }

	public static BuilderSlotsModel OfCargoChargeWorkbench(CargoChargeWorkbenchViewDescriptions cargoChargeWorkbenchViewDescriptions, CargoChargeWorkbenchEntityIds cargoChargeWorkbenchEntityIds, CargoChargeWorkbenchModel model, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static BuilderSlotsModel OfCargoExchangeWorkbench(CargoExchangeWorkbenchViewDescriptions cargoExchangeWorkbenchViewDescriptions, CargoExchangeWorkbenchEntityIds cargoExchangeWorkbenchEntityIds, CargoExchangeWorkbenchModel cargoExchangerModel, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static BuilderSlotsModel OfCargoOpenWorkbench(CargoOpenWorkbenchViewDescriptions cargoOpenWorkbenchViewDescriptions, CargoOpenWorkbenchEntityIds cargoOpenWorkbenchEntityIds, CargoOpenWorkbenchModel cargoOpenWorkbenchModel, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static BuilderSlotsModel OfCargoProductionWorkbench(CargoProductionWorkbenchViewDescriptions cargoProductionWorkbenchViewDescriptions, CargoProductionWorkbenchEntityIds cargoProductionWorkbenchEntityIds, CargoProductionWorkbenchModel cargoProductionWorkbenchModel, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static BuilderSlotsModel OfCollectionTable(CollectionTableViewDescriptions collectionTableViewDescriptions, CollectionTableEntityIds collectionTableEntityIds, ICollectionTableModel collectionTableModel, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static BuilderSlotsModel OfDefenseBlock(DefenseBlockViewDescriptions defenseBlockViewDescriptions, DefenseBlockPrivateModel defenseBlockPrivateModel, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static BuilderSlotsModel OfMainBuilding(PlotMainBuildingViewDescriptions mainBuildingViewDescriptions, MainBuildingEntityIds mainBuildingEntityIds, IMainBuildingModel mainBuildingModel, ExpiringResourceModel changeFurnitureExpiringResource) { }

	public static BuilderSlotsModel OfMoneyWorkbench(MoneyWorkbenchViewDescription moneyWorkbenchViewDescription, MoneyWorkbenchEntityIds moneyWorkbenchEntityIds, IMoneyWorkbenchModel moneyWorkbenchModel, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static BuilderSlotsModel OfOutbuilding(PlotOutbuildingViewDescriptions outbuildingViewDescriptions, OutbuildingEntityIds outbuildingEntityIds, OutbuildingModel outbuildingModel, ExpiringResourceModel changeFurnitureExpiringResource) { }

	public static BuilderSlotsModel OfPlotScheme(PlotSchemeViewDescription plotSchemeViewDescription, PlotModel plotModel) { }

	private static List<ValueTuple`2<String, BuilderSlotModel[]>> ToGroups(GroupsOrderList groupsOrder, List<BuilderSlotModel> slots) { }

}

