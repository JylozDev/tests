namespace Models.References.CargoExchangeWorkbench;

[BinarySerializable]
public class CargoExchangeWorkbenchDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <BaseSlotsCount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <SpeedupUpgradeSlotsCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly int <AdditionalSlotUpgradeSlotsCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Vector3 <SpawnLootPoint>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Func<CargoWorkbenchTypeDescription> <WorkbenchTypeFunc>k__BackingField; //Field offset: 0x70

	public int AdditionalSlotUpgradeSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BaseSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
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

	public Vector3 SpawnLootPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public int SpeedupUpgradeSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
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

	public CargoExchangeWorkbenchDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, int baseSlotsCount, int speedupUpgradeSlotsCount, int additionalSlotUpgradeSlotsCount, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, Func<CargoWorkbenchTypeDescription> workbenchTypeFunc) { }

	[CompilerGenerated]
	public int get_AdditionalSlotUpgradeSlotsCount() { }

	[CompilerGenerated]
	public int get_BaseSlotsCount() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	public InventoryItemDescription get_InventoryItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Vector3 get_SpawnLootPoint() { }

	[CompilerGenerated]
	public int get_SpeedupUpgradeSlotsCount() { }

	public CargoWorkbenchTypeDescription get_WorkbenchType() { }

	[CompilerGenerated]
	public Func<CargoWorkbenchTypeDescription> get_WorkbenchTypeFunc() { }

}

