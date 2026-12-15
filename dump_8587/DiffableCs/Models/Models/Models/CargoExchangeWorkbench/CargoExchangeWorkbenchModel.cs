namespace Models.Models.CargoExchangeWorkbench;

public class CargoExchangeWorkbenchModel
{
	[CompilerGenerated]
	private readonly PlotBuildingCargoWorkbenchSlotDescription <PlotBuildingCargoWorkbenchSlotDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoExchangeWorkbenchDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LocationCargoExchangeWorkbenchDescription <LocationCargoExchangeWorkbenchDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CargoExchangeWorkbenchInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CargoExchangeWorkbenchDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Dictionary<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotModel> <Slots>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Dictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel`1<CargoExchangeWorkbenchSpeedupUpgradeDescription>> <SpeedupUpgradeSlotModels>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Dictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveModel`1<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> <AdditionalSlotUpgradeSlotModels>k__BackingField; //Field offset: 0x50

	public Dictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveModel`1<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlotUpgradeSlotModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationCargoExchangeWorkbenchDescription LocationCargoExchangeWorkbenchDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotBuildingCargoWorkbenchSlotDescription PlotBuildingCargoWorkbenchSlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotModel> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel`1<CargoExchangeWorkbenchSpeedupUpgradeDescription>> SpeedupUpgradeSlotModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchModel(PlotBuildingCargoWorkbenchSlotDescription slot, CargoExchangeWorkbenchDescription description, LocationCargoExchangeWorkbenchDescription locationDescription, CargoExchangeWorkbenchData data) { }

	[CompilerGenerated]
	public Dictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveModel`1<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> get_AdditionalSlotUpgradeSlotModels() { }

	[CompilerGenerated]
	public CargoExchangeWorkbenchDescription get_Description() { }

	[CompilerGenerated]
	public CargoExchangeWorkbenchDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public CargoExchangeWorkbenchInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public LocationCargoExchangeWorkbenchDescription get_LocationCargoExchangeWorkbenchDescription() { }

	[CompilerGenerated]
	public PlotBuildingCargoWorkbenchSlotDescription get_PlotBuildingCargoWorkbenchSlotDescription() { }

	[CompilerGenerated]
	public Dictionary<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotModel> get_Slots() { }

	[CompilerGenerated]
	public Dictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel`1<CargoExchangeWorkbenchSpeedupUpgradeDescription>> get_SpeedupUpgradeSlotModels() { }

	private bool IsSlotAvailable(CargoExchangeWorkbenchSlotModel slotModel) { }

	public bool TryGetEmptySlot(out CargoExchangeWorkbenchSlotModel slotModel) { }

}

