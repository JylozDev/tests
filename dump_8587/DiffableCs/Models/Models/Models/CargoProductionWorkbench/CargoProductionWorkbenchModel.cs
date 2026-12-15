namespace Models.Models.CargoProductionWorkbench;

public class CargoProductionWorkbenchModel
{
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchSlotDescription <SlotDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LocationCargoProductionWorkbenchDescription <LocationDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveModel<CargoProductionWorkbenchRecipeDescription> <Recipe>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <EndTs>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <ResultCountLeft>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchUpgradesModel <Upgrades>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Dictionary<CargoProductionWorkbenchResultCargoSlotDescription, CargoProductionWorkbenchResultCargoSlotModel> <ResultCargoSlots>k__BackingField; //Field offset: 0x60

	public CargoProductionWorkbenchDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		 get { } //Length: 35
	}

	public CargoProductionWorkbenchInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationCargoProductionWorkbenchDescription LocationDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<CargoProductionWorkbenchRecipeDescription> Recipe
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<CargoProductionWorkbenchResultCargoSlotDescription, CargoProductionWorkbenchResultCargoSlotModel> ResultCargoSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> ResultCountLeft
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchSlotDescription SlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchUpgradesModel Upgrades
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchModel(CargoProductionWorkbenchSlotDescription slot, CargoProductionWorkbenchDescription description, LocationCargoProductionWorkbenchDescription locationDescription, CargoProductionWorkbenchData data) { }

	[CompilerGenerated]
	public CargoProductionWorkbenchDescription get_Description() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_EndTs() { }

	public int get_Id() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public LocationCargoProductionWorkbenchDescription get_LocationDescription() { }

	[CompilerGenerated]
	public IPrimitiveModel<CargoProductionWorkbenchRecipeDescription> get_Recipe() { }

	[CompilerGenerated]
	public Dictionary<CargoProductionWorkbenchResultCargoSlotDescription, CargoProductionWorkbenchResultCargoSlotModel> get_ResultCargoSlots() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_ResultCountLeft() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchSlotDescription get_SlotDescription() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchUpgradesModel get_Upgrades() { }

}

