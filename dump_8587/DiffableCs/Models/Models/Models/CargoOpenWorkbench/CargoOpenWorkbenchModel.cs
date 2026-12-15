namespace Models.Models.CargoOpenWorkbench;

public class CargoOpenWorkbenchModel
{
	[CompilerGenerated]
	private readonly PlotBuildingCargoWorkbenchSlotDescription <PlotBuildingCargoWorkbenchSlotDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoOpenWorkbenchDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LocationCargoOpenWorkbenchDescription <LocationCargoOpenWorkbenchDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Dictionary<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotModel> <Slots>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CargoOpenWorkbenchInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CargoOpenWorkbenchDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly CargoOpenWorkbenchUpgradesModel <UpgradesModel>k__BackingField; //Field offset: 0x48

	public CargoOpenWorkbenchDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationCargoOpenWorkbenchDescription LocationCargoOpenWorkbenchDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotBuildingCargoWorkbenchSlotDescription PlotBuildingCargoWorkbenchSlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotModel> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchUpgradesModel UpgradesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchModel(PlotBuildingCargoWorkbenchSlotDescription slot, CargoOpenWorkbenchDescription description, LocationCargoOpenWorkbenchDescription locationDescription, CargoOpenWorkbenchData data) { }

	[CompilerGenerated]
	public CargoOpenWorkbenchDescription get_Description() { }

	[CompilerGenerated]
	public CargoOpenWorkbenchDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public CargoOpenWorkbenchInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public LocationCargoOpenWorkbenchDescription get_LocationCargoOpenWorkbenchDescription() { }

	[CompilerGenerated]
	public PlotBuildingCargoWorkbenchSlotDescription get_PlotBuildingCargoWorkbenchSlotDescription() { }

	[CompilerGenerated]
	public Dictionary<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotModel> get_Slots() { }

	[CompilerGenerated]
	public CargoOpenWorkbenchUpgradesModel get_UpgradesModel() { }

	private bool IsSlotAvailable(CargoOpenWorkbenchSlotDescription slot) { }

	public bool TryGetEmptySlot(out CargoOpenWorkbenchSlotModel slotModel) { }

}

