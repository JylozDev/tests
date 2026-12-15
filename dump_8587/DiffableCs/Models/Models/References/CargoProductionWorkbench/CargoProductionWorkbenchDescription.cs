namespace Models.References.CargoProductionWorkbench;

[BinarySerializable]
public class CargoProductionWorkbenchDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <InputInteractPoint>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Vector3[] <InteractPointSlots>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <SpawnLootPoint>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly long <ResultTickDuration>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly int <ResultTickCount>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> <AvailableResultWeightsUpgradeSlotsLazy>k__BackingField; //Field offset: 0x78

	public IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> AvailableResultWeightsUpgradeSlots
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> AvailableResultWeightsUpgradeSlotsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InputInteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3[] InteractPointSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription InventoryItem
	{
		 get { } //Length: 37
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

	public int ResultCargoSlotsCount
	{
		 get { } //Length: 4
	}

	public int ResultTickCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long ResultTickDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 SpawnLootPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public CargoProductionWorkbenchDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, Vector3 inputInteractPoint, InteractDescription interactDescription, Vector3[] interactPointSlots, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, long resultTickDuration, int resultTickCount, Lazy<IReadOnlyList`1<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> availableResultWeightsUpgradeSlotsLazy) { }

	public IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> get_AvailableResultWeightsUpgradeSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> get_AvailableResultWeightsUpgradeSlotsLazy() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public Vector3 get_InputInteractPoint() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3[] get_InteractPointSlots() { }

	public InventoryItemDescription get_InventoryItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	public int get_ResultCargoSlotsCount() { }

	[CompilerGenerated]
	public int get_ResultTickCount() { }

	[CompilerGenerated]
	public long get_ResultTickDuration() { }

	[CompilerGenerated]
	public Vector3 get_SpawnLootPoint() { }

}

