namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <SpawnLootPoint>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <SlotsCount>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly Func<CargoWorkbenchTypeDescription> <WorkbenchTypeFunc>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> <AdditionalSlotUpgradesLazy>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> <AvailableSpeedupUpgradeSlotsLazy>k__BackingField; //Field offset: 0x70

	public IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> AdditionalSlotUpgrades
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlotUpgradesLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> AvailableSpeedupUpgradeSlots
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> AvailableSpeedupUpgradeSlotsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Vector3 SpawnLootPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public CargoWorkbenchTypeDescription WorkbenchType
	{
		 get { } //Length: 37
	}

	public Func<CargoWorkbenchTypeDescription> WorkbenchTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchDescription(string id, int index, CollidersDescription colliders, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, int slotsCount, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, Func<CargoWorkbenchTypeDescription> workbenchTypeFunc, Lazy<IReadOnlyList`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> additionalSlotUpgradesLazy, Lazy<IReadOnlyList`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> availableSpeedupUpgradeSlotsLazy) { }

	public IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> get_AdditionalSlotUpgrades() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> get_AdditionalSlotUpgradesLazy() { }

	public IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> get_AvailableSpeedupUpgradeSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> get_AvailableSpeedupUpgradeSlotsLazy() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public int get_SlotsCount() { }

	[CompilerGenerated]
	public Vector3 get_SpawnLootPoint() { }

	public CargoWorkbenchTypeDescription get_WorkbenchType() { }

	[CompilerGenerated]
	public Func<CargoWorkbenchTypeDescription> get_WorkbenchTypeFunc() { }

	public InventoryItemDescription GetInventoryItem() { }

}

